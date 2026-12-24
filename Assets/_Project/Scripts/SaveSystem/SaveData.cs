using System;
using System.Collections.Generic;

namespace DungeonAdventure.SaveSystem
{
    /// <summary>Nội dung file lưu. Chỉ chứa kiểu đơn giản để JsonUtility đọc được.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;

        /// <summary>Mã lượt chơi để gom thành tích trên bảng xếp hạng; bản lưu cũ có thể không có.</summary>
        public string runId;
        public string scene;
        public string spawnPoint;
        public float playTime;

        public int level;
        public int experience;
        public int health;
        public int mana;
        public int gold;
        public int healthUpgrades;
        public int attackUpgrades;
        public int defenseUpgrades;

        /// <summary>Vũ khí đang chọn (WeaponSlot); bản lưu cũ không có nên mặc định là kiếm.</summary>
        public int selectedWeapon;

        public List<ItemEntry> inventory = new List<ItemEntry>();
        public List<string> equipment = new List<string>();
        public List<string> completedObjects = new List<string>();

        [Serializable]
        public struct ItemEntry
        {
            public string id;
            public int count;
        }
    }
}
