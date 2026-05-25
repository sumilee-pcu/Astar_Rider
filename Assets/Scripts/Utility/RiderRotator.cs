using UnityEngine;
using DeliveryKing.Entities;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// 라이더 좌우 방향 표시 — **회전 없이 flipX 만** 사용.
    /// 스쿠터 스프라이트는 '오른쪽' 정면으로 그려져 있어,
    /// 왼쪽으로 갈 때만 좌우 미러링. 위/아래는 마지막 좌우 방향 유지.
    /// </summary>
    [RequireComponent(typeof(DeliveryRider))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class RiderRotator : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Vector3 lastPosition;

        private void Awake() => sr = GetComponent<SpriteRenderer>();
        private void Start() => lastPosition = transform.position;

        private void Update()
        {
            Vector3 delta = transform.position - lastPosition;
            if (delta.sqrMagnitude > 0.0001f)
            {
                // 수평 성분 있을 때만 방향 갱신 (수직 이동은 마지막 방향 유지)
                if (Mathf.Abs(delta.x) > 0.001f) sr.flipX = delta.x < 0f;
                lastPosition = transform.position;
            }

            // 회전 항상 0 — 스프라이트가 옆으로 눕거나 기울지 않음
            if (transform.eulerAngles.z != 0f)
                transform.eulerAngles = Vector3.zero;
        }
    }
}
