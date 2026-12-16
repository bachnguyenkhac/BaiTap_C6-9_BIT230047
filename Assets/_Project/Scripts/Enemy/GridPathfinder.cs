using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonAdventure.Enemy
{
    /// <summary>A* trên lưới ô vuông, đi 4 hướng. Là lớp C# thuần để kiểm thử được.</summary>
    public sealed class GridPathfinder
    {
        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };

        private readonly Dictionary<Vector2Int, int> costs = new Dictionary<Vector2Int, int>();
        private readonly Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        private readonly List<Node> heap = new List<Node>();

        private readonly struct Node
        {
            public readonly Vector2Int Cell;
            public readonly int Priority;

            public Node(Vector2Int cell, int priority)
            {
                Cell = cell;
                Priority = priority;
            }
        }

        /// <param name="result">Các ô cần đi qua, không gồm ô xuất phát.</param>
        /// <param name="maxVisited">Giới hạn số ô xét để không làm chậm khung hình.</param>
        public bool TryFindPath(Vector2Int start, Vector2Int goal, Func<Vector2Int, bool> isWalkable,
            List<Vector2Int> result, int maxVisited = 1500)
        {
            result.Clear();
            if (start == goal)
            {
                return true;
            }

            if (!isWalkable(goal))
            {
                return false;
            }

            costs.Clear();
            cameFrom.Clear();
            heap.Clear();
            costs[start] = 0;
            Push(new Node(start, 0));

            int visited = 0;
            while (heap.Count > 0 && visited++ < maxVisited)
            {
                Vector2Int current = Pop().Cell;
                if (current == goal)
                {
                    BuildPath(start, goal, result);
                    return true;
                }

                int nextCost = costs[current] + 1;
                foreach (Vector2Int direction in Directions)
                {
                    Vector2Int next = current + direction;
                    if (!isWalkable(next) || (costs.TryGetValue(next, out int known) && known <= nextCost))
                    {
                        continue;
                    }

                    costs[next] = nextCost;
                    cameFrom[next] = current;
                    int estimate = Mathf.Abs(goal.x - next.x) + Mathf.Abs(goal.y - next.y);
                    Push(new Node(next, nextCost + estimate));
                }
            }

            return false;
        }

        private void BuildPath(Vector2Int start, Vector2Int goal, List<Vector2Int> result)
        {
            for (Vector2Int cell = goal; cell != start; cell = cameFrom[cell])
            {
                result.Add(cell);
            }

            result.Reverse();
        }

        private void Push(Node node)
        {
            heap.Add(node);
            int child = heap.Count - 1;
            while (child > 0)
            {
                int parent = (child - 1) / 2;
                if (heap[parent].Priority <= heap[child].Priority)
                {
                    break;
                }

                (heap[parent], heap[child]) = (heap[child], heap[parent]);
                child = parent;
            }
        }

        private Node Pop()
        {
            Node top = heap[0];
            int last = heap.Count - 1;
            heap[0] = heap[last];
            heap.RemoveAt(last);

            int parent = 0;
            while (true)
            {
                int smallest = parent;
                for (int child = parent * 2 + 1; child <= parent * 2 + 2 && child < heap.Count; child++)
                {
                    if (heap[child].Priority < heap[smallest].Priority)
                    {
                        smallest = child;
                    }
                }

                if (smallest == parent)
                {
                    return top;
                }

                (heap[parent], heap[smallest]) = (heap[smallest], heap[parent]);
                parent = smallest;
            }
        }
    }
}
