using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.OnScreen;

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

        private OnScreenStick stick;

        private void Awake()
        {
            stick = joystickKnob.GetComponent<OnScreenStick>();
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

        private void Update()
        {
            // Khi chuột hoặc bút chen vào, EventSystem bỏ ngón tay đang giữ mà không gửi sự kiện nhấc tay,
            // joystick sẽ kẹt ở hướng cũ. Không còn gì chạm màn hình thì phải thả joystick.
            if (joystickKnob.anchoredPosition != Vector2.zero && !IsAnythingPressed())
            {
                stick.OnPointerUp(new PointerEventData(EventSystem.current));
            }
        }

        private static bool IsAnythingPressed()
        {
            if (Mouse.current != null && Mouse.current.leftButton.isPressed || Pen.current != null && Pen.current.tip.isPressed)
            {
                return true;
            }

            if (Touchscreen.current != null)
            {
                foreach (TouchControl touch in Touchscreen.current.touches)
                {
                    if (touch.press.isPressed)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void OnPromptChanged(string prompt)
        {
            interactButton.SetActive(!string.IsNullOrEmpty(prompt));
        }
    }
}
