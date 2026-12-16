using DungeonAdventure.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Màn hình thua. Nút chơi lại dùng bản lưu gần nhất.</summary>
    public sealed class GameOverView : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private Button retryButton;

        private void OnEnable()
        {
            retryButton.interactable = session.HasSave;
        }
    }
}
