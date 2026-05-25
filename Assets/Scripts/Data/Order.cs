using UnityEngine;
using DeliveryKing.Entities;

namespace DeliveryKing.Data
{
    /// <summary>
    /// 한 건의 배달 주문. 픽업·배달 지점, 약속시각, 상태를 보관.
    /// 상태 전이: Pending → Assigned → PickedUp → Delivered  (또는 Expired)
    /// </summary>
    [System.Serializable]
    public class Order
    {
        public enum OrderState
        {
            Pending,    // 주문 발생, 아직 라이더가 안 잡음
            Assigned,   // 라이더가 가는 중 (중복 할당 방지)
            PickedUp,   // 라이더가 음식 들고 고객에게 가는 중
            Delivered,  // 완료
            Expired,    // 약속시각 초과 — 실패
        }

        public Restaurant PickupRestaurant;
        public Customer DeliveryCustomer;
        public float OrderTime;          // 주문 발생 시각 (Time.time)
        public float CookReadyTime;      // 조리 완료 예정 시각
        public float DeadlineTime;       // 이 시각 넘으면 페널티
        public int RewardScore = 100;
        public OrderState State = OrderState.Pending;

        public bool IsCooked(float now) => now >= CookReadyTime;
        public bool IsLate(float now)   => now > DeadlineTime;

        /// <summary>고객이 식별하기 좋게 주문 라벨을 만든다.</summary>
        public string Label
            => $"{(PickupRestaurant ? PickupRestaurant.Name : "?")} → {(DeliveryCustomer ? DeliveryCustomer.Label : "?")}";
    }
}
