using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Tạo Animation Clip và Animator Controller từ các khung hình trong Art.</summary>
    internal static class AnimationBuilder
    {
        public static void BuildAll()
        {
            Build("Player", "Characters/Player/Player",
                ("IdleDown", 3f, true), ("IdleUp", 3f, true), ("IdleSide", 3f, true),
                ("WalkDown", 9f, true), ("WalkUp", 9f, true), ("WalkSide", 9f, true),
                ("AttackDown", 11f, false), ("AttackUp", 11f, false), ("AttackSide", 11f, false),
                ("HurtDown", 9f, false), ("HurtUp", 9f, false), ("HurtSide", 9f, false),
                ("DeathDown", 6f, false), ("DeathUp", 6f, false), ("DeathSide", 6f, false));

            foreach (string enemy in new[] { "Slime", "Skeleton", "Goblin", "Mage" })
            {
                Build(enemy, $"Enemies/{enemy}/{enemy}",
                    ("Idle", 3f, true), ("Walk", 8f, true), ("Attack", 6f, false), ("Hurt", 9f, false), ("Death", 6f, false));
            }

            Build("Boss", "Enemies/Boss/Boss",
                ("Idle", 3f, true), ("Walk", 6f, true), ("Attack", 3.2f, false), ("Cast", 6f, true), ("Hurt", 9f, false), ("Death", 5f, false));
        }

        public static RuntimeAnimatorController Controller(string name)
        {
            return ProjectAssets.Load<RuntimeAnimatorController>($"{ProjectAssets.Root}Animations/{name}/{name}.controller");
        }

        private static void Build(string name, string artPrefix, params (string state, float fps, bool loop)[] states)
        {
            string folder = $"{ProjectAssets.Root}Animations/{name}";
            Directory.CreateDirectory(folder);
            string controllerPath = $"{folder}/{name}.controller";
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
            bool isNew = controller == null;
            if (isNew)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            }

            foreach ((string state, float fps, bool loop) in states)
            {
                string clipPath = $"{folder}/{name}_{state}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                if (clip == null)
                {
                    clip = new AnimationClip();
                    AssetDatabase.CreateAsset(clip, clipPath);
                }

                FillClip(clip, ProjectAssets.Sprites($"{artPrefix}_{state}"), fps, loop);
                if (isNew)
                {
                    controller.layers[0].stateMachine.AddState(state).motion = clip;
                }
            }

            EditorUtility.SetDirty(controller);
        }

        private static void FillClip(AnimationClip clip, Sprite[] frames, float fps, bool loop)
        {
            if (frames.Length == 0)
            {
                throw new FileNotFoundException($"Không có khung hình cho {clip.name}");
            }

            clip.frameRate = fps;
            var keys = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            }

            EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
        }
    }
}
