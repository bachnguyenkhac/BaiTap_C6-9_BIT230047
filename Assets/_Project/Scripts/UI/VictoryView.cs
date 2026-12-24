using System.Text;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using TMPro;
using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>Màn hình chiến thắng kèm thống kê lượt chơi, điểm chi tiết và thứ hạng trên bảng xếp hạng.</summary>
    public sealed class VictoryView : MonoBehaviour
    {
        private static readonly Color Gold = new Color32(0xE8, 0xB9, 0x4A, 0xFF);
        private static readonly Color Parchment = new Color32(0xEF, 0xE6, 0xD2, 0xFF);

        [SerializeField] private GameSession session;
        [SerializeField] private LeaderboardService leaderboard;
        [SerializeField] private TMP_Text summaryLabel;
        [SerializeField] private TMP_Text scoreLabel;
        [SerializeField] private TMP_Text breakdownLabel;
        [SerializeField] private TMP_Text rankLabel;

        private void OnEnable()
        {
            summaryLabel.text = $"Thời gian  {ScoreRules.FormatTime(session.Profile.PlayTime)}\n" +
                                $"Cấp độ  {session.Profile.Level}\n" +
                                $"Vàng  {ScoreRules.Format(session.Profile.Wallet.Gold)}";

            if (leaderboard == null || !leaderboard.HasLastResult || leaderboard.LastPlacement.Entry == null)
            {
                scoreLabel.text = string.Empty;
                breakdownLabel.text = string.Empty;
                rankLabel.text = string.Empty;
                return;
            }

            ScorePlacement placement = leaderboard.LastPlacement;
            ScoreEntry entry = placement.Entry;
            ScoreBreakdown breakdown = leaderboard.LastBreakdown;
            scoreLabel.text = $"Điểm  {entry.FormattedScore}";
            breakdownLabel.text = breakdown.Total == entry.score ? BuildBreakdown(breakdown, entry) : string.Empty;

            if (placement.IsNewRecord)
            {
                rankLabel.text = "KỶ LỤC MỚI!  ·  Hạng #1";
                rankLabel.color = Gold;
            }
            else if (placement.OnBoard)
            {
                rankLabel.text = $"Hạng #{placement.Rank} trên bảng xếp hạng";
                rankLabel.color = Parchment;
            }
            else
            {
                rankLabel.text = $"Chưa vào top {Leaderboard.Capacity} bảng xếp hạng";
                rankLabel.color = Parchment;
            }
        }

        private static string BuildBreakdown(ScoreBreakdown breakdown, ScoreEntry entry)
        {
            int upgrades = breakdown.UpgradePoints / ScoreRules.UpgradePoints;
            int equipment = breakdown.EquipmentPoints / ScoreRules.EquipmentPoints;
            var text = new StringBuilder();
            text.Append(ScoreBreakdown.Line("Cấp", entry.level, ScoreRules.LevelPoints));
            text.Append("   ·   Vàng  +").Append(ScoreRules.Format(breakdown.GoldPoints));
            text.Append("   ·   Nâng cấp ").Append(upgrades).Append(" × ").Append(ScoreRules.UpgradePoints)
                .Append("  +").Append(ScoreRules.Format(breakdown.UpgradePoints));
            text.Append('\n');
            text.Append("Trang bị ").Append(equipment).Append(" × ").Append(ScoreRules.EquipmentPoints)
                .Append("  +").Append(ScoreRules.Format(breakdown.EquipmentPoints));
            if (breakdown.VictoryPoints > 0)
            {
                text.Append("   ·   Hạ Boss  +").Append(ScoreRules.Format(breakdown.VictoryPoints));
            }

            if (breakdown.TimePoints > 0)
            {
                text.Append("   ·   Thời gian  +").Append(ScoreRules.Format(breakdown.TimePoints));
            }

            return text.ToString();
        }
    }
}
