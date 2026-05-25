using System;
using System.Collections.Generic;
using UnityEngine;
using DeliveryKing.Grid;
using DeliveryKing.Pathfinding;
using DeliveryKing.Utility;

namespace DeliveryKing.Entities
{
    /// <summary>
    /// 배달 라이더. 경로 노드 리스트를 따라 이동한다.
    /// 클래스명이 `Rider` 가 아닌 이유: Unity 의 com.unity.ide.rider 패키지가
    /// 글로벌 `Rider` 네임스페이스를 노출해 충돌을 일으키기 때문.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class DeliveryRider : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 7f;
        [SerializeField] private GridSystem grid;

        private List<GridNode> currentPath;
        private int pathIndex;
        private IPathfinder pathfinder;
        private SpriteRenderer sr;
        private bool carryingFood;

        public bool IsMoving => currentPath != null && pathIndex < currentPath.Count;
        public IReadOnlyList<GridNode> CurrentPath => currentPath;
        public IPathfinder Pathfinder { get => pathfinder; set => pathfinder = value; }
        public float MoveSpeed { get => moveSpeed; set => moveSpeed = value; }

        /// <summary>음식을 들고 있는지 — true 면 라이더 색이 노랑으로 바뀜.</summary>
        public bool CarryingFood
        {
            get => carryingFood;
            set
            {
                carryingFood = value;
                if (sr) sr.color = value ? SpriteFactory.Colors.RiderCarrying : SpriteFactory.Colors.Rider;
            }
        }

        /// <summary>새 경로가 계산될 때마다 발화 (시각화·로그용).</summary>
        public event Action<IReadOnlyList<GridNode>> OnPathChanged;

        /// <summary>경로 끝까지 도달했을 때 발화.</summary>
        public event Action OnArrived;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            pathfinder ??= new AStarPathfinder();
            CarryingFood = false; // 색 초기화
        }

        public void MoveTo(Vector2 worldTarget)
        {
            if (grid == null) { Debug.LogWarning("[DeliveryRider] GridSystem 미할당"); return; }

            var startNode = grid.WorldToNode(transform.position);
            var goalNode  = grid.WorldToNode(worldTarget);
            if (startNode == null || goalNode == null) return;

            currentPath = pathfinder.FindPath(grid, startNode, goalNode);
            pathIndex = 0;
            OnPathChanged?.Invoke(currentPath);
        }

        public void StopMoving()
        {
            currentPath = null;
            pathIndex = 0;
            OnPathChanged?.Invoke(null);
        }

        private void Update()
        {
            if (!IsMoving) return;

            var target = currentPath[pathIndex].WorldPosition;
            transform.position = Vector3.MoveTowards(transform.position, target,
                                                     moveSpeed * Time.deltaTime);
            if (((Vector2)transform.position - target).sqrMagnitude < 0.001f)
            {
                pathIndex++;
                if (pathIndex >= currentPath.Count) OnArrived?.Invoke();
            }
        }
    }
}
