using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Màn hình chính. Nút Tiếp tục chỉ bật khi có file lưu dùng được; hiện kỷ lục điểm cao.</summary>
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private LeaderboardService leaderboard;
        [SerializeField] private GameStateEventChannel stateChanged;
        [SerializeField] private GameEventChannel newGameRequested;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button leaderboardButton;
        [SerializeField] private TMP_Text highscoreLabel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject leaderboardPanel;
        [Tooltip("Hỏi lại trước khi ghi đè bản lưu.")]
        [SerializeField] private GameObject confirmNewGamePanel;
        [SerializeField] private Button cancelNewGameButton;

        private void OnEnable()
        {
            stateChanged.Raised += OnStateChanged;
            newGameButton.onClick.AddListener(StartNewGame);
            cancelNewGameButton.onClick.AddListener(CloseConfirm);
            settingsButton.onClick.AddListener(OpenSettings);
            leaderboardButton.onClick.AddListener(OpenLeaderboard);
            leaderboard.Changed += RefreshHighscore;
            settingsPanel.SetActive(false);
            leaderboardPanel.SetActive(false);
            confirmNewGamePanel.SetActive(false);
            Refresh();
            RefreshHighscore();
        }

        private void OnDisable()
        {
            stateChanged.Raised -= OnStateChanged;
            newGameButton.onClick.RemoveListener(StartNewGame);
            cancelNewGameButton.onClick.RemoveListener(CloseConfirm);
            settingsButton.onClick.RemoveListener(OpenSettings);
            leaderboardButton.onClick.RemoveListener(OpenLeaderboard);
            leaderboard.Changed -= RefreshHighscore;
        }

        private void OnStateChanged(GameState state) => Refresh();

        private void Refresh()
        {
            continueButton.interactable = session.HasSave;
        }

        private void RefreshHighscore()
        {
            ScoreEntry best = leaderboard.BestEntry;
            highscoreLabel.text = best == null
                ? "Chưa có kỷ lục"
                : $"Kỷ lục: {best.FormattedScore}  ·  {best.playerName}";
        }

        private void StartNewGame()
        {
            if (session.HasSave)
            {
                confirmNewGamePanel.SetActive(true);
            }
            else
            {
                newGameRequested.Raise();
            }
        }

        private void CloseConfirm()
        {
            confirmNewGamePanel.SetActive(false);
        }

        private void OpenSettings()
        {
            settingsPanel.SetActive(true);
        }

        private void OpenLeaderboard()
        {
            leaderboardPanel.SetActive(true);
        }
    }
}
