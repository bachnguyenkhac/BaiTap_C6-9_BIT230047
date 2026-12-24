using System.IO;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using NUnit.Framework;
using UnityEngine;

namespace DungeonAdventure.Tests
{
    public sealed class LeaderboardTests
    {
        private string path;
        private LeaderboardStorage storage;

        [SetUp]
        public void SetUp()
        {
            path = Path.Combine(Application.temporaryCachePath, "leaderboard-test.json");
            storage = new LeaderboardStorage(path);
            storage.Delete();
        }

        [TearDown]
        public void TearDown()
        {
            storage.Delete();
        }

        [Test]
        public void Score_WithVictory_AddsVictoryAndTimeBonus()
        {
            ScoreBreakdown score = ScoreRules.Calculate(level: 3, gold: 100, upgrades: 2, equipmentCount: 2, playTimeSeconds: 120, victory: true);

            Assert.AreEqual(600, score.LevelPoints);
            Assert.AreEqual(100, score.GoldPoints);
            Assert.AreEqual(300, score.UpgradePoints);
            Assert.AreEqual(200, score.EquipmentPoints);
            Assert.AreEqual(5000, score.VictoryPoints);
            Assert.AreEqual(1680, score.TimePoints);
            Assert.AreEqual(7880, score.Total);
        }

        [Test]
        public void Score_WithoutVictory_HasNoVictoryOrTimeBonus()
        {
            ScoreBreakdown score = ScoreRules.Calculate(level: 3, gold: 100, upgrades: 2, equipmentCount: 2, playTimeSeconds: 120, victory: false);

            Assert.AreEqual(0, score.VictoryPoints);
            Assert.AreEqual(0, score.TimePoints);
            Assert.AreEqual(1200, score.Total);
        }

        [Test]
        public void Score_TimeBonusStopsAtZero_AndNegativeInputsAreIgnored()
        {
            ScoreBreakdown slow = ScoreRules.Calculate(1, 0, 0, 0, 1800, victory: true);
            Assert.AreEqual(0, slow.TimePoints);
            Assert.AreEqual(5200, slow.Total);

            ScoreBreakdown oneSecond = ScoreRules.Calculate(1, 0, 0, 0, 1799, victory: true);
            Assert.AreEqual(1, oneSecond.TimePoints);

            ScoreBreakdown clamped = ScoreRules.Calculate(-5, -10, -1, -2, -50, victory: true);
            Assert.AreEqual(0, clamped.LevelPoints);
            Assert.AreEqual(0, clamped.GoldPoints);
            Assert.AreEqual(0, clamped.UpgradePoints);
            Assert.AreEqual(0, clamped.EquipmentPoints);
            Assert.AreEqual(5000, clamped.VictoryPoints);
            Assert.AreEqual(1800, clamped.TimePoints);
            Assert.AreEqual(6800, clamped.Total);
        }

        [Test]
        public void Score_ProfileCountsEquippedItems()
        {
            var session = Object.Instantiate(TestData.Load<GameSession>("Player/GameSession"));
            try
            {
                session.StartNew();
                session.Profile.Wallet.Add(35);
                session.Profile.Equipment.Equip(TestData.Sword);
                session.Profile.Equipment.Equip(TestData.Armor);

                ScoreBreakdown score = ScoreRules.Calculate(session.Profile, victory: true);

                Assert.AreEqual(200, score.LevelPoints);
                Assert.AreEqual(35, score.GoldPoints);
                Assert.AreEqual(200, score.EquipmentPoints);
                Assert.AreEqual(5000, score.VictoryPoints);
                Assert.AreEqual(1800, score.TimePoints);
                Assert.AreEqual(7235, score.Total);
            }
            finally
            {
                Object.DestroyImmediate(session);
            }
        }

        [Test]
        public void Format_UsesVietnameseSeparators()
        {
            Assert.AreEqual("8.650", ScoreRules.Format(8650));
            Assert.AreEqual("0", ScoreRules.Format(0));
            Assert.AreEqual("04:15", ScoreRules.FormatTime(255f));
            Assert.AreEqual("00:05", ScoreRules.FormatTime(5f));
            Assert.AreEqual("1:01:05", ScoreRules.FormatTime(3665f));
        }

        [Test]
        public void Submit_SortsByScore_AndKeepsOnlyTopTen()
        {
            var board = new Leaderboard();
            for (int i = 1; i <= 12; i++)
            {
                ScorePlacement placement = board.Submit(Entry("run" + i, i * 100));
                if (i <= 10)
                {
                    Assert.IsTrue(placement.OnBoard, $"Lượt {i} phải nằm trong top 10.");
                }
            }

            Assert.AreEqual(Leaderboard.Capacity, board.Count);
            Assert.AreEqual(1200, board.BestScore);
            Assert.AreEqual("run12", board.Best.runId);
            for (int i = 0; i < board.Count; i++)
            {
                Assert.AreEqual((12 - i) * 100, board.Entries[i].score);
            }

            Assert.AreEqual(0, board.RankOf("run1"));
            Assert.AreEqual(0, board.RankOf("run2"));
            Assert.AreEqual(1, board.RankOf("run12"));
            Assert.AreEqual(10, board.RankOf("run3"));
        }

