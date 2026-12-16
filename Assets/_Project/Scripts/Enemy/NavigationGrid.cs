using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace DungeonAdventure.Enemy
{
    /// <summary>Cho biết ô nào đi được, dựa trên các Tilemap của màn và các vật cản thêm vào (cửa khóa).</summary>
    public sealed class NavigationGrid : MonoBehaviour
    {
        public const float HalfCell = 0.5f;

        [SerializeField] private Tilemap floor;
        [SerializeField] private Tilemap[] blockingTilemaps = new Tilemap[0];

        private readonly HashSet<Vector2Int> blockedCells = new HashSet<Vector2Int>();
        private readonly GridPathfinder pathfinder = new GridPathfinder();

        public Vector2Int WorldToCell(Vector2 position)
        {
            return (Vector2Int)floor.WorldToCell(position);
        }

        public Vector2 CellCenter(Vector2Int cell)
        {
            return floor.GetCellCenterWorld((Vector3Int)cell);
        }

        public bool IsWalkable(Vector2Int cell)
        {
            if (blockedCells.Contains(cell) || !floor.HasTile((Vector3Int)cell))
            {
                return false;
            }

            foreach (Tilemap tilemap in blockingTilemaps)
            {
                if (tilemap.HasTile((Vector3Int)cell))
                {
                    return false;
                }
            }

            return true;
        }

        public void SetBlocked(Bounds area, bool blocked)
        {
            Vector2Int min = WorldToCell(area.min + Vector3.one * 0.1f);
            Vector2Int max = WorldToCell(area.max - Vector3.one * 0.1f);
            for (int x = min.x; x <= max.x; x++)
            {
                for (int y = min.y; y <= max.y; y++)
                {
                    if (blocked)
                    {
                        blockedCells.Add(new Vector2Int(x, y));
                    }
                    else
                    {
                        blockedCells.Remove(new Vector2Int(x, y));
                    }
                }
            }
        }

        /// <param name="bodyRadius">Thân rộng hơn một ô thì chỉ đi qua những ô có khoảng trống xung quanh.</param>
        public bool TryFindPath(Vector2 from, Vector2 to, List<Vector2Int> result, float bodyRadius = 0f)
        {
            Vector2Int goal = WorldToCell(to);
            if (bodyRadius <= HalfCell)
            {
                return pathfinder.TryFindPath(WorldToCell(from), goal, IsWalkable, result);
            }

            return pathfinder.TryFindPath(WorldToCell(from), goal, cell => IsWalkable(cell) && (cell == goal || HasClearance(cell)), result);
        }

        private bool HasClearance(Vector2Int cell)
        {
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    if (!IsWalkable(cell + new Vector2Int(x, y)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
