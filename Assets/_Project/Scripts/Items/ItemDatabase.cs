using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Danh sách mọi vật phẩm, dùng để đổi mã trong file lưu thành dữ liệu.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Items/Item Database", fileName = "ItemDatabase")]
    public sealed class ItemDatabase : ScriptableObject
    {
        [SerializeField] private ItemData[] items = new ItemData[0];

        public ItemData Find(string id)
        {
            foreach (ItemData item in items)
            {
                if (item != null && item.Id == id)
                {
                    return item;
                }
            }

            return null;
        }
    }
}
