namespace DungeonAdventure.Items
{
    /// <summary>Phân loại vật phẩm theo cách sử dụng trong túi đồ.</summary>
    public enum ItemType
    {
        Consumable,
        Key,
        Equipment
    }

    /// <summary>Các ô trang bị mà vật phẩm thuộc loại Equipment có thể mặc.</summary>
    public enum EquipmentSlotType
    {
        Weapon,
        Armor,
        Accessory,

        // Thêm ở cuối vì giá trị số đã được ghi trong các asset trang bị.
        Ranged
    }
}
