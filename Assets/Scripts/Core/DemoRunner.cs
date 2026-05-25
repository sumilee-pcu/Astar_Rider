using UnityEngine;
using DeliveryKing.Entities;

namespace DeliveryKing.Core
{
    /// <summary>
    /// 데모용 — 라이더를 그리드의 두 지점 사이를 자동으로 왕복시킨다.
    /// 1주차 강의에서 알고리즘이 동작하는 것을 눈으로 확인할 용도.
    /// 실제 게임 로직(주문 발생 → 픽업 → 배달)은 5주차부터.
    /// </summary>
    [RequireComponent(typeof(DeliveryRider))]
    public class DemoRunner : MonoBehaviour
    {
        [SerializeField] private Vector2 pointA = new Vector2(2.5f, 20.5f);  // 좌상단 (Customer_Demo)
        [SerializeField] private Vector2 pointB = new Vector2(28.5f, 20.5f); // 우상단 (Restaurant_Demo)
        [SerializeField] private float pauseSeconds = 0.6f;

        private DeliveryRider rider;
        private bool goingToB = true;
        private float pauseUntil;

        private void Start()
        {
            rider = GetComponent<DeliveryRider>();
            rider.MoveTo(pointB);
            pauseUntil = 0f;
        }

        private void Update()
        {
            if (rider.IsMoving) return;
            if (Time.time < pauseUntil) return;

            goingToB = !goingToB;
            rider.MoveTo(goingToB ? pointB : pointA);
            pauseUntil = Time.time + pauseSeconds;
        }
    }
}
