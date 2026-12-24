using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Đánh xa: niệm phép rồi bắn một viên đạn về phía người chơi.</summary>
    public sealed class RangedAttack : MonoBehaviour, IEnemyAttack
    {
        // Thấp hơn mép tường phía trên, để đứng sát tường bắn ngang thì đạn không nổ ngay.
        private const float MuzzleHeight = 0.33f;

        [SerializeField] private EnemyMovement movement;
        [SerializeField] private EnemyAnimator enemyAnimator;
        [SerializeField] private EnemySensor sensor;
        [SerializeField] private ProjectilePool projectilePool;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip shootClip;
        [SerializeField, Min(0.5f)] private float projectileSpeed = 5f;

        private EnemyData data;
        private int attack;
        private float readyAt;

        public bool IsBusy { get; private set; }
        public bool IsCoolingDown => Time.time < readyAt;

        public void Initialize(EnemyData enemyData, int attackPower)
        {
            data = enemyData;
            attack = attackPower;
        }

        public bool CanStart(float distance)
        {
            return !IsBusy && !IsCoolingDown && distance <= data.attackRange;
        }

        public void Begin(Vector2 target)
        {
            StartCoroutine(AttackRoutine(target));
        }

        public void Cancel()
        {
            StopAllCoroutines();
            if (IsBusy)
            {
                IsBusy = false;
                readyAt = Time.time + data.attackCooldown * 0.5f;
            }
        }

        private IEnumerator AttackRoutine(Vector2 target)
        {
            IsBusy = true;
            movement.Stop();
            movement.Face(target);
            enemyAnimator.Restart(EnemyAnimator.Attack);
            yield return new WaitForSeconds(data.attackWindup);

            Vector2 aim = (sensor.HasTarget ? sensor.TargetPosition : target) + Vector2.up * MuzzleHeight;
            Vector2 origin = movement.Position + Vector2.up * MuzzleHeight;
            Vector2 direction = (aim - origin).normalized;
            projectilePool.Get(origin + direction * 0.4f).Launch(direction, projectileSpeed, attack);
            sfxRequested.RaiseIfSet(shootClip);
            yield return new WaitForSeconds(data.attackRecovery);

            readyAt = Time.time + data.attackCooldown;
            IsBusy = false;
        }
    }
}
