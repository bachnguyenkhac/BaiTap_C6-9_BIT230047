using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>
    /// Cụm nút cảm ứng. Joystick và nút bấm là On-Screen Control của Input System (giả lập gamepad),
    /// lớp này ẩn hiện nút tương tác khi có vật thể ở gần và đưa núm joystick về giữa.
    /// </summary>
    public sealed class TouchControls : MonoBehaviour
    {
        [SerializeField] private StringEventChannel promptChanged;
        [SerializeField] private GameObject interactButton;
        [SerializeField] private RectTransform joystickKnob;

        private void Awake()
        {
            interactButton.SetActive(false);
        }

        private void OnEnable()
        {
            promptChanged.Raised += OnPromptChanged;

            // Mở túi đồ khi ngón tay còn giữ joystick thì núm không nhận được sự kiện nhấc tay.
            joystickKnob.anchoredPosition = Vector2.zero;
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
