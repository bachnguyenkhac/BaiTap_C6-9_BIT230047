using DungeonAdventure.Core;
using NUnit.Framework;
using UnityEngine;

namespace DungeonAdventure.Tests
{
    public sealed class EventChannelTests
    {
        [Test]
        public void GameEvent_Raise_CallsListenerUntilUnsubscribed()
        {
            var channel = ScriptableObject.CreateInstance<GameEventChannel>();
            int calls = 0;
            void Listener() => calls++;

            channel.Raised += Listener;
            channel.Raise();
            channel.Raised -= Listener;
            channel.Raise();

            Assert.AreEqual(1, calls);
            Object.DestroyImmediate(channel);
        }

        [Test]
        public void IntEvent_Raise_PassesValue()
        {
            var channel = ScriptableObject.CreateInstance<IntEventChannel>();
            int received = 0;
            channel.Raised += value => received = value;

            channel.Raise(42);

            Assert.AreEqual(42, received);
            Object.DestroyImmediate(channel);
        }

        [Test]
        public void Raise_WithoutListeners_DoesNotThrow()
        {
            var channel = ScriptableObject.CreateInstance<GameEventChannel>();
            Assert.DoesNotThrow(channel.Raise);
            Object.DestroyImmediate(channel);
        }
    }
}
