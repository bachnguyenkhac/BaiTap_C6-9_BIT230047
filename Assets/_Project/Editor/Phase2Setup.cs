using System;
using System.IO;
using DungeonAdventure.Core;
using DungeonAdventure.Managers;
using DungeonAdventure.Player;
using DungeonAdventure.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Giai đoạn 2: tạo thư mục, dữ liệu, Scene và cấu hình build.
    /// Chạy lại nhiều lần vẫn an toàn vì không ghi đè asset hoặc Scene đã có.
    /// </summary>
    internal static class Phase2Setup
    {
        private const string Report = "phase2-setup";
        private const string Root = "Assets/_Project";
        private const string EventsFolder = Root + "/ScriptableObjects/Events";
        private const string ScenesFolder = Root + "/Scenes";
        private const string InputReaderPath = Root + "/ScriptableObjects/Player/InputReader.asset";
        private const string NewGamePath = EventsFolder + "/NewGameRequested.asset";
        private const string MainMenuPath = EventsFolder + "/MainMenuRequested.asset";
        private const string QuitPath = EventsFolder + "/QuitRequested.asset";
        private const string StateChangedPath = EventsFolder + "/GameStateChanged.asset";
        private const string ActionsPath = Root + "/Settings/DungeonInputActions.inputactions";
        private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        private const string TmpPackagePath =
            "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage";

        private static readonly string[] Folders =
        {
            "Art/Characters", "Art/Enemies", "Art/Environment", "Art/UI", "Art/VFX",
            "Audio/Music", "Audio/SFX", "Animations",
            "Prefabs/Characters", "Prefabs/Enemies", "Prefabs/Items", "Prefabs/UI",
            "Scenes",
            "Scripts/Enemy", "Scripts/Combat", "Scripts/Inventory", "Scripts/Items", "Scripts/SaveSystem",
            "ScriptableObjects/Items", "ScriptableObjects/Enemies", "ScriptableObjects/Weapons",
            "ScriptableObjects/Events", "ScriptableObjects/Player",
            "Tilemaps", "Settings"
        };

        [MenuItem("Dungeon Adventure/Phase 2 - Setup project")]
        private static void Run()
        {
            EditorReport.Begin(Report);

            if (File.Exists(TmpSettingsPath))
            {
                BuildEverything();
                return;
            }

            // Font và shader của TextMeshPro phải có trước khi tạo chữ trong Scene.
            AssetDatabase.importPackageCompleted += OnTmpImported;
            AssetDatabase.importPackageFailed += OnTmpFailed;
            UnityEditor.AssetPackage.Package.Import(TmpPackagePath, false);
        }

        private static void OnTmpImported(string packageName)
        {
            UnsubscribeImport();
            EditorApplication.delayCall += BuildEverything;
        }

        private static void OnTmpFailed(string packageName, string error)
        {
            UnsubscribeImport();
            EditorReport.Line(Report, "FAILED: TMP import: " + error);
        }

        private static void UnsubscribeImport()
        {
            AssetDatabase.importPackageCompleted -= OnTmpImported;
            AssetDatabase.importPackageFailed -= OnTmpFailed;
        }

        private static void BuildEverything()
        {
            try
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorReport.Line(Report, "FAILED: người dùng hủy lưu Scene đang mở.");
                    return;
                }

                CreateFolders();

                var input = GetOrCreateAsset<InputReader>(InputReaderPath);
                SetReference(input, "actions", AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath));
                GetOrCreateAsset<GameEventChannel>(NewGamePath);
                GetOrCreateAsset<GameEventChannel>(MainMenuPath);
                GetOrCreateAsset<GameEventChannel>(QuitPath);
                GetOrCreateAsset<GameStateEventChannel>(StateChangedPath);
                AssetDatabase.SaveAssets();

                // Mở Scene mới sẽ giải phóng asset chưa được dùng, nên mỗi hàm Fill tự nạp lại asset nó cần.
                CreateScene(SceneNames.Bootstrap, FillBootstrap);
                CreateScene(SceneNames.MainMenu, FillMainMenu);
                CreateScene(SceneNames.Dungeon01, FillDungeonPlaceholder);

                ConfigureBuildScenes();
                ConfigurePlayer();

                EditorSceneManager.OpenScene(ScenePath(SceneNames.Bootstrap));
                AssetDatabase.SaveAssets();
                EditorReport.Line(Report, "OK");
                Debug.Log("Giai đoạn 2: đã dựng xong project.");
            }
            catch (Exception exception)
            {
                EditorReport.Line(Report, "FAILED: " + exception);
                Debug.LogException(exception);
            }
        }

        private static void CreateFolders()
        {
            foreach (string folder in Folders)
            {
                string path = Root + "/" + folder;
                Directory.CreateDirectory(path);

                // Git không lưu thư mục rỗng, nên giữ chỗ bằng .gitkeep (Unity bỏ qua file bắt đầu bằng dấu chấm).
                if (Directory.GetFileSystemEntries(path).Length == 0)
                {
                    File.WriteAllText(path + "/.gitkeep", string.Empty);
                }
            }

            AssetDatabase.Refresh();
        }

        private static void CreateScene(string sceneName, Action fill)
        {
            string path = ScenePath(sceneName);
            if (File.Exists(path))
            {
                EditorReport.Line(Report, $"Giữ nguyên Scene đã có: {sceneName}");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            fill();
            EditorSceneManager.SaveScene(scene, path);
            EditorReport.Line(Report, $"Đã tạo Scene: {sceneName}");
        }

        private static void FillBootstrap()
        {
            var managers = new GameObject("GameManager");
            var loader = managers.AddComponent<SceneLoader>();
            var manager = managers.AddComponent<GameManager>();
            SetReference(manager, "sceneLoader", loader);
            SetReference(manager, "inputReader", Load<InputReader>(InputReaderPath));
            SetReference(manager, "newGameRequested", Load<GameEventChannel>(NewGamePath));
            SetReference(manager, "mainMenuRequested", Load<GameEventChannel>(MainMenuPath));
            SetReference(manager, "quitRequested", Load<GameEventChannel>(QuitPath));
            SetReference(manager, "stateChanged", Load<GameStateEventChannel>(StateChangedPath));

            // AudioListener và EventSystem nằm ở đây để luôn chỉ có một cái, dù đổi Scene.
            var audio = new GameObject("AudioManager", typeof(AudioListener));
            var music = audio.AddComponent<AudioSource>();
            var sfx = audio.AddComponent<AudioSource>();
            music.playOnAwake = false;
            sfx.playOnAwake = false;
            var audioManager = audio.AddComponent<AudioManager>();
            SetReference(audioManager, "musicSource", music);
            SetReference(audioManager, "sfxSource", sfx);

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private static void FillMainMenu()
        {
            CreateCamera();
            Canvas canvas = UiFactory.CreateCanvas("MainMenuCanvas");
            Transform root = canvas.transform;

            UiFactory.CreateBackground(root);
            UiFactory.CreateLabel(root, "Title", "DUNGEON ADVENTURE", 120f, true, new Vector2(0f, 310f));
            Button newGameButton = UiFactory.CreateButton(root, "NewGameButton", "Chơi mới", new Vector2(0f, 90f));
            Button continueButton = UiFactory.CreateButton(root, "ContinueButton", "Tiếp tục", new Vector2(0f, -35f));
            Button settingsButton = UiFactory.CreateButton(root, "SettingsButton", "Cài đặt", new Vector2(0f, -160f));
            Button quitButton = UiFactory.CreateButton(root, "QuitButton", "Thoát", new Vector2(0f, -285f));

            var view = canvas.gameObject.AddComponent<MainMenuView>();
            SetReference(view, "newGameButton", newGameButton);
            SetReference(view, "continueButton", continueButton);
            SetReference(view, "settingsButton", settingsButton);
            SetReference(view, "quitButton", quitButton);
            SetReference(view, "newGameRequested", Load<GameEventChannel>(NewGamePath));
            SetReference(view, "quitRequested", Load<GameEventChannel>(QuitPath));
        }

        private static void FillDungeonPlaceholder()
        {
            CreateCamera();
            Canvas canvas = UiFactory.CreateCanvas("PlaceholderCanvas");
            UiFactory.CreateLabel(canvas.transform, "Title", "Dungeon_01", 80f, true, new Vector2(0f, 160f));
            UiFactory.CreateLabel(canvas.transform, "Note", "Nhân vật sẽ xuất hiện ở Giai đoạn 3", 40f, false, new Vector2(0f, 50f));
            Button back = UiFactory.CreateButton(canvas.transform, "BackButton", "Về menu", new Vector2(0f, -110f));
            SetReference(back.gameObject.AddComponent<RaiseEventButton>(), "channel", Load<GameEventChannel>(MainMenuPath));
        }

        private static void CreateCamera()
        {
            var go = new GameObject("Main Camera", typeof(Camera)) { tag = "MainCamera" };
            go.transform.position = new Vector3(0f, 0f, -10f);

            var camera = go.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = UiFactory.Background;
        }

        private static void ConfigureBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath(SceneNames.Bootstrap), true),
                new EditorBuildSettingsScene(ScenePath(SceneNames.MainMenu), true),
                new EditorBuildSettingsScene(ScenePath(SceneNames.Dungeon01), true)
            };
        }

        private static void ConfigurePlayer()
        {
            const string applicationId = "com.bachnguyenkhac.dungeonadventure";

            PlayerSettings.companyName = "bachnguyenkhac";
            PlayerSettings.productName = "Dungeon Adventure";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, applicationId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, applicationId);

            // Game chỉ chơi màn hình ngang, cho phép xoay ngược 180 độ.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
        }

        private static T Load<T>(string path) where T : UnityEngine.Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(path);
        }

        private static T GetOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void SetReference(UnityEngine.Object target, string fieldName, UnityEngine.Object value)
        {
            if (value == null)
            {
                throw new InvalidOperationException($"Giá trị cho {target.GetType().Name}.{fieldName} đang rỗng.");
            }

            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(fieldName);
            if (property == null)
            {
                throw new InvalidOperationException($"Không có trường {target.GetType().Name}.{fieldName}.");
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static string ScenePath(string sceneName) => $"{ScenesFolder}/{sceneName}.unity";
    }
}
