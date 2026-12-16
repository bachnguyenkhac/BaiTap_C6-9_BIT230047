using UnityEngine;

namespace DungeonAdventure.Enemy.States
{
    public sealed class IdleState : IEnemyState
    {
        private float endsAt;

        public EnemyStateId Id => EnemyStateId.Idle;

        public void Enter(EnemyController enemy)
        {
            endsAt = Time.time + enemy.Data.idleSeconds * Random.Range(0.7f, 1.3f);
            enemy.Movement.Stop();
            enemy.Animator.Play(EnemyAnimator.Idle);
        }

        public EnemyStateId Tick(EnemyController enemy)
        {
            if (enemy.Sensor.IsAware)
            {
                return EnemyStateId.Chase;
            }

            return Time.time >= endsAt ? EnemyStateId.Patrol : Id;
        }

        public void Exit(EnemyController enemy)
        {
        }
    }
}
