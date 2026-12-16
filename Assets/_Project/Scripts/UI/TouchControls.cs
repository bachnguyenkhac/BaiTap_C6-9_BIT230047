using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>
    /// Cụm nút cảm ứng. Joystick và nút bấm là On-Screen Control của Input System (giả lập gamepad),
    /// lớp này chỉ ẩn hiện nút tương tác khi có vật thể ở gần.
    /// </summary>
    public sealed class TouchControls : MonoBehaviour
    {
        [SerializeField] private StringEventChannel promptChanged;
        [SerializeField] private GameObject interactButton;

        private void Awake()
        {
            interactButton.SetActive(false);
        }

        private void OnEnable()
        {
            promptChanged.Raised += OnPromptChanged;
        }

        private void OnDisable()
        {
            promptChanged.Raised -= OnPromptChanged;
        }

        private void OnPromptChanged(string prompt)
        {
            interactButton.SetActive(!string.IsNullOrEmpty(prompt));
        }
    }
}
