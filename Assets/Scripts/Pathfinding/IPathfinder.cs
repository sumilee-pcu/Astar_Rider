using System.Collections.Generic;
using DeliveryKing.Grid;

namespace DeliveryKing.Pathfinding
{
    /// <summary>
    /// 모든 길찾기 알고리즘이 구현해야 하는 인터페이스.
    /// Dijkstra, A*, Weighted A*, D* Lite 등을 같은 시그니처로 교체할 수 있게 한다.
    /// </summary>
    public interface IPathfinder
    {
        /// <summary>알고리즘 이름 (UI 표시용).</summary>
        string AlgorithmName { get; }

        /// <summary>
        /// start → goal 최단(또는 근사) 경로를 반환.
        /// 경로가 없으면 빈 리스트.
        /// </summary>
        List<GridNode> FindPath(GridSystem grid, GridNode start, GridNode goal);

        /// <summary>마지막 탐색에서 방문한 노드 (시각화용).</summary>
        IReadOnlyCollection<GridNode> LastVisitedNodes { get; }
    }
}
