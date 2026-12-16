using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Màn hình chính. Chỉ chuyển cú bấm nút thành sự kiện, không chứa logic game.</summary>
    public sealed class MainMenuView : MonoBehaviour
    {
        [Header("Nút bấm")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Kênh sự kiện phát ra")]
        [SerializeField] private GameEventChannel newGameRequested;
        [SerializeField] private GameEventChannel quitRequested;

        private void Awake()
        {
            // Tiếp tục cần hệ thống lưu (Giai đoạn 10), Cài đặt cần bảng Settings (Giai đoạn 8).
            continueButton.interactable = false;
            settingsButton.interactable = false;
        }

        private void OnEnable()
        {
            newGameButton.onClick.AddListener(newGameRequested.Raise);
            quitButton.onClick.AddListener(quitRequested.Raise);
        }

        private void OnDisable()
        {
            newGameButton.onClick.RemoveListener(newGameRequested.Raise);
            quitButton.onClick.RemoveListener(quitRequested.Raise);
        }
    }
}
