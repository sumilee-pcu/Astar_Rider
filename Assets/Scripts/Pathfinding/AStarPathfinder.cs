using System.Collections.Generic;
using UnityEngine;
using DeliveryKing.Grid;

namespace DeliveryKing.Pathfinding
{
    /// <summary>
    /// 표준 A* 알고리즘 구현. 휴리스틱은 옥타일 거리(8방향).
    ///
    /// 학습 포인트:
    ///   - 휴리스틱 h(n)이 실제 비용보다 작거나 같아야(admissible) 최적해 보장
    ///   - WeightedHeuristic > 1 로 두면 빠르지만 비최적 — 학생이 실험
    /// </summary>
    public class AStarPathfinder : IPathfinder
    {
        public string AlgorithmName => "A*";

        /// <summary>휴리스틱 가중치. 1=표준, >1=Weighted A* (빠르지만 비최적).</summary>
        public float HeuristicWeight = 1f;

        private readonly HashSet<GridNode> visited = new();
        public IReadOnlyCollection<GridNode> LastVisitedNodes => visited;

        public List<GridNode> FindPath(GridSystem grid, GridNode start, GridNode goal)
        {
            grid.ResetAllNodes();
            visited.Clear();

            var openSet = new SortedSet<GridNode>(new NodeFComparer());
            start.G = 0f;
            start.H = Heuristic(start, goal) * HeuristicWeight;
            openSet.Add(start);
            start.InOpenSet = true;

            while (openSet.Count > 0)
            {
                var current = openSet.Min;
                openSet.Remove(current);
                current.InOpenSet = false;
                current.InClosedSet = true;
                visited.Add(current);

                if (current == goal)
                    return Reconstruct(goal);

                foreach (var neighbor in grid.GetNeighbors(current))
                {
                    if (neighbor.InClosedSet) continue;

                    float tentativeG = current.G + StepCost(current, neighbor);
                    if (tentativeG < neighbor.G)
                    {
                        // SortedSet 안의 노드는 키가 바뀌면 재삽입 필요
                        if (neighbor.InOpenSet) openSet.Remove(neighbor);
                        neighbor.Parent = current;
                        neighbor.G = tentativeG;
                        neighbor.H = Heuristic(neighbor, goal) * HeuristicWeight;
                        openSet.Add(neighbor);
                        neighbor.InOpenSet = true;
                    }
                }
            }
            return new List<GridNode>(); // 경로 없음
        }

        /// <summary>옥타일 거리 — 대각선 이동을 허용하는 그리드의 admissible 휴리스틱.</summary>
        private static float Heuristic(GridNode a, GridNode b)
        {
            int dx = Mathf.Abs(a.X - b.X);
            int dy = Mathf.Abs(a.Y - b.Y);
            const float D = 1f, D2 = 1.41421356f;
            return D * (dx + dy) + (D2 - 2 * D) * Mathf.Min(dx, dy);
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
            while (cur != null)
            {
                path.Add(cur);
                cur = cur.Parent;
            }
            path.Reverse();
            return path;
        }

        /// <summary>F값 기준 정렬. 동률이면 좌표로 tie-break (SortedSet 중복 방지).</summary>
        private class NodeFComparer : IComparer<GridNode>
        {
            public int Compare(GridNode a, GridNode b)
            {
                if (a == b) return 0;
                int cmp = a.F.CompareTo(b.F);
                if (cmp != 0) return cmp;
                cmp = a.H.CompareTo(b.H);
                if (cmp != 0) return cmp;
                cmp = a.X.CompareTo(b.X);
                if (cmp != 0) return cmp;
                return a.Y.CompareTo(b.Y);
            }
        }
    }
}
