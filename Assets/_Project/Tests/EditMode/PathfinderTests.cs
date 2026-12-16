using System.Collections.Generic;
using DungeonAdventure.Enemy;
using NUnit.Framework;
using UnityEngine;

namespace DungeonAdventure.Tests
{
    public sealed class PathfinderTests
    {
        // Bức tường dọc ở x = 2, chỉ hở ở y = 4.
        private static bool IsWalkable(Vector2Int cell)
        {
            bool inside = cell.x >= 0 && cell.x < 5 && cell.y >= 0 && cell.y < 5;
            return inside && (cell.x != 2 || cell.y == 4);
        }

        [Test]
        public void Path_GoesAroundWall_WithShortestLength()
        {
            var path = new List<Vector2Int>();
            bool found = new GridPathfinder().TryFindPath(new Vector2Int(0, 0), new Vector2Int(4, 0), IsWalkable, path);

            Assert.IsTrue(found);
            Assert.AreEqual(12, path.Count);
            Assert.AreEqual(new Vector2Int(4, 0), path[path.Count - 1]);
            CollectionAssert.Contains(path, new Vector2Int(2, 4));
        }

        [Test]
        public void Path_ToBlockedCell_Fails()
        {
            var path = new List<Vector2Int>();
            Assert.IsFalse(new GridPathfinder().TryFindPath(Vector2Int.zero, new Vector2Int(2, 0), IsWalkable, path));
        }
    }
}
