using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>
    /// Bộ chiêu của Boss, cắm vào máy trạng thái chung qua IEnemyAttack.
    /// Trên 50% máu: bổ rìu, lao và thả đá. Từ 50% máu: nhanh hơn, thả đá nhiều hơn, thêm đạn tỏa tròn và gọi Slime một lần.
    /// </summary>
    public sealed class BossController : MonoBehaviour, IEnemyAttack
    {
        [SerializeField] private EnemyController enemy;
        [SerializeField] private MeleeHitbox hitbox;
        [SerializeField] private RockfallAttack rockfall;
        [SerializeField] private ProjectilePool projectilePool;
        [SerializeField] private EnemyController minionPrefab;
        [SerializeField, Min(0.1f)] private float minionHealthMultiplier = 1.7f;
        [SerializeField, Min(0.1f)] private float minionAttackMultiplier = 2f;

        [Header("Vùng cảnh báo")]
        [SerializeField] private SpriteRenderer circleWarning;
        [SerializeField] private SpriteRenderer lineWarning;

        [Header("Chiêu thức")]
        [SerializeField, Min(0.1f)] private float slamRadius = 1.7f;
        [SerializeField, Min(0.1f)] private float slamReach = 2.6f;
        [SerializeField, Min(1f)] private float chargeRange = 8f;
        [Tooltip("Xa hơn tầm lao thì Boss chỉ thả đá.")]
        [SerializeField, Min(1f)] private float rockfallRange = 11f;
        [SerializeField, Min(1f)] private float chargeSpeed = 11f;
        [SerializeField, Min(0.1f)] private float chargeSeconds = 0.55f;
        [SerializeField, Min(4)] private int radialProjectiles = 12;
        [SerializeField, Min(1f)] private float rageSpeedMultiplier = 1.2f;

        [Header("Kênh sự kiện")]
        [SerializeField] private FloatEventChannel bossHealthChanged;
        [SerializeField] private GameEventChannel bossDied;
        [SerializeField] private StringEventChannel toastRequested;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip roarClip;
        [SerializeField] private AudioClip slamClip;
        [SerializeField] private AudioClip castClip;

        private EnemyData data;
        private int attack;
        private float readyAt;
        private bool hasAppeared;

        public bool IsBusy { get; private set; }
        public bool IsCoolingDown => Time.time < readyAt;
        public bool IsEnraged { get; private set; }

        public void Initialize(EnemyData enemyData, int attackPower)
        {
            data = enemyData;
            attack = attackPower;
        }

        private void Awake()
        {
            HideWarnings();
        }

        private void OnEnable()
        {
            enemy.Died += OnDied;
        }

        private void Start()
        {
            enemy.Health.Changed += OnHealthChanged;
        }

        private void OnDisable()
        {
            enemy.Died -= OnDied;
            enemy.Health.Changed -= OnHealthChanged;
            bossHealthChanged.Raise(-1f);
        }

        private void Update()
        {
            if (!hasAppeared && enemy.Sensor.IsAware)
            {
                hasAppeared = true;
                sfxRequested.RaiseIfSet(roarClip);
                toastRequested.Raise($"{data.displayName} xuất hiện!");
                OnHealthChanged();
            }
        }

        public bool CanStart(float distance)
        {
            return !IsBusy && !IsCoolingDown && distance <= Mathf.Max(chargeRange, rockfallRange);
        }

        public void Begin(Vector2 target)
        {
            float distance = Vector2.Distance(enemy.Movement.Position, target);
            IsBusy = true;

            switch (BossMoves.Choose(distance, slamReach, chargeRange, IsEnraged, Random.value))
            {
                case BossMove.Rockfall: StartCoroutine(RockfallRoutine(target)); break;
                case BossMove.Radial: StartCoroutine(RadialRoutine()); break;
                case BossMove.Slam: StartCoroutine(SlamRoutine(target)); break;
                default: StartCoroutine(ChargeRoutine()); break;
            }
        }

        public void Cancel()
        {
            StopAllCoroutines();
            HideWarnings();
            IsBusy = false;
        }

        private IEnumerator SlamRoutine(Vector2 target)
        {
            enemy.Movement.Stop();
            enemy.Movement.Face(target);
            enemy.Animator.Restart(EnemyAnimator.Attack);

            Vector2 origin = enemy.Movement.Position + Vector2.up * 0.5f;
            Vector2 center = origin + (target + Vector2.up * 0.3f - origin).normalized * 1.3f;
            circleWarning.transform.position = center;
            circleWarning.transform.localScale = Vector3.one * (slamRadius * 2f / circleWarning.sprite.bounds.size.x);
            circleWarning.enabled = true;
            yield return new WaitForSeconds(Scaled(0.65f));

            circleWarning.enabled = false;
            sfxRequested.RaiseIfSet(slamClip);
            hitbox.StrikeCircle(center, slamRadius, new DamageInfo(attack, origin, 8f));
            yield return new WaitForSeconds(data.attackRecovery);
            FinishAttack();
        }

        private IEnumerator ChargeRoutine()
        {
            enemy.Movement.Stop();
            enemy.Animator.Restart(EnemyAnimator.Attack);

            Vector2 origin = enemy.Movement.Position;
            Vector2 direction = (enemy.Sensor.TargetPosition - origin).normalized;
            enemy.Movement.Face(origin + direction);
            float length = chargeSpeed * chargeSeconds;
            lineWarning.transform.SetPositionAndRotation(
                origin + Vector2.up * 0.5f + direction * (length * 0.5f),
                Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg));
            lineWarning.size = new Vector2(length, 1.8f);
            lineWarning.enabled = true;
            yield return new WaitForSeconds(Scaled(0.75f));

            lineWarning.enabled = false;
            sfxRequested.RaiseIfSet(roarClip);
            enemy.Movement.Dash(direction * chargeSpeed);
            float endsAt = Time.time + chargeSeconds;
            bool hasHit = false;
            while (Time.time < endsAt)
            {
                if (!hasHit)
                {
                    Vector2 center = enemy.Movement.Position + Vector2.up * 0.5f;
                    hasHit = hitbox.StrikeCircle(center, 1f, new DamageInfo(attack, center - direction * 0.5f, 9f)) > 0;
                }

                yield return new WaitForFixedUpdate();
            }

            enemy.Movement.Stop();
            enemy.Animator.Play(EnemyAnimator.Idle);
            yield return new WaitForSeconds(data.attackRecovery * 1.5f);
            FinishAttack();
        }

        private IEnumerator RadialRoutine()
        {
            enemy.Movement.Stop();
            enemy.Animator.Restart(EnemyAnimator.Cast);
            Vector2 center = enemy.Movement.Position + Vector2.up * 0.7f;
            circleWarning.transform.position = center;
            circleWarning.transform.localScale = Vector3.one * (3f / circleWarning.sprite.bounds.size.x);
            circleWarning.enabled = true;
            yield return new WaitForSeconds(0.8f);

            circleWarning.enabled = false;
            float offset = Random.Range(0f, 360f / radialProjectiles);
            for (int i = 0; i < radialProjectiles; i++)
            {
                float angle = (offset + i * 360f / radialProjectiles) * Mathf.Deg2Rad;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                projectilePool.Get(center + direction * 0.9f).Launch(direction, 4.5f, attack * 2 / 3);
            }

            sfxRequested.RaiseIfSet(castClip);
            yield return new WaitForSeconds(data.attackRecovery);
            FinishAttack();
        }

        private IEnumerator RockfallRoutine(Vector2 target)
        {
            enemy.Movement.Stop();
            enemy.Movement.Face(target);
            enemy.Animator.Restart(EnemyAnimator.Cast);
            sfxRequested.RaiseIfSet(roarClip);
            yield return rockfall.Cast(target + Vector2.up * 0.3f, attack * 2 / 3, enemy.Movement.Navigation);

            yield return new WaitForSeconds(data.attackRecovery);
            FinishAttack();
        }

        private void FinishAttack()
        {
            readyAt = Time.time + Scaled(data.attackCooldown);
            IsBusy = false;
        }

        private float Scaled(float seconds)
        {
            return IsEnraged ? seconds / rageSpeedMultiplier : seconds;
        }

        private void OnHealthChanged()
        {
            if (enemy.Health.IsDead)
            {
                return;
            }

            float ratio = (float)enemy.Health.Current / enemy.Health.Max;
            if (hasAppeared)
            {
                bossHealthChanged.Raise(ratio);
            }

            if (!IsEnraged && ratio <= 0.5f)
            {
                EnterRage();
            }
        }

        private void EnterRage()
        {
            IsEnraged = true;
            enemy.Movement.Speed = data.moveSpeed * rageSpeedMultiplier;
            sfxRequested.RaiseIfSet(roarClip);
            toastRequested.Raise($"{data.displayName} nổi giận!");

            NavigationGrid grid = enemy.Movement.Navigation;
            foreach (Vector2 side in new[] { Vector2.left, Vector2.right })
            {
                Vector2Int cell = grid.WorldToCell(enemy.Movement.Position + side * 2.5f);
                Vector2 position = grid.IsWalkable(cell) ? grid.CellCenter(cell) : enemy.Movement.Position;
                EnemyController minion = Instantiate(minionPrefab, position, Quaternion.identity);
                minion.SetStrength(minionHealthMultiplier, minionAttackMultiplier);
                minion.Movement.SetNavigation(grid);
                minion.Sensor.Alert();
            }
        }

        private void OnDied()
        {
            HideWarnings();
            bossHealthChanged.Raise(-1f);
            bossDied.Raise();
        }

        private void HideWarnings()
        {
            circleWarning.enabled = false;
            lineWarning.enabled = false;
            rockfall.Cancel();
        }
    }
}
