using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Vật phẩm dùng một lần: hồi máu hoặc hồi mana.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Items/Consumable", fileName = "Consumable")]
    public sealed class ConsumableData : ItemData
    {
        [SerializeField, Min(0)] private int healthRestored;
        [SerializeField, Min(0)] private int manaRestored;

        public int HealthRestored => healthRestored;
        public int ManaRestored => manaRestored;
    }
}
