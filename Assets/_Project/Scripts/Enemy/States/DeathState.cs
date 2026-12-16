namespace DungeonAdventure.Enemy.States
{
    /// <summary>Trạng thái cuối, không chuyển đi đâu nữa.</summary>
    public sealed class DeathState : IEnemyState
    {
        public EnemyStateId Id => EnemyStateId.Death;

        public void Enter(EnemyController enemy)
        {
            enemy.Movement.Stop();
            enemy.Animator.Restart(EnemyAnimator.Death);
        }

        public EnemyStateId Tick(EnemyController enemy)
        {
            return Id;
        }

        public void Exit(EnemyController enemy)
        {
        }
    }
}
