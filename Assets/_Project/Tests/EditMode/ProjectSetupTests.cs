using System.Linq;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Managers;
using DungeonAdventure.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace DungeonAdventure.Tests
{
    public sealed class ProjectSetupTests
    {
        private const string ActionsPath = "Assets/_Project/Settings/DungeonInputActions.inputactions";

        [TestCase("Gameplay/Move")]
        [TestCase("Gameplay/Attack")]
        [TestCase("Gameplay/Skill")]
        [TestCase("Gameplay/UseHealthPotion")]
        [TestCase("Gameplay/UseManaPotion")]
        [TestCase("Gameplay/Interact")]
        [TestCase("Gameplay/SelectMelee")]
        [TestCase("Gameplay/SelectBow")]
        [TestCase("System/Inventory")]
        [TestCase("System/Pause")]
        public void InputAction_HasKeyboardAndGamepadBinding(string actionPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            Assert.IsNotNull(asset, "Không tìm thấy file Input Actions.");

            InputAction action = asset.FindAction(actionPath);
            Assert.IsNotNull(action, $"Thiếu hành động {actionPath}.");
            Assert.IsTrue(action.bindings.Any(b => b.effectivePath.StartsWith("<Keyboard>")), "Thiếu phím.");
            // Nút cảm ứng trên Android giả lập gamepad, nên thiếu gamepad nghĩa là Android không bấm được.
            Assert.IsTrue(action.bindings.Any(b => b.effectivePath.StartsWith("<Gamepad>")), "Thiếu gamepad.");
        }

        [TestCase("Gameplay/SelectMelee", "<Keyboard>/1")]
        [TestCase("Gameplay/SelectBow", "<Keyboard>/2")]
        [TestCase("Gameplay/UseHealthPotion", "<Keyboard>/k")]
        [TestCase("Gameplay/UseManaPotion", "<Keyboard>/l")]
        public void KeyboardLayout_MatchesDesign(string actionPath, string key)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            string[] keys = asset.FindAction(actionPath, true).bindings.Select(b => b.effectivePath)
                .Where(path => path.StartsWith("<Keyboard>")).ToArray();
            CollectionAssert.AreEqual(new[] { key }, keys);
        }

        [Test]
        public void KeyboardKeys_AreNotShared_AndSkillUsesQ()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            string[] keys = asset.SelectMany(action => action.bindings)
                .Select(binding => binding.effectivePath)
                .Where(path => path != null && path.StartsWith("<Keyboard>")).ToArray();

            CollectionAssert.AllItemsAreUnique(keys);
            Assert.IsTrue(asset.FindAction("Gameplay/Skill").bindings.Any(binding => binding.effectivePath == "<Keyboard>/q"));
        }

        [TestCase(SceneNames.Dungeon01)]
        [TestCase(SceneNames.Dungeon02)]
        [TestCase(SceneNames.DungeonBoss)]
        public void DungeonWalls_HaveColliderOnEveryTile(string sceneName)
        {
            Scene scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{sceneName}.unity", OpenSceneMode.Additive);
            try
            {
                Tilemap[] maps = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Tilemap>()).ToArray();
                Tilemap walls = maps.Single(map => map.name == "Walls");
                Tilemap floor = maps.Single(map => map.name == "Floor");
                var collider = walls.GetComponent<CompositeCollider2D>();

                Assert.Greater(collider.pathCount, 0, "Tường không có vùng va chạm, nhân vật sẽ đi xuyên qua.");
                foreach (Vector3Int cell in walls.cellBounds.allPositionsWithin)
                {
                    Vector3 center = walls.GetCellCenterWorld(cell);

                    // Tâm ô có thể nằm đúng đường nối hai mảnh lồi của Composite, nên đo thêm một điểm lệch.
                    bool solid = collider.OverlapPoint(center) || collider.OverlapPoint(center + new Vector3(0.13f, 0.07f));
                    Assert.AreEqual(walls.HasTile(cell), solid, $"Sai va chạm ở ô {cell}.");
                    Assert.IsFalse(walls.HasTile(cell) && floor.HasTile(cell), $"Ô {cell} vừa là tường vừa là sàn.");
                }
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void BuildScenes_StartWithBootstrap_AndContainAllContentScenes()
        {
            string[] names = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => System.IO.Path.GetFileNameWithoutExtension(scene.path))
                .ToArray();

            Assert.AreEqual(SceneNames.Bootstrap, names.FirstOrDefault());
            CollectionAssert.IsSubsetOf(SceneNames.ContentScenes, names);
        }

        [Test]
        public void PlayerArrow_HitsEnemiesAndWalls_NotPlayer()
        {
            var arrow = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Projectiles/PlayerArrow.prefab");
            Assert.IsNotNull(arrow, "Thiếu prefab mũi tên của người chơi.");
            int enemy = LayerMask.NameToLayer("Enemy");
            Assert.AreEqual(LayerMask.NameToLayer("PlayerProjectile"), arrow.layer);
            Assert.IsFalse(Physics2D.GetIgnoreLayerCollision(arrow.layer, enemy));
            Assert.IsFalse(Physics2D.GetIgnoreLayerCollision(arrow.layer, LayerMask.NameToLayer("Obstacle")));
            Assert.IsTrue(Physics2D.GetIgnoreLayerCollision(arrow.layer, LayerMask.NameToLayer("Player")));
            var projectile = new SerializedObject(arrow.GetComponent<Projectile>());
            Assert.AreEqual(1 << enemy, projectile.FindProperty("targetLayers").intValue);
        }

        /// <summary>Dựng lại prefab mà không dựng lại scene thì liên kết trong scene phải còn nguyên.</summary>
        [TestCase(SceneNames.Dungeon01)]
        [TestCase(SceneNames.Dungeon02)]
        [TestCase(SceneNames.DungeonBoss)]
        public void DungeonScenes_StillLinkToPlayerPrefab(string sceneName)
        {
            Scene scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{sceneName}.unity", OpenSceneMode.Additive);
            try
            {
                LevelController level = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<LevelController>()).Single();
                Assert.IsNotNull(new SerializedObject(level).FindProperty("playerPrefab").objectReferenceValue);
                Assert.IsTrue(scene.GetRootGameObjects().Any(root => root.GetComponent<UIManager>() != null));
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
