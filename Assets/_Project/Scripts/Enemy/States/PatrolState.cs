using UnityEngine;

namespace DungeonAdventure.Enemy.States
{
    /// <summary>Đi tới một điểm ngẫu nhiên quanh chỗ ban đầu.</summary>
    public sealed class PatrolState : IEnemyState
    {
        private const float TimeoutSeconds = 5f;

        private Vector2 destination;
        private float endsAt;

        public EnemyStateId Id => EnemyStateId.Patrol;

        public void Enter(EnemyController enemy)
        {
            endsAt = Time.time + TimeoutSeconds;
            destination = ChooseDestination(enemy);
            enemy.Animator.Play(EnemyAnimator.Walk);
        }

        public EnemyStateId Tick(EnemyController enemy)
        {
            if (enemy.Sensor.IsAware)
            {
                return EnemyStateId.Chase;
            }

            if (Time.time >= endsAt || Vector2.Distance(enemy.Movement.Position, destination) < 0.2f)
            {
                return EnemyStateId.Idle;
            }

            enemy.Movement.MoveTowards(destination);
            return Id;
        }

        public void Exit(EnemyController enemy)
        {
            enemy.Movement.Stop();
        }

        private static Vector2 ChooseDestination(EnemyController enemy)
        {
            NavigationGrid grid = enemy.Movement.Navigation;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                Vector2 candidate = enemy.HomePosition + Random.insideUnitCircle * enemy.Data.patrolRadius;
                Vector2Int cell = grid.WorldToCell(candidate);
                if (grid.IsWalkable(cell))
                {
                    return grid.CellCenter(cell);
                }
            }

            return enemy.HomePosition;
        }
    }
}
