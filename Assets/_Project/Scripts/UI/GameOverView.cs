using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Màn hình thua kèm điểm và thứ hạng. Nút chơi lại dùng bản lưu gần nhất.</summary>
    public sealed class GameOverView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private LeaderboardService leaderboard;
        [SerializeField] private Button retryButton;
        [SerializeField] private TMP_Text scoreLabel;

        private void OnEnable()
        {
            retryButton.interactable = session.HasSave;

            if (leaderboard == null || !leaderboard.HasLastResult || leaderboard.LastPlacement.Entry == null)
            {
                scoreLabel.text = string.Empty;
                return;
            }

            ScorePlacement placement = leaderboard.LastPlacement;
            ScoreEntry entry = placement.Entry;
            string rank = placement.IsNewRecord
                ? "Kỷ lục mới!"
                : placement.OnBoard ? $"Hạng #{placement.Rank}" : $"Chưa vào top {Leaderboard.Capacity}";
            scoreLabel.text = $"Điểm  {entry.FormattedScore}  ·  {rank}";
        }
    }
}
