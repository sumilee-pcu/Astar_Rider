using UnityEngine;
using DeliveryKing.Entities;
using DeliveryKing.Utility;

namespace DeliveryKing.Debugging
{
    /// <summary>
    /// 라이더의 현재 경로를 LineRenderer로 그린다.
    /// PathVisualizer 가 Scene 뷰 Gizmo 라면, 이건 Game 뷰에서도 보이는 진짜 그래픽.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class PathLineRenderer : MonoBehaviour
    {
        [SerializeField] private DeliveryRider rider;
        [SerializeField] private float lineWidth = 0.12f;

        private LineRenderer lr;

        private void Awake()
        {
            lr = GetComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = lr.endColor = SpriteFactory.Colors.PathLine;
            lr.startWidth = lr.endWidth = lineWidth;
            lr.numCornerVertices = 4;
            lr.sortingOrder = 1;
            lr.useWorldSpace = true;
            lr.positionCount = 0;
        }

        private void OnEnable()
        {
            if (rider != null) rider.OnPathChanged += UpdatePath;
        }

        private void OnDisable()
        {
            if (rider != null) rider.OnPathChanged -= UpdatePath;
        }

        private void UpdatePath(System.Collections.Generic.IReadOnlyList<Grid.GridNode> path)
        {
            if (path == null || path.Count < 2) { lr.positionCount = 0; return; }
            lr.positionCount = path.Count;
            for (int i = 0; i < path.Count; i++)
                lr.SetPosition(i, new Vector3(path[i].WorldPosition.x, path[i].WorldPosition.y, -0.1f));
        }
    }
}
