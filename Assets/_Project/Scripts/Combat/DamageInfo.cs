using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Thông tin của một đòn đánh.</summary>
    public readonly struct DamageInfo
    {
        public readonly int Attack;
        public readonly Vector2 Origin;
        public readonly float Knockback;

        public DamageInfo(int attack, Vector2 origin, float knockback = 0f)
        {
            Attack = attack;
            Origin = origin;
            Knockback = knockback;
        }
    }
}
