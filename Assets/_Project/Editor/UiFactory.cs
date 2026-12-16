using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Tạo nhanh các phần tử UI cùng một phong cách khi dựng Scene bằng công cụ.</summary>
    internal static class UiFactory
    {
        public static readonly Color Background = new Color32(0x14, 0x10, 0x1C, 0xFF);
        private static readonly Color Gold = new Color32(0xE8, 0xB9, 0x4A, 0xFF);
        private static readonly Color Parchment = new Color32(0xEF, 0xE6, 0xD2, 0xFF);
        private static readonly Color Stone = new Color32(0x3B, 0x33, 0x4A, 0xFF);

        public static Canvas CreateCanvas(string name)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.layer = LayerMask.NameToLayer("UI");

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static void CreateBackground(Transform parent)
        {
            RectTransform rect = CreateRect("Background", parent);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = rect.gameObject.AddComponent<Image>();
            image.color = Background;
            image.raycastTarget = false;
        }

        public static void CreateLabel(Transform parent, string name, string text, float size, bool isTitle, Vector2 position)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.sizeDelta = new Vector2(1600f, size * 1.6f);
            rect.anchoredPosition = position;
            AddText(rect, text, size, isTitle ? Gold : Parchment, isTitle);
        }

        public static Button CreateButton(Transform parent, string name, string text, Vector2 position)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.sizeDelta = new Vector2(460f, 100f);
            rect.anchoredPosition = position;

            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.color = Color.white;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = Stone;
            colors.highlightedColor = new Color32(0x57, 0x4B, 0x6E, 0xFF);
            colors.selectedColor = new Color32(0x57, 0x4B, 0x6E, 0xFF);
            colors.pressedColor = new Color32(0x2A, 0x24, 0x36, 0xFF);
            colors.disabledColor = new Color32(0x25, 0x20, 0x2E, 0xFF);
            button.colors = colors;

            RectTransform label = CreateRect("Label", rect);
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = Vector2.zero;
            label.offsetMax = Vector2.zero;
            AddText(label, text, 42f, Parchment, false);
            return button;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void AddText(RectTransform rect, string text, float size, Color color, bool bold)
        {
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            label.raycastTarget = false;
        }
    }
}
