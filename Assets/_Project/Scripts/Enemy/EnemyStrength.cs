using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Máu và sức đánh thật của một con quái: chỉ số gốc nhân với hệ số của tầng.</summary>
    public readonly struct EnemyStrength
    {
        public readonly int Health;
        public readonly int Attack;

        public EnemyStrength(EnemyData data, float healthMultiplier, float attackMultiplier)
        {
            Health = Mathf.RoundToInt(data.health * healthMultiplier);
            Attack = Mathf.RoundToInt(data.attack * attackMultiplier);
        }
    }
}
