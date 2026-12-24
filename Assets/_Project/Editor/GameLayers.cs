using UnityEditor;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Các lớp vật lý của game và quy tắc va chạm giữa chúng.</summary>
    internal static class GameLayers
    {
        public const int Player = 6;
        public const int Enemy = 7;
        public const int Obstacle = 8;
        public const int Interactable = 9;
        public const int Pickup = 10;
        public const int Projectile = 11;
        public const int PlayerProjectile = 12;

        public static LayerMask Mask(int layer) => 1 << layer;

        public static void Configure()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            string[] names = { "Player", "Enemy", "Obstacle", "Interactable", "Pickup", "Projectile", "PlayerProjectile" };
            for (int i = 0; i < names.Length; i++)
            {
                layers.GetArrayElementAtIndex(Player + i).stringValue = names[i];
            }

            tagManager.ApplyModifiedPropertiesWithoutUndo();

            // Nhân vật và quái không đẩy nhau, tránh bị quái vây kẹt cứng.
            Physics2D.SetLayerCollisionMask(Player, 1 << Obstacle | 1 << Pickup | 1 << Projectile);
            Physics2D.SetLayerCollisionMask(Enemy, 1 << Obstacle | 1 << Enemy | 1 << PlayerProjectile);
            Physics2D.SetLayerCollisionMask(Obstacle, 1 << Player | 1 << Enemy | 1 << Projectile | 1 << PlayerProjectile);
            Physics2D.SetLayerCollisionMask(Interactable, 0);
            Physics2D.SetLayerCollisionMask(Pickup, 1 << Player);
            Physics2D.SetLayerCollisionMask(Projectile, 1 << Player | 1 << Obstacle);
            Physics2D.SetLayerCollisionMask(PlayerProjectile, 1 << Enemy | 1 << Obstacle);
            Physics2D.gravity = Vector2.zero;
            EditorUtility.SetDirty(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);

            // Vật ở thấp hơn trên màn hình được vẽ đè lên vật ở cao hơn.
            var renderer = new SerializedObject(AssetDatabase.LoadMainAssetAtPath("Assets/Settings/Renderer2D.asset"));
            renderer.FindProperty("m_TransparencySortMode").intValue = (int)TransparencySortMode.CustomAxis;
            renderer.FindProperty("m_TransparencySortAxis").vector3Value = Vector3.up;
            renderer.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
