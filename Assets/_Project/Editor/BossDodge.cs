using System.Collections.Generic;
using System.Linq;
using DungeonAdventure.Enemy;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Cách né chiêu Boss dùng chung cho các bot: chỉ nhìn vòng và vạch cảnh báo như người chơi.</summary>
    internal static class BossDodge
    {
        private const float BodyRadius = 0.4f;
        private const float LookAhead = 4f;

        /// <returns>False nếu đang đứng chỗ an toàn.</returns>
        public static bool TryGetDirection(BossController boss, NavigationGrid grid, Vector2 position, out Vector2 direction)
        {
            direction = Vector2.zero;
            if (boss == null || !boss.IsBusy)
            {
                return false;
            }

            SpriteRenderer line = boss.transform.Find("LineWarning").GetComponent<SpriteRenderer>();
            if (line.enabled)
            {
                Vector2 side = line.transform.up;
                float offset = Vector2.Dot(position - (Vector2)line.transform.position, side);
                if (Mathf.Abs(offset) < 1.5f)
                {
                    direction = Cardinal(side * (offset >= 0f ? 1f : -1f));
                    return true;
                }
            }

            List<SpriteRenderer> circles = boss.GetComponentsInChildren<SpriteRenderer>()
                .Where(item => item.enabled && (item.name == "CircleWarning" || item.name.StartsWith("RockWarning"))).ToList();
            if (circles.All(circle => IsOutside(circle, position)))
            {
                return false;
            }

            // Đi theo hướng ra khỏi mọi vòng nhanh nhất mà không vướng tường.
            float best = float.PositiveInfinity;
            foreach (Vector2 candidate in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right })
            {
                for (float walked = 0.1f; walked < LookAhead && walked < best; walked += 0.1f)
                {
                    Vector2 point = position + candidate * walked;
                    if (!grid.IsWalkable(grid.WorldToCell(point)))
                    {
                        break;
                    }

                    if (circles.All(circle => IsOutside(circle, point)))
                    {
                        best = walked;
                        direction = candidate;
                    }
                }
            }

            return direction != Vector2.zero;
        }

        public static Vector2 Cardinal(Vector2 value)
        {
            return Mathf.Abs(value.x) > Mathf.Abs(value.y) ? new Vector2(Mathf.Sign(value.x), 0f) : new Vector2(0f, Mathf.Sign(value.y));
        }

        private static bool IsOutside(SpriteRenderer circle, Vector2 point)
        {
            return Vector2.Distance(circle.transform.position, point) > circle.bounds.extents.x + BodyRadius;
        }
    }
}
