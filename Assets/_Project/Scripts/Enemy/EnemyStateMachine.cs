using System.Collections.Generic;

namespace DungeonAdventure.Enemy
{
    /// <summary>Máy trạng thái hữu hạn của quái.</summary>
    public sealed class EnemyStateMachine
    {
        private readonly Dictionary<EnemyStateId, IEnemyState> states = new Dictionary<EnemyStateId, IEnemyState>();
        private readonly EnemyController owner;
        private IEnemyState current;

        public EnemyStateMachine(EnemyController enemy, params IEnemyState[] availableStates)
        {
            owner = enemy;
            foreach (IEnemyState state in availableStates)
            {
                states.Add(state.Id, state);
            }
        }

        public EnemyStateId Current => current?.Id ?? EnemyStateId.Idle;

        public void Change(EnemyStateId next)
        {
            current?.Exit(owner);
            current = states[next];
            current.Enter(owner);
        }

        public void Tick()
        {
            EnemyStateId next = current.Tick(owner);
            if (next != current.Id)
            {
                Change(next);
            }
        }
    }
}
