using System;
using DungeonAdventure.InventorySystem;
using DungeonAdventure.Items;

namespace DungeonAdventure.Player
{
    public enum UpgradeType
    {
        Health,
        Attack,
        Defense
    }

    /// <summary>
    /// Toàn bộ tiến trình của người chơi, tồn tại xuyên suốt các màn. Là lớp C# thuần,
    /// các component trên nhân vật đọc và ghi vào đây.
    /// </summary>
    public sealed class PlayerProfile
    {
        public const int InventoryCapacity = 20;

        private int health;
        private int shield;
        private int mana;
        private WeaponSlot selectedWeapon;

        public PlayerProfile()
        {
            Inventory.Changed += NotifyChanged;
            Wallet.Changed += NotifyChanged;
            Equipment.Changed += NotifyStatsChanged;
        }

        /// <summary>Bất kỳ thông tin nào thay đổi (HUD nghe sự kiện này).</summary>
        public event Action Changed;

        /// <summary>Cấp độ, trang bị hoặc nâng cấp thay đổi nên chỉ số cần tính lại.</summary>
        public event Action StatsChanged;

        public Inventory Inventory { get; } = new Inventory(InventoryCapacity);
        public EquipmentSlots Equipment { get; } = new EquipmentSlots();
        public Wallet Wallet { get; } = new Wallet();

        public int Level { get; private set; } = 1;
        public int Experience { get; private set; }
        public int HealthUpgrades { get; private set; }
        public int AttackUpgrades { get; private set; }
        public int DefenseUpgrades { get; private set; }
        public int TotalUpgrades => HealthUpgrades + AttackUpgrades + DefenseUpgrades;

        public string SceneName { get; set; } = string.Empty;
        public string SpawnPointId { get; set; } = string.Empty;
        public float PlayTime { get; set; }

        public int Health
        {
            get => health;
            set => Set(ref health, value);
        }

        /// <summary>Máu ảo hiện tại (do trang bị cộng), hấp thụ sát thương trước khi trừ máu.</summary>
        public int Shield
        {
            get => shield;
            set => Set(ref shield, value);
        }

        public int Mana
        {
            get => mana;
            set => Set(ref mana, value);
        }

        /// <summary>Vũ khí dùng cho đòn đánh thường, đổi bằng phím 1 và 2.</summary>
        public WeaponSlot SelectedWeapon
        {
            get => selectedWeapon;
            set
            {
                if (selectedWeapon != value)
                {
                    selectedWeapon = value;
                    NotifyChanged();
                }
            }
        }

        /// <returns>Số cấp vừa tăng.</returns>
        public int AddExperience(int amount, PlayerConfig config)
        {
            if (amount <= 0 || Level >= config.maxLevel)
            {
                return 0;
            }

            int gained = 0;
            Experience += amount;
            while (Level < config.maxLevel && Experience >= ProgressionRules.ExperienceToNext(Level, config))
            {
                Experience -= ProgressionRules.ExperienceToNext(Level, config);
                Level++;
                gained++;
            }

            if (Level >= config.maxLevel)
            {
                Experience = 0;
            }

            if (gained > 0)
            {
                NotifyStatsChanged();
            }
            else
            {
                NotifyChanged();
            }

            return gained;
        }

        /// <summary>Trang bị một món đang có trong túi; món cũ (nếu có) được cất lại vào túi.</summary>
        /// <returns>False nếu trong túi không có món này.</returns>
        public bool EquipFromInventory(EquipmentData item)
        {
            if (item == null || !Inventory.TryRemove(item))
            {
                return false;
            }

            EquipmentData previous = Equipment.Equip(item);
            if (previous != null)
            {
                Inventory.TryAdd(previous);
            }

            return true;
        }

        public bool TryBuyUpgrade(UpgradeType type, PlayerConfig config)
        {
            if (!Wallet.TrySpend(ProgressionRules.UpgradeCost(TotalUpgrades, config)))
            {
                return false;
            }

            switch (type)
            {
                case UpgradeType.Health: HealthUpgrades++; break;
                case UpgradeType.Attack: AttackUpgrades++; break;
                case UpgradeType.Defense: DefenseUpgrades++; break;
            }

            NotifyStatsChanged();
            return true;
        }

        internal void RestoreProgress(int level, int experience, int healthUp, int attackUp, int defenseUp)
        {
            Level = Math.Max(1, level);
            Experience = Math.Max(0, experience);
            HealthUpgrades = Math.Max(0, healthUp);
            AttackUpgrades = Math.Max(0, attackUp);
            DefenseUpgrades = Math.Max(0, defenseUp);
        }

        private void Set(ref int field, int value)
        {
            if (field != value)
            {
                field = value;
                NotifyChanged();
            }
        }

        private void NotifyChanged() => Changed?.Invoke();

        private void NotifyStatsChanged()
        {
            StatsChanged?.Invoke();
            Changed?.Invoke();
        }
    }
}
