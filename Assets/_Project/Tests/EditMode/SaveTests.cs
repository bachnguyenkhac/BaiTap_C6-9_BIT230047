using System.IO;
using DungeonAdventure.SaveSystem;
using NUnit.Framework;
using UnityEngine;

namespace DungeonAdventure.Tests
{
    public sealed class SaveTests
    {
        private string path;
        private JsonFileStorage storage;
        private GameSession session;

        [SetUp]
        public void SetUp()
        {
            path = Path.Combine(Application.temporaryCachePath, "save-test.json");
            storage = new JsonFileStorage(path);
            storage.Delete();

            // Bản sao để test không đụng tới lượt chơi đang mở.
            session = Object.Instantiate(TestData.Load<GameSession>("Player/GameSession"));
        }

        [TearDown]
        public void TearDown()
        {
            storage.Delete();
            Object.DestroyImmediate(session);
        }

        [Test]
        public void SaveThenLoad_KeepsProgress()
        {
            session.StartNew();
            session.Profile.SceneName = "Dungeon_02";
            session.Profile.AddExperience(170, session.Config);
            session.Profile.Wallet.Add(77);
            session.Profile.Inventory.TryAdd(TestData.Potion, 3);
            session.Profile.Equipment.Equip(TestData.Sword);
            session.Profile.Health = 42;
            session.MarkCompleted("Dungeon_01/K_21_20");
            string before = JsonUtility.ToJson(session.Capture());

            Assert.IsTrue(storage.TryWrite(session.Capture()));
            session.StartNew();
            Assert.IsTrue(storage.TryRead(out SaveData loaded));
            session.Restore(loaded);

            Assert.AreEqual(before, JsonUtility.ToJson(session.Capture()));
            Assert.IsTrue(session.IsCompleted("Dungeon_01/K_21_20"));
        }

        [TestCase("")]
        [TestCase("{ hỏng")]
        [TestCase("{\"version\":99,\"level\":3,\"scene\":\"Dungeon_01\"}")]
        [TestCase("{\"version\":1,\"level\":0,\"scene\":\"\"}")]
        public void BrokenSave_IsRejectedWithoutException(string content)
        {
            File.WriteAllText(path, content);
            Assert.IsFalse(storage.TryRead(out SaveData data));
            Assert.IsNull(data);
        }

        [Test]
        public void MissingSave_ReturnsFalse()
        {
            Assert.IsFalse(storage.TryRead(out _));
        }

        [Test]
        public void Load_OldSaveWithoutRunId_StillWorks()
        {
            File.WriteAllText(path,
                "{\"version\":1,\"scene\":\"Dungeon_01\",\"spawnPoint\":\"\",\"playTime\":12.5,\"level\":3,\"experience\":20," +
                "\"health\":120,\"mana\":50,\"gold\":10,\"healthUpgrades\":0,\"attackUpgrades\":0,\"defenseUpgrades\":0," +
                "\"inventory\":[],\"equipment\":[],\"completedObjects\":[]}");

            Assert.IsTrue(storage.TryRead(out SaveData data));
            session.Restore(data);

            Assert.IsFalse(string.IsNullOrEmpty(session.RunId));
            Assert.AreEqual("Dungeon_01", session.Profile.SceneName);
            Assert.AreEqual(3, session.Profile.Level);
            Assert.AreEqual(120, session.Profile.Health);
        }

        [Test]
        public void SaveThenLoad_KeepsRunId()
        {
            session.StartNew();
            session.Profile.SceneName = "Dungeon_01";
            string runId = session.RunId;
            Assert.IsFalse(string.IsNullOrEmpty(runId));

            Assert.IsTrue(storage.TryWrite(session.Capture()));
            session.Clear();
            Assert.IsTrue(storage.TryRead(out SaveData loaded));
            session.Restore(loaded);

            Assert.AreEqual(runId, session.RunId);
        }
    }
}
