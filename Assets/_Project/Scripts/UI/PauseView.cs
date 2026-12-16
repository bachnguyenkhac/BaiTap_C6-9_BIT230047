using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Bảng tạm dừng. Các nút Tiếp tục và Về menu dùng RaiseEventButton.</summary>
    public sealed class PauseView : MonoBehaviour
    {
        [SerializeField] private Button settingsButton;
        [SerializeField] private GameObject settingsPanel;

        private void OnEnable()
        {
            settingsPanel.SetActive(false);
            settingsButton.onClick.AddListener(OpenSettings);
        }

        private void OnDisable()
        {
            settingsButton.onClick.RemoveListener(OpenSettings);
        }

        private void OpenSettings()
        {
            settingsPanel.SetActive(true);
        }
    }
}
