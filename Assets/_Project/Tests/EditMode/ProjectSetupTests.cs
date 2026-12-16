using System.Linq;
using DungeonAdventure.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.InputSystem;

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
    }
}
