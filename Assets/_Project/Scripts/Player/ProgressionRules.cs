using DungeonAdventure.Items;

namespace DungeonAdventure.Player
{
    /// <summary>Mọi công thức tiến trình nằm ở đây để dễ cân bằng và kiểm thử.</summary>
    public static class ProgressionRules
    {
        public static int ExperienceToNext(int level, PlayerConfig config)
        {
            return level * config.experiencePerLevel;
        }

        public static int UpgradeCost(int upgradesBought, PlayerConfig config)
        {
            return config.upgradeBaseCost * (upgradesBought + 1);
        }

        public static StatBlock CalculateStats(PlayerProfile profile, PlayerConfig config)
        {
            int levelsGained = profile.Level - 1;
            int health = config.baseHealth + levelsGained * config.healthPerLevel
                                           + profile.HealthUpgrades * config.upgradeHealth;
            int attack = config.baseAttack + levelsGained * config.attackPerLevel
                                           + profile.AttackUpgrades * config.upgradeAttack;

            // Phòng thủ tăng 1 ở các cấp lẻ 3, 5, 7, 9.
            int defense = config.baseDefense + levelsGained / 2 + profile.DefenseUpgrades * config.upgradeDefense;
            int shield = 0;
            int sword = 0;
            int bow = 0;

            foreach (EquipmentData item in profile.Equipment.All)
            {
                health += item.MaxHealthBonus;
                switch (item.Slot)
                {
                    case EquipmentSlotType.Weapon: sword += item.AttackBonus; break;
                    case EquipmentSlotType.Ranged: bow += item.AttackBonus; break;
                    default: attack += item.AttackBonus; break;
                }

                defense += item.DefenseBonus;
                shield += item.ShieldBonus;
            }

            return new StatBlock(health, config.baseMana, attack + sword, attack + bow, defense, shield, config.moveSpeed);
        }
    }
}
