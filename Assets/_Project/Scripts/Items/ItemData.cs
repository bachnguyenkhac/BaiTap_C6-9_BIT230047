using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Dữ liệu chung của một vật phẩm. Chìa khóa dùng thẳng lớp này.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Items/Basic Item", fileName = "Item")]
    public class ItemData : ScriptableObject
    {
        [Tooltip("Mã dùng trong file lưu. Không đổi sau khi đã phát hành.")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Sprite icon;
        [SerializeField] private ItemType type = ItemType.Key;
        [SerializeField, Min(1)] private int maxStack = 1;

        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public ItemType Type => type;
        public int MaxStack => maxStack;
    }
}