        [Test]
        public void Submit_HigherScoreThanRecord_IsNewRecord()
        {
            var board = new Leaderboard();

            ScorePlacement first = board.Submit(Entry("a", 1000));
            Assert.AreEqual(1, first.Rank);
            Assert.IsTrue(first.IsNewRecord);

            ScorePlacement lower = board.Submit(Entry("b", 800));
            Assert.AreEqual(2, lower.Rank);
            Assert.IsFalse(lower.IsNewRecord);

            ScorePlacement top = board.Submit(Entry("c", 1500));
            Assert.AreEqual(1, top.Rank);
            Assert.IsTrue(top.IsNewRecord);
            Assert.AreEqual("c", board.Best.runId);

            // Ghi lại đúng điểm kỷ lục cũ không phải là lập kỷ lục mới.
            ScorePlacement same = board.Submit(Entry("c", 1500));
            Assert.AreEqual(1, same.Rank);
            Assert.IsFalse(same.IsNewRecord);
        }

        [Test]
        public void Submit_SameRun_KeepsBestResult()
        {
            var board = new Leaderboard();
            board.Submit(Entry("run", 1000, victory: false, playTime: 300f));

            ScorePlacement worse = board.Submit(Entry("run", 600, victory: false, playTime: 320f));
            Assert.AreEqual(1, worse.Rank);
            Assert.IsFalse(worse.IsNewRecord);
            Assert.AreEqual(1000, worse.Entry.score);
            Assert.AreEqual(1, board.Count);
            Assert.AreEqual(1000, board.BestScore);

            ScorePlacement better = board.Submit(Entry("run", 1500, victory: true, playTime: 310f));
            Assert.AreEqual(1, better.Rank);
            Assert.IsTrue(better.IsNewRecord);
            Assert.AreEqual(1, board.Count);
            Assert.AreEqual(1500, board.BestScore);
        }

        [Test]
        public void Submit_TieBreak_PrefersVictoryThenFasterThenEarlier()
        {
            var board = new Leaderboard();
            board.Submit(Entry("lose", 1000, victory: false, playTime: 50f, date: 1));
            board.Submit(Entry("slow", 1000, victory: true, playTime: 200f, date: 2));
            board.Submit(Entry("lateWin", 1000, victory: true, playTime: 100f, date: 5));
            board.Submit(Entry("earlyWin", 1000, victory: true, playTime: 100f, date: 3));

            Assert.AreEqual("earlyWin", board.Entries[0].runId);
            Assert.AreEqual("lateWin", board.Entries[1].runId);
            Assert.AreEqual("slow", board.Entries[2].runId);
            Assert.AreEqual("lose", board.Entries[3].runId);
        }

        [Test]
        public void Storage_RoundTripsLeaderboard()
        {
            var board = new Leaderboard();
            board.Submit(Entry("runA", 5200, victory: true, playTime: 200f, date: 10, level: 6, gold: 213));
            board.Submit(Entry("runB", 1200, victory: false, playTime: 42.5f, date: 20, level: 3, gold: 80));
            Assert.IsTrue(storage.TryWrite(board.Save()));
            Assert.IsTrue(storage.Exists);

            Assert.IsTrue(storage.TryRead(out LeaderboardData loaded));
            var copy = new Leaderboard();
            copy.Load(loaded);

            Assert.AreEqual(2, copy.Count);
            Assert.AreEqual("runA", copy.Entries[0].runId);
            Assert.AreEqual(5200, copy.Entries[0].score);
            Assert.IsTrue(copy.Entries[0].victory);
            Assert.AreEqual(6, copy.Entries[0].level);
            Assert.AreEqual(213, copy.Entries[0].gold);
            Assert.AreEqual(200f, copy.Entries[0].playTime);
            Assert.AreEqual(10, copy.Entries[0].dateUtcTicks);
            Assert.AreEqual("runB", copy.Entries[1].runId);
            Assert.AreEqual(42.5f, copy.Entries[1].playTime);
            Assert.IsFalse(copy.Entries[1].victory);
        }

        [Test]
        public void Load_SkipsInvalidEntries_AndKeepsBetterDuplicate()
        {
            var data = new LeaderboardData
            {
                entries =
                {
                    null,
                    new ScoreEntry { runId = string.Empty, score = 9999 },
                    Entry("dup", 500),
                    Entry("dup", 900),
                    Entry("dup", 700),
                    Entry("ok", 100)
                }
            };

            var board = new Leaderboard();
            board.Load(data);

            Assert.AreEqual(2, board.Count);
            Assert.AreEqual("dup", board.Entries[0].runId);
            Assert.AreEqual(900, board.Entries[0].score);
            Assert.AreEqual("ok", board.Entries[1].runId);
        }

        [TestCase("")]
        [TestCase("{ hỏng")]
        [TestCase("{\"version\":99,\"entries\":[]}")]
        [TestCase("{\"version\":1}")]
        public void BrokenLeaderboardFile_IsRejectedWithoutException(string content)
        {
            File.WriteAllText(path, content);
            Assert.IsFalse(storage.TryRead(out LeaderboardData data));
            Assert.IsNull(data);
        }

        [Test]
        public void MissingLeaderboardFile_ReturnsFalse()
        {
            Assert.IsFalse(storage.TryRead(out _));
        }

        [Test]
        public void ScoreEntry_FormatsScoreAndTime()
        {
            var entry = new ScoreEntry { score = 8650, playTime = 255f };
            Assert.AreEqual("8.650", entry.FormattedScore);
            Assert.AreEqual("04:15", entry.FormattedTime);
            Assert.AreEqual(string.Empty, new ScoreEntry { dateUtcTicks = long.MaxValue }.FormattedDate);
        }

        private static ScoreEntry Entry(string runId, int score, bool victory = false, float playTime = 0f,
            long date = 0, int level = 1, int gold = 0)
        {
            return new ScoreEntry
            {
                runId = runId,
                playerName = "Người chơi " + runId,
                score = score,
                level = level,
                gold = gold,
                playTime = playTime,
                victory = victory,
                dateUtcTicks = date
            };
        }
    }
}
