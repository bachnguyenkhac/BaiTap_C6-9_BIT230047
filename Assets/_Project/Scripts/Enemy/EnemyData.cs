using System;
using DungeonAdventure.Items;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Toàn bộ chỉ số của một loại quái. Cân bằng game chỉ cần sửa asset này.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Enemy Data", fileName = "EnemyData")]
    public sealed class EnemyData : ScriptableObject
    {
        [Serializable]
        public struct Drop
        {
            public ItemData item;
            [Range(0f, 1f)] public float chance;
        }

        [Header("Chỉ số")]
        public string displayName;
        [Min(1)] public int health = 30;
        [Min(0)] public int attack = 6;
        [Min(0)] public int defense;
        [Min(0f)] public float moveSpeed = 1.5f;

        [Header("Phát hiện và tấn công (đơn vị: ô)")]
        [Min(0f)] public float detectionRange = 4f;
        [Min(0f)] public float attackRange = 0.8f;
        [Min(0.1f)] public float attackCooldown = 1.2f;
        [Min(0f)] public float attackWindup = 0.35f;
        [Min(0f)] public float attackRecovery = 0.25f;

        [Header("Hành vi")]
        [Tooltip("Trong lúc hồi chiêu, lùi lại nếu người chơi gần hơn khoảng này. 0 = không lùi.")]
        [Min(0f)] public float retreatDistance;
        [Min(0f)] public float patrolRadius = 2.5f;
        [Min(0f)] public float idleSeconds = 1.5f;
        [Min(0f)] public float hurtSeconds = 0.25f;
        [Tooltip("Boss không bị choáng để không bị khóa một chỗ.")]
        public bool immuneToStagger;

        [Header("Phần thưởng")]
        [Min(0)] public int experience = 10;
        [Min(0)] public int gold = 5;
        public Drop[] drops = new Drop[0];
    }
}
