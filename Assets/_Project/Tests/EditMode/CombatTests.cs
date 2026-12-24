using DungeonAdventure.Combat;
using DungeonAdventure.Player;
using NUnit.Framework;
using UnityEngine;

namespace DungeonAdventure.Tests
{
    public sealed class CombatTests
    {
        [TestCase(12, 2, 10)]
        [TestCase(5, 5, 1)]
        [TestCase(1, 100, 1)]
        public void Damage_IsAttackMinusDefense_AtLeastOne(int attack, int defense, int expected)
        {
            Assert.AreEqual(expected, DamageCalculator.Calculate(attack, defense));
        }

        [Test]
        public void Health_DiesOnce_AndIgnoresLaterHits()
        {
            var health = new GameObject("test").AddComponent<Health>();
            int deaths = 0;
            health.Died += () => deaths++;
            health.Initialize(20, 20, 0);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(15, Vector2.zero)));
            Assert.IsTrue(health.TakeDamage(new DamageInfo(15, Vector2.zero)));
            Assert.IsFalse(health.TakeDamage(new DamageInfo(15, Vector2.zero)));
            health.Heal(10);

            Assert.AreEqual(0, health.Current);
            Assert.AreEqual(1, deaths);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Health_HealStopsAtMax()
        {
            var health = new GameObject("test").AddComponent<Health>();
            health.Initialize(100, 90, 0);
            health.Heal(40);
            Assert.AreEqual(100, health.Current);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Health_ShieldAbsorbsDamageBeforeHealth()
        {
            var health = new GameObject("test").AddComponent<Health>();
            health.Initialize(100, 100, 0, 30, 30);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(12, Vector2.zero)));
            Assert.AreEqual(18, health.Shield);
            Assert.AreEqual(100, health.Current);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(25, Vector2.zero)));
            Assert.AreEqual(0, health.Shield);
            Assert.AreEqual(93, health.Current);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(10, Vector2.zero)));
            Assert.AreEqual(83, health.Current);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Health_ConfigureWithShield_FillsNewShield()
        {
            var health = new GameObject("test").AddComponent<Health>();
            health.Initialize(100, 80, 2);
            Assert.AreEqual(0, health.ShieldMax);

            health.Configure(140, 6, 30);
            Assert.AreEqual(140, health.Max);
            Assert.AreEqual(120, health.Current);
            Assert.AreEqual(30, health.ShieldMax);
            Assert.AreEqual(30, health.Shield);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void CardinalInput_NeverReturnsDiagonal()
        {
            Assert.AreEqual(Vector2.zero, CardinalInput.Resolve(new Vector2(0.1f, 0.1f), Vector2.down));
            Assert.AreEqual(Vector2.right, CardinalInput.Resolve(new Vector2(0.9f, 0.3f), Vector2.down));
            Assert.AreEqual(Vector2.up, CardinalInput.Resolve(new Vector2(0.7f, 0.7f), Vector2.right));
            Assert.AreEqual(Vector2.left, CardinalInput.Resolve(new Vector2(-0.7f, 0.7f), Vector2.up));
        }
    }
}
