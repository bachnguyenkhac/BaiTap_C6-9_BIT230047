namespace DungeonAdventure.Enemy
{
    public enum EnemyStateId
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        Hurt,
        Death
    }

    /// <summary>Một trạng thái của quái. Tick trả về trạng thái kế tiếp (hoặc chính nó).</summary>
    public interface IEnemyState
    {
        EnemyStateId Id { get; }
        void Enter(EnemyController enemy);
        EnemyStateId Tick(EnemyController enemy);
        void Exit(EnemyController enemy);
    }
}
