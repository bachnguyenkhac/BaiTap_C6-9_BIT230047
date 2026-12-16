using System;
using UnityEngine;

namespace DungeonAdventure.Core
{
    /// <summary>
    /// Điểm neo tới một Transform sinh ra lúc chạy (nhân vật). Camera và quái đọc neo này
    /// thay vì tự tìm kiếm trong Scene.
    /// </summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Transform Anchor", fileName = "TransformAnchor")]
    public sealed class TransformAnchor : ScriptableObject
    {
        [NonSerialized] private Transform target;

        public Transform Target => target;
        public bool IsSet => target != null;

        public void Set(Transform value)
        {
            target = value;
        }

        public void Clear(Transform value)
        {
            if (target == value)
            {
                target = null;
            }
        }
    }
}
