using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.InventorySystem;
using DungeonAdventure.Items;
using DungeonAdventure.Managers;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using DungeonAdventure.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Kiểm thử đầu cuối: chạy unit test rồi cho một bot dùng gamepad ảo chơi từ MainMenu tới Victory.
    /// Bot chỉ dùng đúng những nút mà người chơi có, không sửa máu hay dịch chuyển.
    /// </summary>
    internal static class PlaythroughBot
    {
        private const string Report = "playthrough";
        private const float SpeedUp = 2f;
        private const double SceneTimeout = 420d;
        private const int MaxDeaths = 8;

        private static bool running;
        private static double startPlayAt;
        private static double sceneStartedAt;
        private static double nextActionAt;
        private static double stuckSince;
        private static Gamepad pad;
        private static string sceneName;
        private static string savedState;
        private static int deaths;
        private static bool gameOverTested;
        private static bool reloadTested;
        private static bool waitingForReload;
        private static bool bossShotTaken;
        private static Vector2 lastPosition;
        private static Vector2 stick;
        private static Vector2 lastStick;
        private static GamepadButton? button;
        private static EnemyController fightTarget;
        private static ItemPickup pickupTarget;
        private static readonly HashSet<string> UsedSavePoints = new HashSet<string>();
        private static readonly HashSet<string> ShotsTaken = new HashSet<string>();
        private static readonly HashSet<string> Unreachable = new HashSet<string>();
        private static readonly List<Vector2Int> Path = new List<Vector2Int>();

        private static GameManager manager;
        private static GameSession session;

        [MenuItem("Dungeon Adventure/Test/Unit tests and full playthrough")]
        private static void Run()
        {
            EditorReport.Begin(Report);
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new TestCallbacks());
            api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode }));
        }

        [InitializeOnLoadMethod]
        private static void Hook()
        {
            EditorApplication.update += Tick;
            EditorApplication.focusChanged += focused =>
            {
                if (running)
                {
                    Log(focused ? "(Unity nhận tiêu điểm)" : "(Unity mất tiêu điểm)");
                }
            };
            Application.logMessageReceived += (message, _, type) =>
            {
                if (running && type != LogType.Log)
                {
                    Log($"CONSOLE {type}: {message}");
                }
            };
        }

        private static void Log(string message) => EditorReport.Line(Report, message);

        private static void Begin()
        {
            if (!SaveFileGuard.TryStash())
            {
                return;
            }

            EditorSceneManager.OpenScene(SceneBuilder.ScenePath(SceneNames.Bootstrap));
            running = true;
            manager = null;
            sceneName = null;
            savedState = null;
            deaths = 0;
            UsedSavePoints.Clear();
            ShotsTaken.Clear();
            gameOverTested = reloadTested = waitingForReload = bossShotTaken = false;
            sceneStartedAt = EditorApplication.timeSinceStartup;
            EditorApplication.EnterPlaymode();
        }

        private static void Finish(string result)
        {
            Log(result);
            running = false;
            if (pad != null)
            {
                InputSystem.RemoveDevice(pad);
                pad = null;
            }

            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
            EditorApplication.ExitPlaymode();
            SaveFileGuard.Restore();
        }

        [MenuItem("Dungeon Adventure/Test/Delete save file")]
        private static void DeleteSave()
        {
            SaveFileGuard.DeleteAll();
            Debug.Log("Đã xóa file lưu.");
        }

        private static void Tick()
        {
            if (startPlayAt > 0d && EditorApplication.timeSinceStartup > startPlayAt)
            {
                startPlayAt = 0d;
                Begin();
                return;
            }

            if (!running || !EditorApplication.isPlaying)
            {
                return;
            }

            try
            {
                TickPlaying();
            }
            catch (Exception exception)
            {
                Finish("FAILED: " + exception);
            }
        }

        private static void TickPlaying()
        {
            if (pad == null)
            {
                Application.runInBackground = true;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                pad = InputSystem.AddDevice<Gamepad>("BotGamepad");
            }

            if (EditorApplication.timeSinceStartup - sceneStartedAt > SceneTimeout)
            {
                Finish($"FAILED: quá thời gian ở {sceneName}, trạng thái {manager?.State}");
                return;
            }

            if (manager == null)
            {
                manager = All<GameManager>().FirstOrDefault();
                return;
            }

            stick = Vector2.zero;
            button = null;
            string active = SceneManager.GetActiveScene().name;
            if (active != sceneName)
            {
                EnterScene(active);
            }

            if (EditorApplication.timeSinceStartup >= nextActionAt)
            {
                Decide();
            }

            if (!running)
            {
                return;
            }

            if (EditorApplication.timeSinceStartup - stuckSince > 1.5d && EditorApplication.timeSinceStartup % 1d < 0.1d)
            {
                // Đổi cửa sổ làm Input System xóa trạng thái nút. Cần giữ nguyên giá trị thì không có gì để nhận lại,
                // nên nhả ra rồi đẩy lại như người chơi vẫn làm.
                stick = Vector2.zero;
            }

            lastStick = stick;
            var state = new GamepadState { leftStick = stick };
            InputSystem.QueueStateEvent(pad, button.HasValue ? state.WithButton(button.Value) : state);
        }

        private static void EnterScene(string active)
        {
            sceneName = active;
            sceneStartedAt = EditorApplication.timeSinceStartup;
            stuckSince = EditorApplication.timeSinceStartup;
            Unreachable.Clear();
            nextActionAt = EditorApplication.timeSinceStartup + 1d;
            LevelController level = All<LevelController>().FirstOrDefault();
            if (level != null)
            {
                session = DataBuilder.Session;
                Log($"ENTER {active} level={session.Profile.Level} hp={session.Profile.Health} gold={session.Profile.Wallet.Gold}");
            }
        }

        private static void Decide()
        {
            switch (manager.State)
            {
                case GameState.MainMenu:
                    if (waitingForReload)
                    {
                        Press("ContinueButton");
                    }
                    else if (gameOverTested)
                    {
                        bool canContinue = Find("ContinueButton").interactable;
                        Log(canContinue ? "FAILED: còn nút Tiếp tục sau khi thắng" : "PASS Victory xóa bản lưu, về menu");
                        if (!ShotsTaken.Contains("9-leaderboard"))
                        {
                            Press("LeaderboardButton");
                            ShotOnce("9-leaderboard");
                            return;
                        }

                        ScoreEntry best = DataBuilder.Leaderboard.BestEntry;
                        bool ok = best != null && best.victory && DataBuilder.Leaderboard.Count == 1 && DataBuilder.Leaderboard.LastPlacement.IsNewRecord;
                        Log(ok
                            ? $"PASS Bảng xếp hạng: hạng 1 {best.playerName} {best.FormattedScore} điểm, {best.FormattedTime}"
                            : $"FAILED: bảng xếp hạng sau khi thắng không đúng (count={DataBuilder.Leaderboard.Count})");
                        Finish("DONE deaths=" + deaths);
                        return;
                    }
                    else
                    {
                        if (ShotOnce("1-mainmenu"))
                        {
                            return;
                        }

                        if (!ShotsTaken.Contains("1b-settings"))
                        {
                            Press("SettingsButton");
                            ShotOnce("1b-settings");
                            return;
                        }

                        if (!ShotsTaken.Contains("1c-leaderboard"))
                        {
                            Press("CloseButton");
                            Press("LeaderboardButton");
                            ShotOnce("1c-leaderboard");
                            return;
                        }

                        Press("LeaderboardCloseButton");
                        Press("NewGameButton");
                    }

                    Wait(2d);
                    break;
                case GameState.Playing:
                    Time.timeScale = SpeedUp;
                    Play();
                    break;
                case GameState.Inventory:
                    EquipFromInventory();
                    break;
                case GameState.Upgrade:
                    if (ShotOnce("5-upgrade"))
                    {
                        return;
                    }

                    Button attack = Find("AttackButton");
                    Press(attack.interactable ? "AttackButton" : "CloseButton");
                    Wait(0.4d);
                    break;
                case GameState.Paused:
                    if (ShotOnce("6-pause"))
                    {
                        return;
                    }

                    Press("MenuButton");
                    Wait(2d);
                    break;
                case GameState.GameOver:
                    if (ShotOnce("3-gameover"))
                    {
                        return;
                    }

                    if (gameOverTested)
                    {
                        deaths++;
                        Log($"DIED in {sceneName} (lần {deaths})");
                    }
                    else
                    {
                        Log("PASS Game Over hiện khi hết máu");
                        gameOverTested = true;
                    }

                    if (deaths > MaxDeaths)
                    {
                        Finish("FAILED: bot chết quá nhiều");
                        return;
                    }

                    Press("RetryButton");
                    sceneName = null;
                    Wait(2d);
                    break;
                case GameState.Victory:
                    if (ShotOnce("8-victory"))
                    {
                        return;
                    }

                    Log($"PASS Victory level={session.Profile.Level} gold={session.Profile.Wallet.Gold} time={session.Profile.PlayTime:0}s");
                    Press("MenuButton");
                    Wait(2d);
                    break;
            }
        }

        private static void Play()
        {
            PlayerCharacter player = All<PlayerCharacter>().FirstOrDefault();
            NavigationGrid grid = All<NavigationGrid>().FirstOrDefault();
            if (player == null || grid == null)
            {
                return;
            }

            var health = player.GetComponent<Health>();
            if (health.IsDead)
            {
                return;
            }

            if (!gameOverTested)
            {
                Shot("2-dungeon01");
                health.TakeDamage(new DamageInfo(100000, player.transform.position));
                Wait(1d);
                return;
            }

            if (waitingForReload)
            {
                // Đồng hồ chơi chạy tiếp ngay khi vào màn nên không đưa vào so sánh.
                SaveData current = session.Capture();
                current.playTime = 0f;
                string now = JsonUtility.ToJson(current);
                Log(now == savedState ? "PASS Lưu rồi Tiếp tục giữ nguyên tiến trình" : $"FAILED: lưu lệch\n{savedState}\n{now}");
                waitingForReload = false;
                reloadTested = true;
            }

            PlayerProfile profile = session.Profile;
            Vector2 position = (Vector2)player.transform.position + Vector2.up * 0.28f;
            if (health.Current < health.Max * 0.45f && profile.Inventory.CountOf(DataBuilder.HealthPotion) > 0)
            {
                button = GamepadButton.LeftShoulder;
                Wait(0.12d, true);
                return;
            }

            if (profile.Mana < 15 && profile.Inventory.CountOf(DataBuilder.ManaPotion) > 0)
            {
                button = GamepadButton.RightShoulder;
                Wait(0.12d, true);
                return;
            }

            if (DodgeBoss(position))
            {
                return;
            }

            List<EnemyController> enemies = All<EnemyController>().Where(enemy => !enemy.Health.IsDead).ToList();
            if (fightTarget != null && !fightTarget.Health.IsDead && CanReach(grid, position, fightTarget.Movement.Position))
            {
                CheckStuck(position);
                Fight(grid, position, player, fightTarget, enemies);
                return;
            }

            EnemyController nearest = enemies.Where(enemy => IsThreat(enemy, position) && CanReach(grid, position, enemy.Movement.Position))
                .OrderBy(enemy => Vector2.Distance(enemy.Movement.Position, position)).FirstOrDefault();
            if (nearest != null)
            {
                fightTarget = nearest;
                Fight(grid, position, player, nearest, enemies);
                return;
            }

            if (HasUnwornEquipment())
            {
                button = GamepadButton.Select;
                Wait(0.3d, true);
                return;
            }

            CheckStuck(position);
            if (!Explore(grid, position, enemies))
            {
                Log($"Không còn mục tiêu ở {sceneName}");
                Wait(3d);
            }
        }

        /// <summary>Chỉ dừng lại đánh khi quái đã phát hiện mình hoặc ở rất gần, để không phân vân giữa quái và đồ.</summary>
        private static bool IsThreat(EnemyController enemy, Vector2 position)
        {
            float distance = Vector2.Distance(enemy.Movement.Position, position);
            return distance < 3f || (enemy.Sensor.IsAware && distance < 9f);
        }

        private static bool Explore(NavigationGrid grid, Vector2 position, List<EnemyController> enemies)
        {
            if (pickupTarget != null && Usable(pickupTarget) && CanReach(grid, position, pickupTarget.transform.position))
            {
                return MoveTo(grid, position, pickupTarget.transform.position);
            }

            ItemPickup pickup = All<ItemPickup>().Where(item => Usable(item) && CanReach(grid, position, item.transform.position))
                .OrderBy(item => Vector2.Distance(item.transform.position, position)).FirstOrDefault();
            if (pickup != null)
            {
                pickupTarget = pickup;
                return MoveTo(grid, position, pickup.transform.position);
            }

            Chest chest = All<Chest>().FirstOrDefault(item => item.CanInteract && Usable(item));
            if (chest != null && UseObject(grid, position, chest))
            {
                return true;
            }

            UpgradeAltar altar = All<UpgradeAltar>().FirstOrDefault();
            int cost = ProgressionRules.UpgradeCost(session.Profile.TotalUpgrades, session.Config);
            if (altar != null && session.Profile.Wallet.Gold >= cost && UseObject(grid, position, altar))
            {
                return true;
            }

            UsedSavePoints.Add(session.Profile.SpawnPointId);
            SavePoint savePoint = All<SavePoint>().FirstOrDefault(point => !UsedSavePoints.Contains(point.Id) && Usable(point));
            if (savePoint != null && UseObject(grid, position, savePoint))
            {
                return true;
            }

            if (!reloadTested && sceneName == SceneNames.Dungeon02 && !string.IsNullOrEmpty(session.Profile.SpawnPointId))
            {
                // Lưu tại đây rồi thoát ra menu và vào lại để so sánh.
                ProjectAssets.Event<GameEventChannel>("SaveRequested").Raise();
                var saved = JsonUtility.FromJson<SaveData>(File.ReadAllText(SaveFileGuard.SavePath));
                saved.playTime = 0f;
                savedState = JsonUtility.ToJson(saved);
                waitingForReload = true;
                button = GamepadButton.Start;
                Wait(0.4d, true);
                return true;
            }

            EnemyController enemy = enemies.Where(item => CanReach(grid, position, item.Movement.Position))
                .OrderBy(item => Vector2.Distance(item.Movement.Position, position)).FirstOrDefault();
            if (enemy != null)
            {
                fightTarget = enemy;
                return MoveTo(grid, position, enemy.Movement.Position);
            }

            if (session.Profile.Inventory.CountOf(DataBuilder.Key) > 0)
            {
                foreach (LockedDoor door in All<LockedDoor>().Where(item => item.CanInteract))
                {
                    if (UseObject(grid, position, door))
                    {
                        return true;
                    }
                }
            }

            LevelExit exit = All<LevelExit>().FirstOrDefault();
            return exit != null && CanReach(grid, position, exit.transform.position) && MoveTo(grid, position, exit.transform.position);
        }

        private static void Fight(NavigationGrid grid, Vector2 position, PlayerCharacter player, EnemyController enemy, List<EnemyController> all)
        {
            bool isBoss = enemy.Data.immuneToStagger;
            if (isBoss && !bossShotTaken && enemy.Sensor.IsAware)
            {
                bossShotTaken = true;
                Shot("7-boss");
            }

            Vector2 delta = enemy.Movement.Position + Vector2.up * 0.25f - position;
            int close = all.Count(other => Vector2.Distance(other.Movement.Position, position) < 1.9f);
            if (session.Profile.Mana >= 15 && (close >= 2 || (isBoss && close >= 1)) && Time.frameCount % 20 == 0)
            {
                button = GamepadButton.North;
                return;
            }

            bool horizontal = Mathf.Abs(delta.x) > Mathf.Abs(delta.y);
            float along = horizontal ? Mathf.Abs(delta.x) : Mathf.Abs(delta.y);
            float across = horizontal ? Mathf.Abs(delta.y) : Mathf.Abs(delta.x);
            float reach = isBoss ? 2f : 1.35f;
            if (along < reach && across < 0.7f)
            {
                Vector2 facing = horizontal ? new Vector2(Mathf.Sign(delta.x), 0f) : new Vector2(0f, Mathf.Sign(delta.y));
                if (Vector2.Dot(player.GetComponent<PlayerMovement>().Facing, facing) < 0.9f)
                {
                    stick = facing;
                }
                else if (Time.frameCount % 6 < 2)
                {
                    button = GamepadButton.West;
                }

                return;
            }

            MoveTo(grid, position, enemy.Movement.Position);
        }

        private static bool DodgeBoss(Vector2 position)
        {
            BossController boss = All<BossController>().FirstOrDefault();
            if (boss == null || !boss.IsBusy)
            {
                return false;
            }

            SpriteRenderer circle = boss.transform.Find("CircleWarning").GetComponent<SpriteRenderer>();
            SpriteRenderer line = boss.transform.Find("LineWarning").GetComponent<SpriteRenderer>();
            if (circle.enabled && Vector2.Distance(circle.transform.position, position) < circle.bounds.extents.x + 0.4f)
            {
                Vector2 away = position - (Vector2)circle.transform.position;
                stick = Cardinal(away);
                return true;
            }

            if (line.enabled)
            {
                Vector2 side = line.transform.up;
                float offset = Vector2.Dot(position - (Vector2)line.transform.position, side);
                if (Mathf.Abs(offset) < 1.5f)
                {
                    stick = Cardinal(side * (offset >= 0f ? 1f : -1f));
                    return true;
                }
            }

            return false;
        }

        private static void EquipFromInventory()
        {
            InventorySlotView slot = All<InventorySlotView>().FirstOrDefault(view => view.name.StartsWith("Slot") && view.Item is EquipmentData data && session.Profile.Equipment.Get(data.Slot) == null);
            if (slot == null)
            {
                if (ShotOnce("4-inventory"))
                {
                    return;
                }

                Press("CloseButton");
                Wait(0.4d);
                return;
            }

            string item = slot.Item.DisplayName;
            slot.GetComponent<Button>().onClick.Invoke();
            Press("UseButton");
            Log($"PASS Trang bị {item}: tấn công {session.Stats.Attack}, phòng thủ {session.Stats.Defense}");
            Wait(0.5d);
        }

        private static bool HasUnwornEquipment()
        {
            return session.Profile.Inventory.Slots.Any(slot => slot.Item is EquipmentData data && session.Profile.Equipment.Get(data.Slot) == null);
        }

        private static bool UseObject(NavigationGrid grid, Vector2 position, Component target)
        {
            Collider2D area = target.transform.Find("InteractArea").GetComponent<Collider2D>();
            if (Vector2.Distance(area.ClosestPoint(position), position) < 0.75f)
            {
                button = GamepadButton.South;
                Wait(0.35d, true);
                return true;
            }

            Bounds bounds = area.bounds;
            Vector2Int min = grid.WorldToCell(bounds.min + Vector3.one * 0.1f) - Vector2Int.one;
            Vector2Int max = grid.WorldToCell(bounds.max - Vector3.one * 0.1f) + Vector2Int.one;
            for (int x = min.x; x <= max.x; x++)
            {
                for (int y = min.y; y <= max.y; y++)
                {
                    bool corner = (x == min.x || x == max.x) && (y == min.y || y == max.y);
                    var cell = new Vector2Int(x, y);
                    if (!corner && grid.IsWalkable(cell) && CanReach(grid, position, grid.CellCenter(cell)))
                    {
                        return MoveTo(grid, position, grid.CellCenter(cell));
                    }
                }
            }

            return false;
        }

        private static bool CanReach(NavigationGrid grid, Vector2 from, Vector2 to)
        {
            return grid.TryFindPath(from, to, Path);
        }

        private static bool MoveTo(NavigationGrid grid, Vector2 position, Vector2 target)
        {
            if (!grid.TryFindPath(position, target, Path))
            {
                return false;
            }

            Vector2 next = Path.Count > 0 ? grid.CellCenter(Path[0]) : target;
            Vector2 delta = next - position;
            if (Path.Count > 0)
            {
                // Canh giữa ô trước khi rẽ để không cấn góc tường.
                Vector2 current = grid.CellCenter(grid.WorldToCell(position));
                bool horizontal = Mathf.Abs(next.x - current.x) > Mathf.Abs(next.y - current.y);
                float offset = horizontal ? current.y - position.y : current.x - position.x;
                if (Mathf.Abs(offset) > 0.17f)
                {
                    stick = horizontal ? new Vector2(0f, Mathf.Sign(offset)) : new Vector2(Mathf.Sign(offset), 0f);
                    return true;
                }

                delta = horizontal ? new Vector2(delta.x, 0f) : new Vector2(0f, delta.y);
            }

            stick = Cardinal(delta);
            return true;
        }

        private static void CheckStuck(Vector2 position)
        {
            if (Vector2.Distance(position, lastPosition) > 0.3f)
            {
                lastPosition = position;
                stuckSince = EditorApplication.timeSinceStartup;
            }
            else if (EditorApplication.timeSinceStartup - stuckSince > 12d)
            {
                Log($"STUCK tại {position} trong {sceneName} | {Describe(position)}");
                Shot("stuck");
                foreach (Component item in All<ItemPickup>().Cast<Component>().Concat(All<Chest>()).Concat(All<SavePoint>()))
                {
                    if (Vector2.Distance(item.transform.position, position) < 2.5f)
                    {
                        Unreachable.Add(item.name);
                    }
                }

                fightTarget = null;
                pickupTarget = null;
                stuckSince = EditorApplication.timeSinceStartup;
            }
        }

        /// <summary>Trạng thái lúc kẹt, đủ để phân biệt bot chọn sai mục tiêu với nhân vật bị khóa điều khiển.</summary>
        private static string Describe(Vector2 position)
        {
            PlayerCharacter player = All<PlayerCharacter>().First();
            var movement = player.GetComponent<PlayerMovement>();
            var combat = player.GetComponent<PlayerCombat>();
            string fight = fightTarget != null ? $"{fightTarget.name} {fightTarget.Movement.Position} hp={fightTarget.Health.Current}" : "-";
            string pickup = pickupTarget != null ? $"{pickupTarget.name} {pickupTarget.transform.position}" : "-";
            string near = string.Join(", ", All<Collider2D>().Where(item => Vector2.Distance(item.ClosestPoint(position), position) < 0.8f).Select(item => item.transform.root.name + "/" + item.name));
            return $"CanMove={movement.CanMove} busy={combat.IsBusy} speed={movement.Speed} timeScale={Time.timeScale} stick={lastStick} pad={pad.enabled} " +
                   $"fight={fight} pickup={pickup} path={Path.Count} near=[{near}]";
        }

        private static bool Usable(Component item) => !Unreachable.Contains(item.name);

        private static Vector2 Cardinal(Vector2 value)
        {
            return Mathf.Abs(value.x) > Mathf.Abs(value.y) ? new Vector2(Mathf.Sign(value.x), 0f) : new Vector2(0f, Mathf.Sign(value.y));
        }

        private static void Wait(double seconds, bool keepButton = false)
        {
            nextActionAt = EditorApplication.timeSinceStartup + seconds;
            if (keepButton)
            {
                // Gửi nút ngay, các khung hình sau sẽ tự nhả.
                InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(button.Value));
                button = null;
            }
        }

        private static void Shot(string name)
        {
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(EditorReport.FolderPath, name + ".png"));
        }

        /// <summary>Chụp lần đầu gặp màn hình này rồi đợi, để thao tác kế tiếp không làm đổi ảnh.</summary>
        private static bool ShotOnce(string name)
        {
            if (!ShotsTaken.Add(name))
            {
                return false;
            }

            Shot(name);
            Wait(0.5d);
            return true;
        }

        private static Button Find(string name)
        {
            return All<Button>().FirstOrDefault(candidate => candidate.name == name && candidate.gameObject.activeInHierarchy)
                   ?? throw new InvalidOperationException($"Không thấy nút {name}");
        }

        private static void Press(string name) => Find(name).onClick.Invoke();

        private static IEnumerable<T> All<T>() where T : Component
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
                    foreach (T component in root.GetComponentsInChildren<T>())
                    {
                        yield return component;
                    }
                }
            }
        }

        private sealed class TestCallbacks : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun)
            {
            }

            public void RunFinished(ITestResultAdaptor result)
            {
                Log($"TESTS passed={result.PassCount} failed={result.FailCount} skipped={result.SkipCount}");

                // Đợi Test Framework dọn dẹp xong mới được vào Play Mode.
                startPlayAt = EditorApplication.timeSinceStartup + 5d;
            }

            public void TestStarted(ITestAdaptor test)
            {
            }

            public void TestFinished(ITestResultAdaptor result)
            {
                if (!result.HasChildren && result.TestStatus == TestStatus.Failed)
                {
                    Log($"FAILED TEST {result.FullName}: {result.Message}");
                }
            }
        }
    }
}
