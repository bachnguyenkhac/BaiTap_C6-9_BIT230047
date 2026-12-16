using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Đưa hướng nhập bất kỳ về đúng 4 hướng.</summary>
    public static class CardinalInput
    {
        private const float DeadZone = 0.25f;
        private const float DiagonalTolerance = 0.1f;

        /// <param name="raw">Hướng thô từ bàn phím hoặc joystick.</param>
        /// <param name="lastStraight">Hướng thẳng gần nhất. Khi bấm chéo, ưu tiên trục vừa bấm thêm.</param>
        public static Vector2 Resolve(Vector2 raw, Vector2 lastStraight)
        {
            float x = Mathf.Abs(raw.x);
            float y = Mathf.Abs(raw.y);
            if (x < DeadZone && y < DeadZone)
            {
                return Vector2.zero;
            }

            bool horizontal = IsDiagonal(raw)
                ? Mathf.Abs(lastStraight.x) < Mathf.Abs(lastStraight.y)
                : x > y;
            return horizontal ? new Vector2(Mathf.Sign(raw.x), 0f) : new Vector2(0f, Mathf.Sign(raw.y));
        }

        public static bool IsDiagonal(Vector2 raw)
        {
            return Mathf.Abs(Mathf.Abs(raw.x) - Mathf.Abs(raw.y)) <= DiagonalTolerance;
        }
    }
}
