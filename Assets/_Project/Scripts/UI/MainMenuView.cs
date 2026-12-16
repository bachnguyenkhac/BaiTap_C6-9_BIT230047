using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Màn hình chính. Nút Tiếp tục chỉ bật khi có file lưu dùng được.</summary>
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private GameStateEventChannel stateChanged;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private GameObject settingsPanel;

        private void OnEnable()
        {
            stateChanged.Raised += OnStateChanged;
            settingsButton.onClick.AddListener(OpenSettings);
            settingsPanel.SetActive(false);
            Refresh();
        }

        private void OnDisable()
        {
            stateChanged.Raised -= OnStateChanged;
            settingsButton.onClick.RemoveListener(OpenSettings);
        }

        private void OnStateChanged(GameState state) => Refresh();

        private void Refresh()
        {
            continueButton.interactable = session.HasSave;
        }

        private void OpenSettings()
        {
            settingsPanel.SetActive(true);
        }
    }
}
