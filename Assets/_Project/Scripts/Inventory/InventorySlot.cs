using DungeonAdventure.Items;

namespace DungeonAdventure.InventorySystem
{
    /// <summary>Một ô trong túi: vật phẩm và số lượng.</summary>
    public sealed class InventorySlot
    {
        public ItemData Item { get; internal set; }
        public int Count { get; internal set; }
        public bool IsEmpty => Item == null;

        internal void Clear()
        {
            Item = null;
            Count = 0;
        }
    }
}
