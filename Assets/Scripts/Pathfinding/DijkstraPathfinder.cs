using System.Collections.Generic;
using UnityEngine;
using DeliveryKing.Grid;

namespace DeliveryKing.Pathfinding
{
    /// <summary>
    /// 다익스트라 구현 — A*의 H=0 특수 케이스.
    /// 2주차 강의에서 A*와 탐색 영역 비교용으로 사용한다.
    /// </summary>
    public class DijkstraPathfinder : IPathfinder
    {
        public string AlgorithmName => "Dijkstra";

        private readonly HashSet<GridNode> visited = new();
        public IReadOnlyCollection<GridNode> LastVisitedNodes => visited;

        public List<GridNode> FindPath(GridSystem grid, GridNode start, GridNode goal)
        {
            grid.ResetAllNodes();
            visited.Clear();

            var openSet = new SortedSet<GridNode>(new NodeGComparer());
            start.G = 0f;
            openSet.Add(start);
            start.InOpenSet = true;

            while (openSet.Count > 0)
            {
                var current = openSet.Min;
                openSet.Remove(current);
                current.InOpenSet = false;
                current.InClosedSet = true;
                visited.Add(current);

                if (current == goal) return Reconstruct(goal);

                foreach (var neighbor in grid.GetNeighbors(current))
                {
                    if (neighbor.InClosedSet) continue;

                    float tentativeG = current.G + StepCost(current, neighbor);
                    if (tentativeG < neighbor.G)
                    {
                        if (neighbor.InOpenSet) openSet.Remove(neighbor);
                        neighbor.Parent = current;
                        neighbor.G = tentativeG;
                        openSet.Add(neighbor);
                        neighbor.InOpenSet = true;
                    }
                }
            }
            return new List<GridNode>();
        }

        private static float StepCost(GridNode from, GridNode to)
        {
            float baseCost = (from.X != to.X && from.Y != to.Y) ? 1.41421356f : 1f;
            return baseCost * to.TerrainCost;
        }

        private static List<GridNode> Reconstruct(GridNode goal)
        {
            var path = new List<GridNode>();
            var cur = goal;
            while (cur != null) { path.Add(cur); cur = cur.Parent; }
            path.Reverse();
            return path;
        }

        private class NodeGComparer : IComparer<GridNode>
        {
            public int Compare(GridNode a, GridNode b)
            {
                if (a == b) return 0;
                int cmp = a.G.CompareTo(b.G);
                if (cmp != 0) return cmp;
                cmp = a.X.CompareTo(b.X);
                if (cmp != 0) return cmp;
                return a.Y.CompareTo(b.Y);
            }
        }
    }
}
