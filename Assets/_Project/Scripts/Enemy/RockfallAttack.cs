using System.Collections;
using System.Collections.Generic;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Chiêu Đá rơi: hiện vòng cảnh báo trên sàn rồi thả đá xuống đúng các vòng đó.</summary>
    public sealed class RockfallAttack : MonoBehaviour
    {
        private const float FallSeconds = 0.35f;
        private const float FallHeight = 7f;
        private const float Jitter = 0.15f;
        private const float Knockback = 4f;

        [SerializeField] private MeleeHitbox hitbox;
        [SerializeField] private EffectPool landEffect;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip landClip;
        [Tooltip("Mỗi vòng cảnh báo ứng với một viên đá cùng thứ tự.")]
        [SerializeField] private SpriteRenderer[] warnings = new SpriteRenderer[0];
        [SerializeField] private SpriteRenderer[] rocks = new SpriteRenderer[0];
        [SerializeField, Min(0.1f)] private float warningSeconds = 0.9f;

        private readonly List<Vector2> points = new List<Vector2>();

        /// <summary>Đang có vòng cảnh báo trên sàn.</summary>
        public bool IsActive => warnings.Length > 0 && warnings[0].enabled;

        private void Awake()
        {
            Cancel();
        }

        public IEnumerator Cast(Vector2 target, int attack, NavigationGrid grid)
        {
            RockfallPattern.Choose(target, warnings.Length, point => grid.IsWalkable(grid.WorldToCell(point)), Jitter, points);
            for (int i = 0; i < points.Count; i++)
            {
                Transform warning = warnings[i].transform;
                warning.position = points[i];
                warning.localScale = Vector3.one * (RockfallPattern.Radius * 2f / warnings[i].sprite.bounds.size.x);
                warnings[i].enabled = true;
            }

            float landsAt = Time.time + warningSeconds;
            while (Time.time < landsAt)
            {
                MoveRocks(landsAt - Time.time);
                yield return null;
            }

            Land(attack);
        }

        /// <summary>Dọn hết vòng cảnh báo và đá, không gây sát thương.</summary>
        public void Cancel()
        {
            foreach (SpriteRenderer warning in warnings)
            {
                warning.enabled = false;
            }

            foreach (SpriteRenderer rock in rocks)
            {
                rock.enabled = false;
            }
        }

        private void MoveRocks(float secondsLeft)
        {
            if (secondsLeft > FallSeconds)
            {
                return;
            }

            float height = FallHeight * secondsLeft / FallSeconds;
            for (int i = 0; i < points.Count; i++)
            {
                rocks[i].transform.position = points[i] + Vector2.up * height;
                rocks[i].enabled = true;
            }
        }

        private void Land(int attack)
        {
            Cancel();
            sfxRequested.RaiseIfSet(landClip);
            bool hasHit = false;
            foreach (Vector2 point in points)
            {
                landEffect.Get(point);

                // Đứng chỗ hai vòng chồng nhau cũng chỉ mất máu một lần.
                hasHit = hasHit || hitbox.StrikeCircle(point, RockfallPattern.Radius, new DamageInfo(attack, point, Knockback)) > 0;
            }
        }
    }
}
