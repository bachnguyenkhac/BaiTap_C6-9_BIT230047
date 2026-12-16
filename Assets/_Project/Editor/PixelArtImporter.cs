using UnityEditor;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Tự áp thiết lập pixel art cho mọi ảnh trong Art, kể cả ảnh bạn thay vào sau này.</summary>
    internal sealed class PixelArtImporter : AssetPostprocessor
    {
        private const string ArtFolder = "Assets/_Project/Art/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtFolder))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            bool isSmooth = assetPath.Contains("/Touch") || assetPath.Contains("/WarnCircle");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = isSmooth ? FilterMode.Bilinear : FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = PivotFor(assetPath);
            importer.SetTextureSettings(settings);

            bool isFrame = assetPath.EndsWith("UI/Panel.png") || assetPath.EndsWith("UI/Button.png") || assetPath.EndsWith("UI/Slot.png");
            importer.spriteBorder = isFrame ? Vector4.one * 5f : Vector4.zero;
        }

        /// <summary>Nhân vật đặt tâm ở bàn chân để sắp thứ tự trước sau theo trục Y cho đúng.</summary>
        private static Vector2 PivotFor(string path)
        {
            if (path.Contains("/Enemies/Boss/"))
            {
                return new Vector2(0.5f, 5f / 48f);
            }

            if (path.Contains("/Characters/") || path.Contains("/Enemies/"))
            {
                return new Vector2(0.5f, 3f / 24f);
            }

            if (path.EndsWith("Pillar.png"))
            {
                return new Vector2(0.5f, 8f / 32f);
            }

            if (path.EndsWith("Altar.png") || path.Contains("SaveCrystal"))
            {
                return new Vector2(0.5f, 8f / 24f);
            }

            return new Vector2(0.5f, 0.5f);
        }
    }
}
