using DungeonAdventure.Core;
using DungeonAdventure.Scoring;
using DungeonAdventure.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Tạo các phần tử UI cùng một phong cách.</summary>
    internal static class UiFactory
    {
        public static readonly Color Background = new Color32(0x10, 0x0C, 0x17, 0xFF);
        public static readonly Color Gold = new Color32(0xE8, 0xB9, 0x4A, 0xFF);
        public static readonly Color Parchment = new Color32(0xEF, 0xE6, 0xD2, 0xFF);
        private static readonly Color Stone = new Color32(0x54, 0x48, 0x6B, 0xFF);

        public static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        public static Canvas CreateCanvas(string name, int order)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)) { layer = 5 };
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        /// <param name="anchor">Góc neo, cũng là tâm của phần tử.</param>
        public static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)) { layer = 5 }.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static RectTransform Stretch(string name, Transform parent, float margin = 0f)
        {
            RectTransform rect = Rect(name, parent, Center, Vector2.zero, Vector2.zero);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * margin;
            rect.offsetMax = Vector2.one * -margin;
            return rect;
        }

        public static Image Image(RectTransform rect, string sprite, Color color, bool raycast = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = ProjectAssets.Sprite("UI/" + sprite);
            image.color = color;
            image.raycastTarget = raycast;
            if (image.sprite.border != Vector4.zero)
            {
                image.type = UnityEngine.UI.Image.Type.Sliced;
                image.pixelsPerUnitMultiplier = 1.3f;
            }

            return image;
        }

        public static TextMeshProUGUI Text(RectTransform rect, string text, float size, Color color,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center, bool bold = false)
        {
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = FontBuilder.GameFont;
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            label.raycastTarget = false;
            return label;
        }

        public static Button Button(string name, Transform parent, Vector2 anchor, string text, Vector2 position, Vector2 size)
        {
            RectTransform rect = Rect(name, parent, anchor, position, size);
            Button button = MakeButton(rect, "Button", Stone);
            Text(Stretch("Label", rect), text, Mathf.Min(40f, size.y * 0.44f), Parchment);
            return button;
        }

        public static Button IconButton(string name, Transform parent, Vector2 anchor, string icon, Vector2 position, float size)
        {
            RectTransform rect = Rect(name, parent, anchor, position, Vector2.one * size);
            Button button = MakeButton(rect, "Button", Stone);
            Image(Stretch("Icon", rect, size * 0.2f), icon, Color.white).preserveAspect = true;
            return button;
        }

        public static Button MakeButton(RectTransform rect, string sprite, Color normal)
        {
            Image image = Image(rect, sprite, Color.white, true);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = Color.Lerp(normal, Color.white, 0.25f);
            colors.selectedColor = normal;
            colors.pressedColor = Color.Lerp(normal, Color.black, 0.35f);
            colors.disabledColor = new Color(normal.r * 0.5f, normal.g * 0.5f, normal.b * 0.5f, 0.6f);
            button.colors = colors;
            Inspector.Set(rect.gameObject.AddComponent<ButtonSound>(),
                "sfxRequested", ProjectAssets.Event<AudioClipEventChannel>("SfxRequested"), "clickClip", ProjectAssets.Sfx("Click"));
            return button;
        }

        public static Button Raises(this Button button, string channel)
        {
            Inspector.Set(button.gameObject.AddComponent<RaiseEventButton>(), "channel", ProjectAssets.Event<GameEventChannel>(channel));
            return button;
        }

        /// <summary>Thanh có nền tối và phần tô co giãn theo fillAmount.</summary>
        public static Image Bar(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            RectTransform back = Rect(name, parent, anchor, position, size);
            Image(back, "White", new Color32(0x17, 0x11, 0x1F, 0xE6));
            Image fill = Image(Stretch("Fill", back, 4f), "White", color);
            fill.type = UnityEngine.UI.Image.Type.Filled;
            fill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)UnityEngine.UI.Image.OriginHorizontal.Left;
            return fill;
        }

        /// <summary>Lớp phủ tối toàn màn hình kèm khung ở giữa. Trả về khung.</summary>
        public static RectTransform Window(string name, Transform parent, Vector2 size, string title, out GameObject root)
        {
            RectTransform overlay = Stretch(name, parent);
            Image(overlay, "White", new Color(0.03f, 0.02f, 0.05f, 0.78f), true);
            root = overlay.gameObject;
            RectTransform window = Rect("Window", overlay, Center, Vector2.zero, size);
            Image(window, "Panel", Color.white, true);
            Text(Rect("Title", window, new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(size.x - 80f, 80f)),
                title, 56f, Gold, TextAlignmentOptions.Center, true);
            return window;
        }

        public static Slider Slider(string name, Transform parent, Vector2 position, string caption)
        {
            Text(Rect(name + "Label", parent, Center, position + new Vector2(-230f, 0f), new Vector2(220f, 50f)),
                caption, 34f, Parchment, TextAlignmentOptions.MidlineLeft);
            RectTransform rect = Rect(name, parent, Center, position + new Vector2(110f, 0f), new Vector2(400f, 40f));
            Image(Stretch("Background", rect, 10f), "White", new Color32(0x17, 0x11, 0x1F, 0xFF), true);
            RectTransform fillArea = Stretch("FillArea", rect, 10f);
            RectTransform fill = Stretch("Fill", fillArea);
            Image(fill, "White", Gold);
            RectTransform handleArea = Stretch("HandleArea", rect);
            RectTransform handle = Rect("Handle", handleArea, Center, Vector2.zero, new Vector2(32f, 12f));
            Image handleImage = Image(handle, "Button", Parchment, true);

            var slider = rect.gameObject.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handleImage;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            return slider;
        }

        public static Toggle Toggle(string name, Transform parent, Vector2 position, string caption)
        {
            RectTransform rect = Rect(name, parent, Center, position, new Vector2(680f, 60f));
            Text(Rect("Caption", rect, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(400f, 60f)), caption, 34f, Parchment, TextAlignmentOptions.MidlineLeft);
            RectTransform box = Rect("Box", rect, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(56f, 56f));
            Image boxImage = Image(box, "Slot", Color.white, true);
            Image check = Image(Stretch("Check", box, 13f), "White", Gold);
            var toggle = rect.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = boxImage;
            toggle.graphic = check;
            return toggle;
        }

        /// <summary>Ô nhập chữ một dòng theo phong cách chung, dùng cho tên trên bảng xếp hạng.</summary>
        public static TMP_InputField InputField(string name, Transform parent, Vector2 position, Vector2 size, string placeholderText,
            int characterLimit = LeaderboardService.MaxNameLength)
        {
            RectTransform rect = Rect(name, parent, new Vector2(0f, 1f), position, size);
            Image(rect, "Slot", Color.white, true);
            RectTransform viewport = Stretch("Text Area", rect, 12f);
            viewport.gameObject.AddComponent<RectMask2D>();
            float fontSize = Mathf.Min(34f, size.y * 0.5f);
            TextMeshProUGUI text = Text(Stretch("Text", viewport), string.Empty, fontSize, Parchment, TextAlignmentOptions.MidlineLeft);
            TextMeshProUGUI placeholder = Text(Stretch("Placeholder", viewport), placeholderText, fontSize,
                new Color(0.94f, 0.9f, 0.82f, 0.4f), TextAlignmentOptions.MidlineLeft);

            var input = rect.gameObject.AddComponent<TMP_InputField>();
            input.textViewport = viewport;
            input.textComponent = text;
            input.placeholder = placeholder;
            input.characterLimit = characterLimit;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.contentType = TMP_InputField.ContentType.Standard;
            input.richText = false;
            input.customCaretColor = true;
            input.caretColor = Gold;
            input.selectionColor = new Color(0.91f, 0.73f, 0.29f, 0.35f);
            return input;
        }

        public static GameObject TouchButton(string name, Transform parent, string icon, Vector2 position, float size, string control)
        {
            RectTransform rect = Rect(name, parent, new Vector2(1f, 0f), position, Vector2.one * size);
            Image(rect, "TouchButton", Color.white, true);
            Image(Stretch("Icon", rect, size * 0.24f), icon, Color.white).preserveAspect = true;
            rect.gameObject.AddComponent<OnScreenButton>().controlPath = control;
            return rect.gameObject;
        }
    }
}
