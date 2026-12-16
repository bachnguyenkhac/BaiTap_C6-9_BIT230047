using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Trang bị mặc lên người, cộng thẳng vào chỉ số nhân vật.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Items/Equipment", fileName = "Equipment")]
    public sealed class EquipmentData : ItemData
    {
        [SerializeField] private EquipmentSlotType slot;
        [SerializeField] private int attackBonus;
        [SerializeField] private int defenseBonus;
        [SerializeField] private int maxHealthBonus;

        public EquipmentSlotType Slot => slot;
        public int AttackBonus => attackBonus;
        public int DefenseBonus => defenseBonus;
        public int MaxHealthBonus => maxHealthBonus;
    }
}
