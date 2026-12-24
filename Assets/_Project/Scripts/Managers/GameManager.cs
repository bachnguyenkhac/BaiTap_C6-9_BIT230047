using System.Collections;
using DungeonAdventure.Core;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using UnityEngine;

namespace DungeonAdventure.Managers
{
    /// <summary>
    /// Điều khiển luồng chính của game: trạng thái, thời gian và lúc nào được nhập liệu.
    /// Sống trong Scene Bootstrap. Các hệ thống khác nói chuyện với nó qua kênh sự kiện.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        private const float GameOverDelay = 1.3f;
        private const float VictoryDelay = 2.2f;
        private const float RetryHealthRatio = 0.5f;

        [Header("Thành phần")]
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private SaveManager saveManager;
        [SerializeField] private InputReader inputReader;
        [SerializeField] private GameSession session;
        [SerializeField] private LeaderboardService leaderboard;

        [Header("Kênh sự kiện nhận vào")]
        [SerializeField] private GameEventChannel newGameRequested;
        [SerializeField] private GameEventChannel continueRequested;
        [SerializeField] private GameEventChannel mainMenuRequested;
        [SerializeField] private GameEventChannel quitRequested;
        [SerializeField] private GameEventChannel resumeRequested;
        [SerializeField] private GameEventChannel pauseRequested;
        [SerializeField] private GameEventChannel inventoryRequested;
        [SerializeField] private GameEventChannel upgradeRequested;
        [SerializeField] private GameEventChannel playerDied;
        [SerializeField] private GameEventChannel bossDied;
        [SerializeField] private StringEventChannel levelRequested;

        [Header("Kênh sự kiện phát ra")]
        [SerializeField] private GameStateEventChannel stateChanged;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip gameOverClip;
        [SerializeField] private AudioClip victoryClip;

        private Coroutine endingRoutine;

        public GameState State { get; private set; } = GameState.Booting;

        private void OnEnable()
        {
            inputReader.Initialize();
            inputReader.PausePressed += TogglePause;
            inputReader.InventoryPressed += ToggleInventory;
            newGameRequested.Raised += StartNewGame;
            continueRequested.Raised += ContinueGame;
            mainMenuRequested.Raised += OpenMainMenu;
            quitRequested.Raised += QuitGame;
            resumeRequested.Raised += Resume;
            pauseRequested.Raised += TogglePause;
            inventoryRequested.Raised += ToggleInventory;
            upgradeRequested.Raised += OpenUpgrade;
            playerDied.Raised += OnPlayerDied;
            bossDied.Raised += OnBossDied;
            levelRequested.Raised += OpenNextLevel;
        }

        private void Start()
        {
            Application.targetFrameRate = 60;
            leaderboard.Reload();

            if (!sceneLoader.TryAdoptOpenScene())
            {
                OpenMainMenu();
                return;
            }

            bool isMenu = sceneLoader.CurrentScene == SceneNames.MainMenu;
            ChangeState(isMenu ? GameState.MainMenu : GameState.Playing);
        }

        private void OnDisable()
        {
            inputReader.PausePressed -= TogglePause;
            inputReader.InventoryPressed -= ToggleInventory;
            newGameRequested.Raised -= StartNewGame;
            continueRequested.Raised -= ContinueGame;
            mainMenuRequested.Raised -= OpenMainMenu;
            quitRequested.Raised -= QuitGame;
            resumeRequested.Raised -= Resume;
            pauseRequested.Raised -= TogglePause;
            inventoryRequested.Raised -= ToggleInventory;
            upgradeRequested.Raised -= OpenUpgrade;
            playerDied.Raised -= OnPlayerDied;
            bossDied.Raised -= OnBossDied;
            levelRequested.Raised -= OpenNextLevel;
            inputReader.Shutdown();
            session.Clear();
            Time.timeScale = 1f;
        }

