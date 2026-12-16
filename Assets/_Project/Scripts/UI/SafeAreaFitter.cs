using UnityEngine;

namespace DungeonAdventure.UI
{
    /// <summary>Co khung giao diện vào vùng an toàn để tránh tai thỏ và góc bo của điện thoại.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect applied;

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
            Apply();
        }

        private void Update()
        {
            if (Screen.safeArea != applied)
            {
                Apply();
            }
        }

        private void Apply()
        {
            applied = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            var screen = new Vector2(Screen.width, Screen.height);
            rectTransform.anchorMin = applied.min / screen;
            rectTransform.anchorMax = applied.max / screen;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}
