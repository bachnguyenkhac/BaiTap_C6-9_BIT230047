using System;
using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>Lớp nền cho kênh sự kiện có kèm một giá trị.</summary>
    public abstract class EventChannel<T> : ScriptableObject
    {
        public event Action<T> Raised;

        public void Raise(T value)
        {
            Raised?.Invoke(value);
        }
    }
}
