using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Items
{
    /// <summary>Bẫy gắn tường, bắn tên đều đặn khi nhân vật ở gần.</summary>
    public sealed class ArrowTrap : MonoBehaviour
    {
        [SerializeField] private ProjectilePool arrowPool;
        [SerializeField] private TransformAnchor playerAnchor;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip shootClip;
        [SerializeField] private Vector2 direction = Vector2.right;
        [SerializeField, Min(0.3f)] private float interval = 2.2f;
        [SerializeField, Min(1f)] private float activeRange = 11f;
        [SerializeField, Min(1f)] private float arrowSpeed = 7f;
        [SerializeField, Min(1)] private int attack = 12;

        private float nextShot;

        private void Update()
        {
            if (Time.time < nextShot || !playerAnchor.IsSet)
            {
                return;
            }

            nextShot = Time.time + interval;
            if (Vector2.Distance(playerAnchor.Target.position, transform.position) > activeRange)
            {
                return;
            }

            Vector2 muzzle = (Vector2)transform.position + direction * 0.8f;
            arrowPool.Get(muzzle).Launch(direction, arrowSpeed, attack);
            sfxRequested.RaiseIfSet(shootClip);
        }
    }
}
