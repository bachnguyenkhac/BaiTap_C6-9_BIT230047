using UnityEngine;

namespace DungeonAdventure.Enemy.States
{
    /// <summary>Đuổi theo người chơi. Goblin và Mage còn biết lùi ra trong lúc hồi chiêu.</summary>
    public sealed class ChaseState : IEnemyState
    {
        public EnemyStateId Id => EnemyStateId.Chase;

        public void Enter(EnemyController enemy)
        {
            enemy.Animator.Play(EnemyAnimator.Walk);
        }

        public EnemyStateId Tick(EnemyController enemy)
        {
            EnemySensor sensor = enemy.Sensor;
            if (!sensor.IsAware)
            {
                return EnemyStateId.Idle;
            }

            float distance = sensor.Distance;
            if (sensor.HasLineOfSight && enemy.Attack.CanStart(distance))
            {
                return EnemyStateId.Attack;
            }

            bool shouldRetreat = enemy.Attack.IsCoolingDown && sensor.HasLineOfSight &&
                                 distance < enemy.Data.retreatDistance;
            bool closeEnough = sensor.HasLineOfSight && distance <= enemy.Data.attackRange * 0.85f;

            if (shouldRetreat)
            {
                enemy.Movement.MoveAwayFrom(sensor.TargetPosition);
                enemy.Animator.Play(EnemyAnimator.Walk);
            }
            else if (closeEnough)
            {
                enemy.Movement.Stop();
                enemy.Movement.Face(sensor.TargetPosition);
                enemy.Animator.Play(EnemyAnimator.Idle);
            }
            else
            {
                enemy.Movement.MoveTowards(sensor.TargetPosition);
                enemy.Animator.Play(EnemyAnimator.Walk);
            }

            return Id;
        }

        public void Exit(EnemyController enemy)
        {
            enemy.Movement.Stop();
        }
    }
}
