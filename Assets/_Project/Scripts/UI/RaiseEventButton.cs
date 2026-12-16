using DungeonAdventure.Core;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Gắn vào một Button để phát một kênh sự kiện khi bấm, không cần viết thêm code.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class RaiseEventButton : MonoBehaviour
    {
        [SerializeField] private GameEventChannel channel;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            if (channel == null)
            {
                Debug.LogError($"Nút '{name}' chưa được gắn kênh sự kiện.", this);
                return;
            }

            button.onClick.AddListener(channel.Raise);
        }

        private void OnDisable()
        {
            if (channel != null)
            {
                button.onClick.RemoveListener(channel.Raise);
            }
        }
    }
}
