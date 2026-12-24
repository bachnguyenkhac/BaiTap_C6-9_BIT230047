using System.Collections.Generic;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Bảng xếp hạng 10 thành tích cao nhất kèm ô đổi tên người chơi.</summary>
    public sealed class LeaderboardView : MonoBehaviour
    {
        [SerializeField] private LeaderboardService leaderboard;
        [SerializeField] private GameSession session;
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private LeaderboardRowView[] rows;
        [SerializeField] private GameObject emptyLabel;
        [SerializeField] private Button closeButton;

        private void OnEnable()
        {
            nameInput.SetTextWithoutNotify(leaderboard.PlayerName);
            nameInput.onEndEdit.AddListener(OnNameSubmitted);
            closeButton.onClick.AddListener(Close);
            leaderboard.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            nameInput.onEndEdit.RemoveListener(OnNameSubmitted);
            closeButton.onClick.RemoveListener(Close);
            leaderboard.Changed -= Refresh;
        }

        private void OnNameSubmitted(string value)
        {
            leaderboard.PlayerName = value;
            nameInput.SetTextWithoutNotify(leaderboard.PlayerName);
        }

        private void Refresh()
        {
            IReadOnlyList<ScoreEntry> entries = leaderboard.Entries;
            int shown = Mathf.Min(entries.Count, rows.Length);
            for (int i = 0; i < rows.Length; i++)
            {
                bool visible = i < shown;
                rows[i].gameObject.SetActive(visible);
                if (!visible)
                {
                    continue;
                }

                ScoreEntry entry = entries[i];
                bool currentRun = session != null && session.IsActive && entry.runId == session.RunId;
                rows[i].Show(i + 1, entry, currentRun);
            }

            emptyLabel.SetActive(shown == 0);
        }

        private void Close()
        {
            gameObject.SetActive(false);
        }
    }
}
