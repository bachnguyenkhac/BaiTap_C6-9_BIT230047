using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>Ẩn phần giao diện chỉ có nghĩa với bàn phím (gợi ý phím tắt) khi chạy trên điện thoại.</summary>
    public sealed class DesktopOnly : MonoBehaviour
    {
        private void Awake()
        {
            if (Application.isMobilePlatform)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
