using System;
using System.Collections.Generic;
using System.Linq;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.Items;
using DungeonAdventure.Managers;
using DungeonAdventure.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Kiểm thử va chạm: ở cả ba màn, đặt nhân vật cạnh từng bức tường và vật cản rồi đẩy cần về phía đó,
    /// sau đó đánh bật mạnh cùng hướng. Quái lao và đạn bay cũng không được lọt vào tường.
    /// Công cụ có dịch chuyển nhân vật và tắt AI của quái; phần chơi trọn game nằm ở <see cref="PlaythroughBot"/>.
    /// </summary>
    internal static class WallCollisionProbe
    {
        private const string Report = "walls";
        private const double Timeout = 600d;
        private const float SpeedUp = 6f;
        private const float BodyOffset = 0.28f;
        private const float BodyRadius = 0.3f;
        private const float Tolerance = 0.04f;

        private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        private static IEnumerator<double> steps;
        private static Gamepad pad;
        private static double resumeAt;
        private static double startedAt;
        private static int failures;
        private static int errorLines;
        private static NavigationGrid grid;

        [MenuItem("Dungeon Adventure/Test/Wall collisions")]
        private static void Run()
        {
            if (!SaveFileGuard.TryStash())
            {
                return;
            }

            EditorReport.Begin(Report);

            failures = errorLines = 0;
            EditorSceneManager.OpenScene(SceneBuilder.ScenePath(SceneNames.Bootstrap));
            steps = Scenario();
            startedAt = EditorApplication.timeSinceStartup;
            resumeAt = startedAt + 1d;
            EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < resumeAt)
            {
                return;
            }

            try
            {
                if (EditorApplication.timeSinceStartup - startedAt > Timeout)
                {
                    throw new TimeoutException("quá thời gian");
                }

                if (steps.MoveNext())
                {
                    resumeAt = EditorApplication.timeSinceStartup + steps.Current;
                    return;
                }

                Finish(failures == 0 ? "DONE tất cả đạt" : $"DONE {failures} mục lỗi");
            }
            catch (Exception exception)
            {
                Finish("FAILED: " + exception);
            }
        }

        private static void Finish(string result)
        {
            EditorReport.Line(Report, result);
            EditorApplication.update -= Tick;
            if (pad != null)
            {
                InputSystem.RemoveDevice(pad);
                pad = null;
            }

            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices;
            EditorApplication.ExitPlaymode();
            SaveFileGuard.Restore();
        }

        private static IEnumerator<double> Scenario()
        {
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            pad = InputSystem.AddDevice<Gamepad>("ProbeGamepad");
            while (All<GameManager>().Length == 0 || All<GameManager>()[0].State != GameState.MainMenu)
            {
                yield return 0.2d;
            }

            yield return 0.5d;
            ProjectAssets.Event<GameEventChannel>("NewGameRequested").Raise();
            foreach (string level in new[] { SceneNames.Dungeon01, SceneNames.Dungeon02, SceneNames.DungeonBoss })
            {
                if (level != SceneNames.Dungeon01)
                {
                    Time.timeScale = 1f;
                    ProjectAssets.Event<StringEventChannel>("LevelRequested").Raise(level);
                }

                while (SceneManager.GetActiveScene().name != level || All<GameManager>()[0].State != GameState.Playing || All<PlayerCharacter>().Length == 0)
                {
                    yield return 0.2d;
                }

                yield return 1d;
                IEnumerator<double> test = TestLevel(level);
                while (test.MoveNext())
                {
                    yield return test.Current;
                }
            }
        }

        private static IEnumerator<double> TestLevel(string level)
        {
            grid = All<NavigationGrid>()[0];
            PlayerCharacter player = All<PlayerCharacter>()[0];
            var body = player.GetComponent<Rigidbody2D>();
            var movement = player.GetComponent<PlayerMovement>();
            foreach (Behaviour hazard in All<SpikeTrap>().Cast<Behaviour>().Concat(All<ArrowTrap>()).Concat(All<LevelExit>()))
            {
                hazard.gameObject.SetActive(false);
            }

            EnemyController[] enemies = All<EnemyController>();
            foreach (EnemyController enemy in enemies)
            {
                enemy.enabled = false;
                enemy.Movement.Stop();
            }

            List<(Vector2Int cell, Vector2Int direction)> borders = Borders();
            int before = failures;
            foreach ((Vector2Int cell, Vector2Int direction) in borders)
            {
                // Sự kiện gửi từ Editor có thể tới trễ một nhịp, nên chờ nhân vật dừng hẳn rồi mới đặt lại vị trí,
                // và chờ nhận đúng hướng rồi mới tính giờ. Nếu không sẽ đo nhầm hướng của lượt trước.
                Time.timeScale = SpeedUp;
                for (int wait = 0; wait < 50 && (wait < 2 || movement.IsMoving); wait++)
                {
                    Push(Vector2.zero);
                    yield return 0.015d;
                }

                Vector2 start = grid.CellCenter(cell) - Vector2.up * BodyOffset;
                movement.ApplyKnockback(Vector2.zero);
                body.linearVelocity = Vector2.zero;
                body.position = start;
                player.transform.position = start;
                for (int wait = 0; wait < 50 && !(movement.IsMoving && movement.Facing == direction); wait++)
                {
                    Push(wait % 10 == 9 ? Vector2.zero : (Vector2)direction);
                    yield return 0.015d;
                }

                yield return 0.1d;
                if (!movement.IsMoving || movement.Facing != direction)
                {
                    Fail($"{level}: ô {cell} không nhận được cần hướng {direction}, chưa đo được");
                    continue;
                }

                CheckBody(level, "đi", cell, direction, body.position);
                movement.ApplyKnockback((Vector2)direction * 16f);
                yield return 0.06d;
                CheckBody(level, "bị đánh bật", cell, direction, body.position);
            }

            Push(Vector2.zero);
            Line(failures == before, $"{level}: nhân vật đâm vào {borders.Count} mặt tường và vật cản");

            before = failures;
            Time.timeScale = 2f;
            foreach (Vector2Int direction in Directions)
            {
                foreach (EnemyController enemy in enemies)
                {
                    enemy.Movement.Dash((Vector2)direction * 11f);
                }

                yield return 1.2d;
                foreach (EnemyController enemy in enemies)
                {
                    if (!grid.IsWalkable(grid.WorldToCell((Vector2)enemy.GetComponent<Collider2D>().bounds.center)))
                    {
                        Fail($"{level}: {enemy.name} lao hướng {direction} lọt vào tường tại {enemy.Movement.Position}");
                    }
                }
            }

            foreach (EnemyController enemy in enemies)
            {
                enemy.Movement.Stop();
            }

            Line(failures == before, $"{level}: {enemies.Length} quái lao vào tường theo 4 hướng");

            before = failures;
            int shots = 0;
            player.gameObject.layer = 2;
            foreach ((Vector2Int cell, Vector2Int direction) in borders.Where((_, index) => index % 6 == 0))
            {
                DataBuilder.Projectile("Fireball").Get(grid.CellCenter(cell)).Launch(-(Vector2)direction, 5f, 1);
                shots++;
            }

            for (int i = 0; i < 60; i++)
            {
                foreach (Projectile shot in All<Projectile>())
                {
                    if (!grid.IsWalkable(grid.WorldToCell(shot.transform.position)))
                    {
                        Fail($"{level}: đạn lọt vào tường tại {shot.transform.position}");
                    }
                }

                yield return 0.04d;
            }

            Line(failures == before, $"{level}: {shots} viên đạn dừng ở tường");
        }

        /// <summary>Mọi cặp ô đi được và hướng có tường, thùng, cột, rương hoặc cửa khóa chắn ngay cạnh.</summary>
        private static List<(Vector2Int, Vector2Int)> Borders()
        {
            var result = new List<(Vector2Int, Vector2Int)>();
            for (int x = 0; x < 80; x++)
            {
                for (int y = 0; y < 60; y++)
                {
                    var cell = new Vector2Int(x, y);
                    if (grid.IsWalkable(cell))
                    {
                        result.AddRange(Directions.Where(direction => !grid.IsWalkable(cell + direction)).Select(direction => (cell, direction)));
                    }
                }
            }

            return result;
        }

        private static void CheckBody(string level, string action, Vector2Int cell, Vector2Int direction, Vector2 position)
        {
            Vector2 offset = position + Vector2.up * BodyOffset - grid.CellCenter(cell);
            float travelled = Vector2.Dot(offset, direction);

            // Tâm cách mép tường đúng bằng bán kính. Đi chưa tới nơi nghĩa là phép thử không đẩy thật.
            float limit = 0.5f - BodyRadius;
            if (travelled > limit + Tolerance || travelled < limit - 0.1f)
            {
                Fail($"{level}: {action} từ ô {cell} hướng {direction}, tâm đi được {travelled:0.00}, đúng ra {limit:0.00}");
            }
        }

        private static void Push(Vector2 direction)
        {
            InputSystem.QueueStateEvent(pad, new GamepadState { leftStick = direction });
        }

        private static void Fail(string message)
        {
            failures++;
            if (errorLines++ < 25)
            {
                EditorReport.Line(Report, "FAILED " + message);
            }
        }

        private static void Line(bool passed, string what) => EditorReport.Line(Report, (passed ? "PASS " : "FAILED ") + what);

        private static T[] All<T>() where T : Component => UnityEngine.Object.FindObjectsByType<T>();
    }
}
