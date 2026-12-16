using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Đường dẫn và cách nạp asset của dự án.</summary>
    internal static class ProjectAssets
    {
        public const string Root = "Assets/_Project/";
        public const string Data = Root + "ScriptableObjects/";
        public const string Prefabs = Root + "Prefabs/";

        /// <summary>Vật liệu Sprite nhận ánh sáng 2D của URP.</summary>
        public static Material LitSpriteMaterial =>
            Load<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");

        public static Sprite Sprite(string name) => Load<Sprite>($"{Root}Art/{name}.png");

        public static Sprite[] Sprites(string prefix)
        {
            string folder = Path.GetDirectoryName($"{Root}Art/{prefix}");
            string file = Path.GetFileName(prefix);
            return Directory.GetFiles(folder, file + "_*.png")
                .Where(path => int.TryParse(Path.GetFileNameWithoutExtension(path).Substring(file.Length + 1), out _))
                .OrderBy(path => path)
                .Select(path => Load<Sprite>(path.Replace('\\', '/')))
                .ToArray();
        }

        public static AudioClip Sfx(string name) => Load<AudioClip>($"{Root}Audio/SFX/{name}.wav");

        public static AudioClip Music(string name) => Load<AudioClip>($"{Root}Audio/Music/{name}.ogg");

        public static T Event<T>(string name) where T : ScriptableObject => Asset<T>($"{Data}Events/{name}.asset");

        public static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                throw new FileNotFoundException($"Thiếu asset {typeof(T).Name}: {path}");
            }

            return asset;
        }

        /// <summary>Lấy asset có sẵn hoặc tạo mới, nhờ vậy chạy lại công cụ không làm đứt tham chiếu.</summary>
        public static T Asset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        public static GameObject SavePrefab(GameObject instance, string relativePath)
        {
            string path = $"{Prefabs}{relativePath}.prefab";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        public static T Prefab<T>(string relativePath) where T : Component
        {
            return Load<GameObject>($"{Prefabs}{relativePath}.prefab").GetComponent<T>();
        }

        public static Dictionary<string, string> ReadMaps()
        {
            return Directory.GetFiles(Root + "Editor/Maps", "*.txt")
                .ToDictionary(Path.GetFileNameWithoutExtension, File.ReadAllText);
        }
    }
}
