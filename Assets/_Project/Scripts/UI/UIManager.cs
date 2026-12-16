using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DungeonAdventure.UI
{
    /// <summary>Bật đúng bảng giao diện theo trạng thái game. Không chứa logic gameplay.</summary>
    public sealed class UIManager : MonoBehaviour
    {
        [SerializeField] private GameStateEventChannel stateChanged;
        [SerializeField] private GameObject hud;
        [SerializeField] private GameObject touchControls;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject upgradePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject victoryPanel;

        [Tooltip("Bật để hiện nút cảm ứng ngay trên máy tính, dùng khi chỉnh bố cục.")]
        [SerializeField] private bool forceTouchControls;

        private bool usesTouch;

        private void Awake()
        {
            usesTouch = forceTouchControls || Application.isMobilePlatform;
            Show(GameState.Playing);
        }

        private void OnEnable()
        {
            stateChanged.Raised += Show;
        }

        private void OnDisable()
        {
            stateChanged.Raised -= Show;
        }

        private void Show(GameState state)
        {
            bool playing = state == GameState.Playing;
            if (EventSystem.current != null)
            {
                // Bỏ chọn nút cũ, nếu không nút Tương tác (South) có thể vô tình bấm lại nó.
                EventSystem.current.SetSelectedGameObject(null);
            }

            hud.SetActive(state != GameState.GameOver && state != GameState.Victory);
            touchControls.SetActive(usesTouch && playing);
            inventoryPanel.SetActive(state == GameState.Inventory);
            pausePanel.SetActive(state == GameState.Paused);
            upgradePanel.SetActive(state == GameState.Upgrade);
            gameOverPanel.SetActive(state == GameState.GameOver);
            victoryPanel.SetActive(state == GameState.Victory);
        }
    }
}
