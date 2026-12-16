using System;
using System.IO;
using DungeonAdventure.Core;
using DungeonAdventure.Managers;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Tự kiểm tra Giai đoạn 2: chạy test, sau đó chơi thử luồng
    /// Bootstrap → MainMenu → Dungeon_01 → MainMenu và lần nữa khi Play thẳng từ Dungeon_01.
    /// </summary>
    internal static class Phase2Verifier
    {
        private const string Report = "phase2-verify";
        private const string StepKey = "DungeonAdventure.Phase2.Step";
        private const double TimeoutSeconds = 60d;
        private const double TestCleanupSeconds = 5d;

        private enum Step
        {
            None,
            WaitTestCleanup,
            WaitMenu,
            WaitDungeon,
            WaitMenuAgain,
            StartDirectPlay,
            WaitDirectPlay
        }

        private static double stepStartedAt;

        private static Step Current
        {
            get => (Step)SessionState.GetInt(StepKey, 0);
            set
            {
                SessionState.SetInt(StepKey, (int)value);
                stepStartedAt = EditorApplication.timeSinceStartup;
            }
        }

        [InitializeOnLoadMethod]
        private static void Hook()
        {
            stepStartedAt = EditorApplication.timeSinceStartup;
            EditorApplication.update += Tick;
            Application.logMessageReceived += OnLog;
        }

        [MenuItem("Dungeon Adventure/Phase 2 - Verify")]
        private static void Run()
        {
            EditorReport.Begin(Report);
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new TestCallbacks());
            api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode }));
        }

        private static void StartPlayThrough()
        {
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{SceneNames.Bootstrap}.unity");
            Current = Step.WaitMenu;
            EditorApplication.EnterPlaymode();
        }

        private static void OnLog(string message, string stackTrace, LogType type)
        {
            if (Current != Step.None && type != LogType.Log)
            {
                EditorReport.Line(Report, $"CONSOLE {type}: {message}");
            }
        }

        private static void Tick()
        {
            if (Current == Step.None)
            {
                return;
            }

            if (EditorApplication.timeSinceStartup - stepStartedAt > TimeoutSeconds)
            {
                Finish($"FAILED: hết thời gian ở bước {Current}");
                return;
            }

            if (Current == Step.WaitTestCleanup)
            {
                // Test Framework còn dọn dẹp sau RunFinished; vào Play Mode ngay sẽ làm nó báo lỗi.
                if (EditorApplication.timeSinceStartup - stepStartedAt > TestCleanupSeconds)
                {
                    StartPlayThrough();
                }

                return;
            }

            if (Current == Step.StartDirectPlay)
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{SceneNames.Dungeon01}.unity");
                    Current = Step.WaitDirectPlay;
                    EditorApplication.EnterPlaymode();
                }

                return;
            }

            if (!EditorApplication.isPlaying)
            {
                return;
            }

            Application.runInBackground = true;
            TickPlaying();
        }

        private static void TickPlaying()
        {
            switch (Current)
            {
                case Step.WaitMenu when IsReady(SceneNames.MainMenu, GameState.MainMenu):
                    EditorReport.Line(Report, "PASS Bootstrap chuyển sang MainMenu");
                    CheckVietnameseGlyphs();
                    ScreenCapture.CaptureScreenshot(Path.Combine(EditorReport.FolderPath, "mainmenu.png"));
                    Current = Step.WaitDungeon;
                    EditorApplication.delayCall += () => Click("NewGameButton");
                    break;

                case Step.WaitDungeon when IsReady(SceneNames.Dungeon01, GameState.Playing):
                    bool menuGone = !SceneManager.GetSceneByName(SceneNames.MainMenu).isLoaded;
                    EditorReport.Line(Report, (menuGone ? "PASS" : "FAILED") + " Chơi mới mở Dungeon_01 và gỡ MainMenu");
                    Current = Step.WaitMenuAgain;
                    Click("BackButton");
                    break;

                case Step.WaitMenuAgain when IsReady(SceneNames.MainMenu, GameState.MainMenu):
                    EditorReport.Line(Report, "PASS Về menu từ Dungeon_01");
                    Current = Step.StartDirectPlay;
                    EditorApplication.ExitPlaymode();
                    break;

                case Step.WaitDirectPlay when IsReady(SceneNames.Dungeon01, GameState.Playing):
                    EditorReport.Line(Report, "PASS Play thẳng từ Dungeon_01 tự nạp Bootstrap");
                    Finish("DONE");
                    break;
            }
        }

        private static void Finish(string result)
        {
            EditorReport.Line(Report, result);
            Current = Step.None;
            if (EditorApplication.isPlaying)
            {
                EditorApplication.ExitPlaymode();
            }
        }

        private static bool IsReady(string sceneName, GameState state)
        {
            GameManager manager = FindInScenes<GameManager>(_ => true);
            return manager != null && manager.State == state && SceneManager.GetActiveScene().name == sceneName;
        }

        private static void Click(string buttonName)
        {
            Button button = FindInScenes<Button>(candidate => candidate.name == buttonName);
            if (button == null)
            {
                EditorReport.Line(Report, $"FAILED: không tìm thấy nút {buttonName}");
                return;
            }

            button.onClick.Invoke();
        }

        private static void CheckVietnameseGlyphs()
        {
            const string sample = "Chơi mới Tiếp tục Cài đặt Thoát Về menu ỲỹĐđƯơẶậỂệỘợỮự";
            bool ok = TMP_Settings.defaultFontAsset.HasCharacters(sample, out uint[] missing, true, true);
            EditorReport.Line(Report, ok ? "PASS Font hiển thị đủ dấu tiếng Việt" : $"FAILED Font thiếu {missing.Length} ký tự");
        }

        private static T FindInScenes<T>(Predicate<T> match) where T : Component
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded)
                {
                    continue;
                }

                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (T component in root.GetComponentsInChildren<T>(true))
                    {
                        if (match(component))
                        {
                            return component;
                        }
                    }
                }
            }

            return null;
        }

        private sealed class TestCallbacks : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun)
            {
            }

            public void RunFinished(ITestResultAdaptor result)
            {
                EditorReport.Line(Report, $"TESTS passed={result.PassCount} failed={result.FailCount} skipped={result.SkipCount}");
                Current = Step.WaitTestCleanup;
            }

            public void TestStarted(ITestAdaptor test)
            {
            }

            public void TestFinished(ITestResultAdaptor result)
            {
                if (!result.HasChildren && result.TestStatus == TestStatus.Failed)
                {
                    EditorReport.Line(Report, $"FAILED TEST {result.FullName}: {result.Message}");
                }
            }
        }
    }
}
