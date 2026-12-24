using System;
using System.Globalization;
using DungeonAdventure.Items;
using DungeonAdventure.Player;

namespace DungeonAdventure.Scoring
{
    /// <summary>
    /// Công thức tính điểm cho một lượt chơi. Điểm càng cao thì thứ hạng trên bảng xếp hạng càng cao.
    /// Công thức thuần C#, không phụ thuộc Unity để test trực tiếp.
    /// </summary>
    public static class ScoreRules
    {
        /// <summary>Mỗi cấp độ nhân vật.</summary>
        public const int LevelPoints = 200;

        /// <summary>Mỗi lần nâng cấp ở bàn thờ (máu, tấn công hoặc phòng thủ).</summary>
        public const int UpgradePoints = 150;

        /// <summary>Mỗi món trang bị đang mặc.</summary>
        public const int EquipmentPoints = 100;

        /// <summary>Thưởng khi hạ được Boss Chúa Ngục.</summary>
        public const int VictoryBonus = 5000;

        /// <summary>Thưởng thời gian tối đa khi thắng: về đích dưới 30 phút thì mỗi giây còn dư được 1 điểm.</summary>
        public const int TimeBonusLimitSeconds = 1800;

        public static ScoreBreakdown Calculate(int level, int gold, int upgrades, int equipmentCount,
            int playTimeSeconds, bool victory)
        {
            level = Math.Max(0, level);
            gold = Math.Max(0, gold);
            upgrades = Math.Max(0, upgrades);
            equipmentCount = Math.Max(0, equipmentCount);
            playTimeSeconds = Math.Max(0, playTimeSeconds);

            int timePoints = victory ? Math.Max(0, TimeBonusLimitSeconds - playTimeSeconds) : 0;
            return new ScoreBreakdown(
                level * LevelPoints,
                gold,
                upgrades * UpgradePoints,
                equipmentCount * EquipmentPoints,
                victory ? VictoryBonus : 0,
                timePoints);
        }

        /// <summary>Tính điểm từ hồ sơ nhân vật: cấp, vàng, số lần nâng cấp, trang bị đang mặc, thời gian chơi.</summary>
        public static ScoreBreakdown Calculate(PlayerProfile profile, bool victory)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            // Cung có sẵn cho mọi người nên không tính điểm, nhờ vậy điểm cũ và mới vẫn so được.
            int equipment = 0;
            foreach (EquipmentData item in profile.Equipment.All)
            {
                if (item != null && item.Slot != EquipmentSlotType.Ranged)
                {
                    equipment++;
                }
            }

            int seconds = (int)Math.Floor(Math.Max(0f, profile.PlayTime));
            return Calculate(profile.Level, profile.Wallet.Gold, profile.TotalUpgrades, equipment, seconds, victory);
        }

        /// <summary>Định dạng số điểm kiểu Việt Nam: 8650 thành "8.650".</summary>
        public static string Format(int score)
        {
            return score.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
        }

        /// <summary>Định dạng thời gian chơi: 255 giây thành "04:15", từ 1 giờ trở lên có thêm giờ.</summary>
        public static string FormatTime(float seconds)
        {
            int total = Math.Max(0, (int)Math.Floor(seconds));
            int hours = total / 3600;
            int minutes = total / 60 % 60;
            int secs = total % 60;
            return hours > 0 ? $"{hours}:{minutes:00}:{secs:00}" : $"{minutes:00}:{secs:00}";
        }
    }
}