        // Mất focus (chuyển ứng dụng trên điện thoại) thì tự tạm dừng.
        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused && State == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
        }

        private void StartNewGame()
        {
            if (!sceneLoader.IsLoading)
            {
                session.StartNew();
                OpenLevel(SceneNames.Dungeon01);
            }
        }

        private void ContinueGame()
        {
            if (!sceneLoader.IsLoading && saveManager.TryLoad())
            {
                // Bản lưu lúc gần chết mà hồi sinh y nguyên thì dễ kẹt, nên chơi lại được hồi bớt máu.
                if (State == GameState.GameOver)
                {
                    session.EnsureMinimumHealth(RetryHealthRatio);
                }

                OpenLevel(session.Profile.SceneName);
            }
        }

        private void OpenNextLevel(string sceneName)
        {
            session.Profile.SpawnPointId = string.Empty;
            OpenLevel(sceneName);
        }

        private void OpenLevel(string sceneName)
        {
            CancelEnding();
            inputReader.SetEnabled(gameplay: false, system: false);
            Time.timeScale = 1f;
            sceneLoader.Load(sceneName, () =>
            {
                session.Profile.SceneName = sceneName;
                saveManager.Save();
                ChangeState(GameState.Playing);
            });
        }

        private void OpenMainMenu()
        {
            CancelEnding();
            inputReader.SetEnabled(gameplay: false, system: false);
            Time.timeScale = 1f;
            sceneLoader.Load(SceneNames.MainMenu, () => ChangeState(GameState.MainMenu));
        }

        private void TogglePause()
        {
            if (State == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
            else
            {
                Resume();
            }
        }

        private void ToggleInventory()
        {
            if (State == GameState.Playing)
            {
                ChangeState(GameState.Inventory);
            }
            else if (State == GameState.Inventory)
            {
                Resume();
            }
        }

        private void OpenUpgrade()
        {
            if (State == GameState.Playing)
            {
                ChangeState(GameState.Upgrade);
            }
        }

        private void Resume()
        {
            if (State == GameState.Paused || State == GameState.Inventory || State == GameState.Upgrade)
            {
                ChangeState(GameState.Playing);
            }
        }

        private void OnPlayerDied()
        {
            if (endingRoutine == null)
            {
                endingRoutine = StartCoroutine(EndingRoutine(GameState.GameOver, GameOverDelay, gameOverClip));
            }
        }

        private void OnBossDied()
        {
            // Mũi tên còn bay có thể hạ Boss sau khi nhân vật đã gục: ai gục trước tính trước.
            if (endingRoutine != null)
            {
                return;
            }

            endingRoutine = StartCoroutine(EndingRoutine(GameState.Victory, VictoryDelay, victoryClip));
        }

        private IEnumerator EndingRoutine(GameState result, float delay, AudioClip clip)
        {
            inputReader.SetEnabled(gameplay: result == GameState.Victory, system: false);
            yield return new WaitForSecondsRealtime(delay);

            endingRoutine = null;
            if (result == GameState.Victory)
            {
                // Ghi điểm lên bảng xếp hạng trước khi xóa bản lưu: đã phá đảo thì không còn gì để tiếp tục.
                leaderboard.Record(session, victory: true);
                saveManager.DeleteSave();
            }
            else
            {
                // Lượt chơi kết thúc ở màn thua cũng được ghi nhận; chơi lại từ bản lưu sẽ cập nhật cùng dòng.
                leaderboard.Record(session, victory: false);
            }

            sfxRequested.RaiseIfSet(clip);
            ChangeState(result);
        }

        private void CancelEnding()
        {
            if (endingRoutine != null)
            {
                StopCoroutine(endingRoutine);
                endingRoutine = null;
            }
        }

        private void ChangeState(GameState newState)
        {
            State = newState;
            bool playing = newState == GameState.Playing;
            Time.timeScale = playing || newState == GameState.MainMenu ? 1f : 0f;

            bool menuOpen = newState == GameState.Paused || newState == GameState.Inventory || newState == GameState.Upgrade;
            inputReader.SetEnabled(gameplay: playing, system: playing || menuOpen);
            stateChanged.Raise(newState);
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
