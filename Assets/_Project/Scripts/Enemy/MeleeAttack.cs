using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Cận chiến: khựng lại báo trước, nhào tới rồi đánh vùng trước mặt.</summary>
    public sealed class MeleeAttack : MonoBehaviour, IEnemyAttack
    {
        private const float LungeSeconds = 0.12f;

        [SerializeField] private EnemyMovement movement;
        [SerializeField] private EnemyAnimator enemyAnimator;
        [SerializeField] private MeleeHitbox hitbox;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip swingClip;
        [SerializeField, Min(0f)] private float lungeSpeed = 4f;
        [SerializeField, Min(0.1f)] private float hitRadius = 0.6f;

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

            Vector2 direction = (target - movement.Position).normalized;
            movement.Dash(direction * lungeSpeed);
            sfxRequested.RaiseIfSet(swingClip);
            yield return new WaitForSeconds(LungeSeconds);

            movement.Stop();
            Vector2 chest = movement.Position + Vector2.up * 0.35f;
            hitbox.StrikeCircle(chest + direction * 0.5f, hitRadius, new DamageInfo(attack, chest, 5f));
            yield return new WaitForSeconds(data.attackRecovery);

            readyAt = Time.time + data.attackCooldown;
            IsBusy = false;
        }
    }
}
