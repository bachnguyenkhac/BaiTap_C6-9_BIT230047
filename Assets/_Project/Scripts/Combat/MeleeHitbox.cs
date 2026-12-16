using System.Collections.Generic;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Quét một vùng và gây sát thương cho mọi mục tiêu trong đó, mỗi mục tiêu một lần.</summary>
    public sealed class MeleeHitbox : MonoBehaviour
    {
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private LayerMask obstacleLayers;

        private readonly List<Collider2D> results = new List<Collider2D>(16);
        private readonly HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();

        public int StrikeBox(Vector2 center, Vector2 size, in DamageInfo info)
        {
            Physics2D.OverlapBox(center, size, 0f, CreateFilter(), results);
            return Apply(info);
        }

        public int StrikeCircle(Vector2 center, float radius, in DamageInfo info)
        {
            Physics2D.OverlapCircle(center, radius, CreateFilter(), results);
            return Apply(info);
        }

        private ContactFilter2D CreateFilter()
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(targetLayers);
            return filter;
        }

        private int Apply(in DamageInfo info)
        {
            alreadyHit.Clear();
            int hits = 0;
            foreach (Collider2D target in results)
            {
                var damageable = target.GetComponentInParent<IDamageable>();
                if (damageable == null || !alreadyHit.Add(damageable))
                {
                    continue;
                }

                // Không cho đánh xuyên tường.
                if (Physics2D.Linecast(info.Origin, target.bounds.center, obstacleLayers))
                {
                    continue;
                }

                if (damageable.TakeDamage(info))
                {
                    hits++;
                }
            }

            return hits;
        }
    }
}
