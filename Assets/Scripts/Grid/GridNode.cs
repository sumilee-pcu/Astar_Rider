using UnityEngine;

namespace DeliveryKing.Grid
{
    /// <summary>
    /// 격자의 한 칸. A*/Dijkstra가 사용하는 노드 단위.
    /// </summary>
    public class GridNode
    {
        public readonly int X;
        public readonly int Y;
        public Vector2 WorldPosition;

        /// <summary>걷기 가능 여부 (false = 벽/장애물).</summary>
        public bool Walkable;

        /// <summary>도로 가중치. 1.0=일반도로, 2.0=교통혼잡, 0.5=고속도로 등.</summary>
        public float TerrainCost = 1f;

        // --- 탐색 알고리즘이 사용하는 일시적 상태 ---
        public float G; // 시작점부터 누적 비용
        public float H; // 휴리스틱 추정치
        public float F => G + H;
        public GridNode Parent;
        public bool InOpenSet;
        public bool InClosedSet;

        public GridNode(int x, int y, Vector2 worldPos, bool walkable)
        {
            X = x;
            Y = y;
            WorldPosition = worldPos;
            Walkable = walkable;
        }

        public void ResetPathfindingState()
        {
            G = float.PositiveInfinity;
            H = 0f;
            Parent = null;
            InOpenSet = false;
            InClosedSet = false;
        }
    }
}
