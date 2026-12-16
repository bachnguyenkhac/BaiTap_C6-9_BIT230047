using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Kênh yêu cầu dùng một vật phẩm. Túi đồ phát, ItemUser trên nhân vật nghe.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Events/Item Event", fileName = "ItemEvent")]
    public sealed class ItemEventChannel : EventChannel<ItemData>
    {
    }
}
