using UnityEngine;
using DeliveryKing.Entities;
using DeliveryKing.Grid;

namespace DeliveryKing.Debugging
{
    /// <summary>
    /// 라이더의 현재 경로와 알고리즘이 방문한 노드를 Gizmo로 그린다.
    /// Scene 뷰에서 A*와 Dijkstra의 탐색 영역 차이를 시각적으로 비교.
    /// </summary>
    [ExecuteAlways]
    public class PathVisualizer : MonoBehaviour
    {
        [SerializeField] private DeliveryRider rider;
        [SerializeField] private GridSystem grid;
        [SerializeField] private Color pathColor = new(0.2f, 0.9f, 0.3f, 1f);
        [SerializeField] private Color visitedColor = new(1f, 0.6f, 0.1f, 0.35f);
        [SerializeField] private float nodeRadius = 0.15f;

        private void OnDrawGizmos()
        {
            if (rider == null || grid == null) return;

            // 방문 노드 (탐색 영역)
            if (rider.Pathfinder?.LastVisitedNodes != null)
            {
                Gizmos.color = visitedColor;
                foreach (var n in rider.Pathfinder.LastVisitedNodes)
                    Gizmos.DrawCube(n.WorldPosition, Vector3.one * grid.CellSize * 0.9f);
            }

            // 최종 경로
            if (rider.CurrentPath != null && rider.CurrentPath.Count > 1)
            {
                Gizmos.color = pathColor;
                for (int i = 0; i < rider.CurrentPath.Count - 1; i++)
                {
                    Gizmos.DrawLine(rider.CurrentPath[i].WorldPosition,
                                    rider.CurrentPath[i + 1].WorldPosition);
                    Gizmos.DrawSphere(rider.CurrentPath[i].WorldPosition, nodeRadius);
                }
            }
        }
    }
}
