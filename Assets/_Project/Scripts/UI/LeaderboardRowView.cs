using DungeonAdventure.Scoring;
using TMPro;
using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>Một dòng trên bảng xếp hạng: hạng, người chơi, điểm, cấp, thời gian, kết quả, ngày.</summary>
    public sealed class LeaderboardRowView : MonoBehaviour
    {
        private static readonly Color32 Gold = new Color32(0xE8, 0xB9, 0x4A, 0xFF);
        private static readonly Color32 Parchment = new Color32(0xEF, 0xE6, 0xD2, 0xFF);
        private static readonly Color32 Defeat = new Color32(0xD9, 0x8C, 0x8C, 0xFF);
        private static readonly Color32 Muted = new Color32(0xBD, 0xB3, 0xA0, 0xFF);

        [SerializeField] private TMP_Text rankLabel;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text scoreLabel;
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text timeLabel;
        [SerializeField] private TMP_Text resultLabel;
        [SerializeField] private TMP_Text dateLabel;

        public void Show(int rank, ScoreEntry entry, bool isCurrentRun)
        {
            Color main = isCurrentRun ? Gold : Parchment;
            rankLabel.text = rank.ToString();
            rankLabel.color = main;
            nameLabel.text = entry.playerName;
            nameLabel.color = main;
            scoreLabel.text = entry.FormattedScore;
            scoreLabel.color = isCurrentRun ? Gold : Parchment;
            levelLabel.text = entry.level.ToString();
            levelLabel.color = main;
            timeLabel.text = entry.FormattedTime;
            timeLabel.color = main;
            resultLabel.text = entry.victory ? "Chiến thắng" : "Gục ngã";
            resultLabel.color = entry.victory ? Gold : Defeat;
            dateLabel.text = entry.FormattedShortDate;
            dateLabel.color = Muted;
        }
    }
}
