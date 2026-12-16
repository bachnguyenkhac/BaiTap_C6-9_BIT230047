using DungeonAdventure.Core;
using DungeonAdventure.Player;
using UnityEngine;

namespace DungeonAdventure.Managers
{
    /// <summary>
    /// Điều khiển luồng chính của game: trạng thái, thời gian và lúc nào được nhập liệu.
    /// Sống trong Scene Bootstrap. Các hệ thống khác nói chuyện với nó qua kênh sự kiện.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        [Header("Thành phần trong Bootstrap")]
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] private InputReader inputReader;

        [Header("Kênh sự kiện nhận vào")]
        [SerializeField] private GameEventChannel newGameRequested;
        [SerializeField] private GameEventChannel mainMenuRequested;
        [SerializeField] private GameEventChannel quitRequested;

        [Header("Kênh sự kiện phát ra")]
        [SerializeField] private GameStateEventChannel stateChanged;

        public GameState State { get; private set; } = GameState.Booting;

        private bool HasAllReferences =>
            sceneLoader != null && inputReader != null && newGameRequested != null &&
            mainMenuRequested != null && quitRequested != null && stateChanged != null;

        private void Awake()
        {
            if (!HasAllReferences)
            {
                Debug.LogError("GameManager còn thiếu tham chiếu trong Inspector.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            inputReader.Initialize();
            newGameRequested.Raised += StartNewGame;
            mainMenuRequested.Raised += OpenMainMenu;
            quitRequested.Raised += QuitGame;
        }

        private void Start()
        {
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
            if (!HasAllReferences)
            {
                return;
            }

            newGameRequested.Raised -= StartNewGame;
            mainMenuRequested.Raised -= OpenMainMenu;
            quitRequested.Raised -= QuitGame;
            inputReader.Shutdown();
        }

        private void StartNewGame()
        {
            sceneLoader.Load(SceneNames.Dungeon01, () => ChangeState(GameState.Playing));
        }

        private void OpenMainMenu()
        {
            sceneLoader.Load(SceneNames.MainMenu, () => ChangeState(GameState.MainMenu));
        }

        private void ChangeState(GameState newState)
        {
            State = newState;
            Time.timeScale = newState == GameState.Paused ? 0f : 1f;

            bool playing = newState == GameState.Playing;
            inputReader.SetEnabled(gameplay: playing, system: playing || newState == GameState.Paused);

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
