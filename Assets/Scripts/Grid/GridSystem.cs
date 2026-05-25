using System.Collections.Generic;
using UnityEngine;

namespace DeliveryKing.Grid
{
    /// <summary>
    /// 2D 격자맵. 월드 좌표 ↔ 격자 좌표 변환과 이웃 탐색을 제공한다.
    /// </summary>
    public class GridSystem : MonoBehaviour
    {
        [Header("격자 크기")]
        [SerializeField] private int width = 32;
        [SerializeField] private int height = 24;
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private Vector2 origin = Vector2.zero;

        [Header("대각선 이동")]
        [SerializeField] private bool allowDiagonal = true;

        private GridNode[,] nodes;

        public int Width => width;
        public int Height => height;
        public float CellSize => cellSize;

        private void Awake()
        {
            BuildGrid();
        }

        private void BuildGrid()
        {
            nodes = new GridNode[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector2 worldPos = origin + new Vector2(x * cellSize + cellSize * 0.5f,
                                                            y * cellSize + cellSize * 0.5f);
                    nodes[x, y] = new GridNode(x, y, worldPos, walkable: true);
                }
            }
        }

        public GridNode GetNode(int x, int y)
        {
            if (x < 0 || x >= width || y < 0 || y >= height) return null;
            return nodes[x, y];
        }

        public GridNode WorldToNode(Vector2 worldPos)
        {
            Vector2 local = worldPos - origin;
            int x = Mathf.FloorToInt(local.x / cellSize);
            int y = Mathf.FloorToInt(local.y / cellSize);
            return GetNode(x, y);
        }

        public IEnumerable<GridNode> GetNeighbors(GridNode node)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    if (!allowDiagonal && dx != 0 && dy != 0) continue;
                    var n = GetNode(node.X + dx, node.Y + dy);
                    if (n != null && n.Walkable) yield return n;
                }
            }
        }

        public void ResetAllNodes()
        {
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    nodes[x, y].ResetPathfindingState();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 1f, 1f, 0.2f);
            for (int x = 0; x <= width; x++)
                Gizmos.DrawLine(origin + new Vector2(x * cellSize, 0),
                                origin + new Vector2(x * cellSize, height * cellSize));
            for (int y = 0; y <= height; y++)
                Gizmos.DrawLine(origin + new Vector2(0, y * cellSize),
                                origin + new Vector2(width * cellSize, y * cellSize));
        }
    }
}
