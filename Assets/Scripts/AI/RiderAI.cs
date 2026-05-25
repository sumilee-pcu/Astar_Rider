using UnityEngine;
using DeliveryKing.Core;
using DeliveryKing.Data;
using DeliveryKing.Entities;

namespace DeliveryKing.AI
{
    /// <summary>
    /// 라이더 자율 운영.
    /// 가장 가까운 미할당 주문을 받아 → 음식점에서 픽업 → 고객에게 배달 → 점수 획득.
    /// 학생이 이 클래스를 끄고 InputHandler 로 교체하면 수동 조작 가능.
    /// </summary>
    [RequireComponent(typeof(DeliveryRider))]
    public class RiderAI : MonoBehaviour
    {
        public enum AIState { Idle, GoingToRestaurant, WaitingForFood, GoingToCustomer }

        [SerializeField] private OrderManager orderManager;
        [SerializeField] private float arrivalDistance = 1.5f; // 셀 중심에서 어긋난 위치도 허용

        private DeliveryRider rider;
        private Order currentOrder;
        public AIState State { get; private set; } = AIState.Idle;
        public Order CurrentOrder => currentOrder;

        private void Awake() => rider = GetComponent<DeliveryRider>();

        private void Start()
        {
            // 게임 재시작 시 currentOrder 가 옛 주문을 가리키지 않도록 초기화
            var gm = GameManager.Instance;
            if (gm != null) gm.OnGameStarted += HandleGameStarted;
        }

        private void OnDestroy()
        {
            var gm = GameManager.Instance;
            if (gm != null) gm.OnGameStarted -= HandleGameStarted;
        }

        private void HandleGameStarted()
        {
            currentOrder = null;
            State = AIState.Idle;
            if (rider != null)
            {
                rider.StopMoving();
                rider.CarryingFood = false;
            }
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm != null && !gm.IsPlaying) return;
            if (orderManager == null) return;

            switch (State)
            {
                case AIState.Idle: TryAcquireOrder(); break;
                case AIState.GoingToRestaurant: TickGoingToRestaurant(); break;
                case AIState.WaitingForFood: TickWaitingForFood(); break;
                case AIState.GoingToCustomer: TickGoingToCustomer(); break;
            }
        }

        private void TryAcquireOrder()
        {
            currentOrder = orderManager.FindNearestAvailable(transform.position);
            if (currentOrder == null) return;
            orderManager.MarkAssigned(currentOrder);
            rider.CarryingFood = false;
            rider.MoveTo(currentOrder.PickupRestaurant.transform.position);
            State = AIState.GoingToRestaurant;
            Debug.Log($"<color=#9CDCFE>[AI] 🛵 {currentOrder.PickupRestaurant.Name} 으로 출발 (픽업)</color>");
        }

        private void TickGoingToRestaurant()
        {
            if (currentOrder == null || currentOrder.PickupRestaurant == null) { Reset(); return; }
            float dist = Vector3.Distance(transform.position,
                                          currentOrder.PickupRestaurant.transform.position);
            if (dist <= arrivalDistance && !rider.IsMoving) State = AIState.WaitingForFood;
        }

        private void TickWaitingForFood()
        {
            if (currentOrder == null) { Reset(); return; }
            if (!currentOrder.IsCooked(Time.time)) return;
            // 조리완료 → 픽업, 고객 향해 출발
            orderManager.MarkPickedUp(currentOrder);
            rider.CarryingFood = true;
            rider.MoveTo(currentOrder.DeliveryCustomer.transform.position);
            State = AIState.GoingToCustomer;
            Debug.Log($"<color=#FFC107>[AI] 🥡 {currentOrder.PickupRestaurant.Name} 픽업 완료 → {currentOrder.DeliveryCustomer.Label} 배달 출발</color>");
        }

        private void TickGoingToCustomer()
        {
            if (currentOrder == null || currentOrder.DeliveryCustomer == null) { Reset(); return; }
            float dist = Vector3.Distance(transform.position,
                                          currentOrder.DeliveryCustomer.transform.position);
            if (dist <= arrivalDistance && !rider.IsMoving)
            {
                // 보상: 약속 시간 대비 빨리 도착하면 보너스
                float remaining = currentOrder.DeadlineTime - Time.time;
                int bonus = Mathf.Max(0, Mathf.RoundToInt(remaining * 2f));
                currentOrder.RewardScore = 100 + bonus;
                orderManager.CompleteOrder(currentOrder);
                rider.CarryingFood = false;
                Reset();
            }
        }

        private void Reset()
        {
            currentOrder = null;
            State = AIState.Idle;
        }
    }
}
