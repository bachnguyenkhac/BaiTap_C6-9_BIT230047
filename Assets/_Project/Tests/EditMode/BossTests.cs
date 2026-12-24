using System.Collections.Generic;
using System.Linq;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeonAdventure.Tests
{
    public sealed class BossTests
    {
        private const float SlamReach = 2.6f;
        private const float ChargeRange = 8f;

        [Test]
        public void Boss_IsTougherThanBefore()
        {
            EnemyData boss = TestData.Load<EnemyData>("Enemies/Boss");
            Assert.AreEqual(900, boss.health);
            Assert.AreEqual(30, boss.attack);
        }

        [TestCase(1.5f, false, 0.10f)]
        [TestCase(5f, false, 0.40f)]
        [TestCase(1.5f, true, 0.20f)]
        [TestCase(5f, true, 0.50f)]
        [TestCase(9f, false, 1f)]
        public void Rockfall_IsMoreLikelyFarAway_AndWhenEnraged(float distance, bool enraged, float expected)
        {
            Assert.AreEqual(expected, Share(distance, enraged, BossMove.Rockfall), 0.011f);
        }

        [Test]
        public void OtherMoves_FollowDistanceAndRage()
        {
            Assert.AreEqual(0f, Share(1.5f, false, BossMove.Radial));
            Assert.AreEqual(0.25f, Share(1.5f, true, BossMove.Radial), 0.011f);
            Assert.AreEqual(0.9f, Share(1.5f, false, BossMove.Slam), 0.011f);
            Assert.AreEqual(0f, Share(1.5f, false, BossMove.Charge));
            Assert.AreEqual(0.6f, Share(5f, false, BossMove.Charge), 0.011f);
        }

        [Test]
        public void SummonedSlimes_UseBossFloorStrength()
        {
            var boss = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Enemies/Boss.prefab");
            var controller = new SerializedObject(boss.GetComponent<BossController>());
            Assert.AreEqual(1.7f, controller.FindProperty("minionHealthMultiplier").floatValue);
            Assert.AreEqual(2f, controller.FindProperty("minionAttackMultiplier").floatValue);
            Assert.AreEqual(SlamReach, controller.FindProperty("slamReach").floatValue, "Test chọn chiêu phải dùng đúng tầm của Boss thật.");
            Assert.AreEqual(ChargeRange, controller.FindProperty("chargeRange").floatValue);
        }

        [Test]
        public void Rockfall_InOpenRoom_HasFiveRocks_FirstOnPlayer()
        {
            var rocks = new List<Vector2>();
            var player = new Vector2(3.3f, -2.1f);
            RockfallPattern.Choose(player, 5, _ => true, 0.15f, rocks);
            Assert.AreEqual(5, rocks.Count);
            Assert.AreEqual(player, rocks[0]);
        }

        [Test]
        public void Rockfall_NeverMarksBlockedCells()
        {
            var rocks = new List<Vector2>();
            RockfallPattern.Choose(Vector2.zero, 5, point => point.x > -0.5f, 0f, rocks);
            Assert.IsTrue(rocks.All(rock => rock.x > -0.5f));
            RockfallPattern.Choose(Vector2.zero, 5, point => point == Vector2.zero, 0f, rocks);
            Assert.AreEqual(1, rocks.Count, "Hành lang hẹp thì chỉ còn viên ngay chỗ người chơi.");
        }

        /// <summary>Từ mọi chỗ đứng ở tầng Boss đều có đường đi ra khỏi vùng đá trong thời gian cảnh báo.</summary>
        [Test]
        public void Rockfall_AlwaysLeavesAnEscape_EverywhereOnBossFloor()
        {
            const float bodyRadius = 0.3f;
            const float reachable = 2.4f;
            Scene scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{SceneNames.DungeonBoss}.unity", OpenSceneMode.Additive);
            try
            {
                NavigationGrid grid = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<NavigationGrid>()).Single();
                var rocks = new List<Vector2>();
                int checkedCells = 0;
                for (int x = 0; x < 60; x++)
                {
                    for (int y = 0; y < 40; y++)
                    {
                        var cell = new Vector2Int(x, y);
                        if (!grid.IsWalkable(cell))
                        {
                            continue;
                        }

                        checkedCells++;
                        Vector2 player = grid.CellCenter(cell);
                        RockfallPattern.Choose(player, 5, point => grid.IsWalkable(grid.WorldToCell(point)), 0.15f, rocks);
                        bool safe = new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right }.Any(direction => CanEscape(player, direction));
                        Assert.IsTrue(safe, $"Không có đường né từ ô {cell}.");
                    }
                }

                Assert.Greater(checkedCells, 200);

                bool CanEscape(Vector2 from, Vector2 direction)
                {
                    for (float walked = 0f; walked <= reachable; walked += 0.1f)
                    {
                        Vector2 point = from + direction * walked;
                        if (!grid.IsWalkable(grid.WorldToCell(point)))
                        {
                            return false;
                        }

                        if (rocks.All(rock => Vector2.Distance(rock, point) > RockfallPattern.Radius + bodyRadius))
                        {
                            return true;
                        }
                    }

                    return false;
                }
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static float Share(float distance, bool enraged, BossMove move)
        {
            const int samples = 1000;
            int count = Enumerable.Range(0, samples)
                .Count(i => BossMoves.Choose(distance, SlamReach, ChargeRange, enraged, (i + 0.5f) / samples) == move);
            return (float)count / samples;
        }
    }
}
