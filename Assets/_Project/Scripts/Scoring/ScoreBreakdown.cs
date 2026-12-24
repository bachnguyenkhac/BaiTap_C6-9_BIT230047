using System;

namespace DungeonAdventure.Scoring
{
    /// <summary>Chi tiết cách tính điểm của một lượt chơi, để hiển thị ở màn hình kết quả.</summary>
    public readonly struct ScoreBreakdown
    {
        public ScoreBreakdown(int levelPoints, int goldPoints, int upgradePoints, int equipmentPoints,
            int victoryPoints, int timePoints)
        {
            LevelPoints = levelPoints;
            GoldPoints = goldPoints;
            UpgradePoints = upgradePoints;
            EquipmentPoints = equipmentPoints;
            VictoryPoints = victoryPoints;
            TimePoints = timePoints;
        }

        public int LevelPoints { get; }
        public int GoldPoints { get; }
        public int UpgradePoints { get; }
        public int EquipmentPoints { get; }
        public int VictoryPoints { get; }
        public int TimePoints { get; }
        public int Total => LevelPoints + GoldPoints + UpgradePoints + EquipmentPoints + VictoryPoints + TimePoints;

        /// <summary>Ví dụ: "Cấp 6 × 200  +1200".</summary>
        public static string Line(string label, int count, int unitPoints)
        {
            return $"{label} {count} × {unitPoints}  +{ScoreRules.Format(count * unitPoints)}";
        }
    }
}
