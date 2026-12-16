using System.Collections.Generic;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>Di chuyển quái: đi thẳng khi không vướng, tìm đường quanh vật cản khi bị chắn.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class EnemyMovement : MonoBehaviour
    {
        private const float RepathInterval = 0.3f;
        private const float KnockbackDamping = 40f;

        [SerializeField] private NavigationGrid navigation;
        [SerializeField] private LayerMask obstacleLayers;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField, Min(0.05f)] private float bodyRadius = 0.32f;

        private readonly List<Vector2Int> path = new List<Vector2Int>();
        private Rigidbody2D body;
        private Vector2 desiredVelocity;
        private Vector2 knockback;
        private float nextRepath;
        private int pathIndex;
        private bool directRoute;

        public float Speed { get; set; } = 1f;
        public Vector2 Position => body.position;
        public NavigationGrid Navigation => navigation;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        /// <summary>Gán lưới cho quái được triệu hồi lúc chơi.</summary>
        public void SetNavigation(NavigationGrid grid)
        {
            navigation = grid;
        }

        public void MoveTowards(Vector2 target)
        {
            if (Time.time >= nextRepath)
            {
                nextRepath = Time.time + RepathInterval + Random.value * 0.1f;
                directRoute = IsDirectRouteClear(target);
                if (!directRoute)
                {
                    navigation.TryFindPath(body.position, target, path);
                    pathIndex = 0;
                }
            }

            Vector2 next = directRoute ? target : NextPathPoint(target);
            SetVelocity((next - body.position).normalized * Speed);
        }

        public void MoveAwayFrom(Vector2 threat)
        {
            Vector2 away = (body.position - threat).normalized;

            // Bị dồn vào tường thì trượt sang bên.
            if (Physics2D.CircleCast(body.position, bodyRadius, away, 0.5f, obstacleLayers))
            {
                away = new Vector2(-away.y, away.x);
            }

            SetVelocity(away * Speed);
            Face(threat);
        }

        public void Stop()
        {
            desiredVelocity = Vector2.zero;
        }

        /// <summary>Đặt vận tốc trực tiếp, dùng cho cú lao.</summary>
        public void Dash(Vector2 velocity)
        {
            SetVelocity(velocity);
        }

        public void ApplyKnockback(Vector2 velocity)
        {
            knockback = velocity;
        }

        public void Face(Vector2 target)
        {
            float difference = target.x - body.position.x;
            if (Mathf.Abs(difference) > 0.05f)
            {
                spriteRenderer.flipX = difference < 0f;
            }
        }

        private void FixedUpdate()
        {
            body.linearVelocity = desiredVelocity + knockback;
            knockback = Vector2.MoveTowards(knockback, Vector2.zero, KnockbackDamping * Time.fixedDeltaTime);
        }

        private void SetVelocity(Vector2 velocity)
        {
            desiredVelocity = velocity;
            if (Mathf.Abs(velocity.x) > 0.1f)
            {
                spriteRenderer.flipX = velocity.x < 0f;
            }
        }

        private bool IsDirectRouteClear(Vector2 target)
        {
            Vector2 offset = target - body.position;
            return !Physics2D.CircleCast(body.position, bodyRadius, offset.normalized, offset.magnitude, obstacleLayers);
        }

        private Vector2 NextPathPoint(Vector2 fallback)
        {
            while (pathIndex < path.Count)
            {
                Vector2 point = navigation.CellCenter(path[pathIndex]);
                if (Vector2.Distance(point, body.position) > 0.15f)
                {
                    return point;
                }

                pathIndex++;
            }

            return path.Count == 0 ? body.position : fallback;
        }
    }
}
