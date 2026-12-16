using UnityEngine;

namespace DungeonAdventure.Enemy.States
{
    /// <summary>Choáng ngắn sau khi trúng đòn.</summary>
    public sealed class HurtState : IEnemyState
    {
        private float endsAt;

        public EnemyStateId Id => EnemyStateId.Hurt;

        public void Enter(EnemyController enemy)
        {
            endsAt = Time.time + enemy.Data.hurtSeconds;
            enemy.Movement.Stop();
            enemy.Animator.Restart(EnemyAnimator.Hurt);
        }

        public EnemyStateId Tick(EnemyController enemy)
        {
            return Time.time >= endsAt ? EnemyStateId.Chase : Id;
        }

        public void Exit(EnemyController enemy)
        {
        }
    }
}
