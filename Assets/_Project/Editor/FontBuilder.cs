using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Tạo font có sẵn toàn bộ chữ tiếng Việt, để bản build không phải sinh ký tự lúc chạy.</summary>
    internal static class FontBuilder
    {
        private const string FontPath = ProjectAssets.Root + "Art/UI/GameFont.asset";
        private const string SourcePath = "Assets/TextMesh Pro/Fonts/LiberationSans.ttf";
        private const string Vietnamese =
            "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúýĂăĐđĨĩŨũƠơƯư" +
            "ẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊịỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ" +
            "–—…·×•“”‘’";

        public static TMP_FontAsset GameFont => ProjectAssets.Load<TMP_FontAsset>(FontPath);

        public static void Build()
        {
            if (File.Exists(FontPath))
            {
                return;
            }

            var characters = new StringBuilder(Vietnamese);
            for (char c = ' '; c <= '~'; c++)
            {
                characters.Append(c);
            }

            var source = ProjectAssets.Load<Font>(SourcePath);
            TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source, 72, 7, GlyphRenderMode.SDFAA, 2048, 2048,
                AtlasPopulationMode.Dynamic, false);
            if (!font.TryAddCharacters(characters.ToString(), out string missing))
            {
                throw new InvalidDataException("Font thiếu ký tự: " + missing);
            }

            font.name = "GameFont";
            AssetDatabase.CreateAsset(font, FontPath);
            font.atlasTexture.name = "GameFont Atlas";
            font.material.name = "GameFont Material";
            AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
            AssetDatabase.AddObjectToAsset(font.material, font);
            font.atlasPopulationMode = AtlasPopulationMode.Static;
            EditorUtility.SetDirty(font);

            var settings = new SerializedObject(TMP_Settings.instance);
            settings.FindProperty("m_defaultFontAsset").objectReferenceValue = font;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
