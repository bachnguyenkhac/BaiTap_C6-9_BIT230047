namespace DungeonAdventure.Enemy.States
{
    /// <summary>Giao việc cho IEnemyAttack và chờ đòn đánh kết thúc.</summary>
    public sealed class AttackState : IEnemyState
    {
        public EnemyStateId Id => EnemyStateId.Attack;

        public void Enter(EnemyController enemy)
        {
            enemy.Attack.Begin(enemy.Sensor.TargetPosition);
        }

        public EnemyStateId Tick(EnemyController enemy)
        {
            return enemy.Attack.IsBusy ? Id : EnemyStateId.Chase;
        }

        public void Exit(EnemyController enemy)
        {
            enemy.Attack.Cancel();
        }
    }
}
