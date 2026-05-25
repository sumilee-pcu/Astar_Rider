using System;
using System.Collections.Generic;
using UnityEngine;
using DeliveryKing.Core;
using DeliveryKing.Entities;

namespace DeliveryKing.Data
{
    /// <summary>
    /// 주문 전체 수명주기 관리.
    /// 일정 간격으로 새 주문을 생성하고, 만료된 주문을 정리한다.
    /// 라이더 AI 는 FindNearestAvailable 로 다음 작업을 가져간다.
    /// </summary>
    public class OrderManager : MonoBehaviour
    {
        [Header("스폰 설정")]
        [SerializeField] private float spawnIntervalSeconds = 7f;
        [SerializeField] private int maxActiveOrders = 5;
        [SerializeField] private int initialOrderCount = 2;

        [Header("엔티티")]
        [SerializeField] private List<Restaurant> restaurants = new();
        [SerializeField] private List<Customer> customers = new();

        private readonly List<Order> orders = new();
        private float spawnTimer;

        public IReadOnlyList<Order> Orders => orders;
        public int TotalDelivered { get; private set; }
        public int TotalExpired   { get; private set; }

        public event Action<Order> OnOrderSpawned;
        public event Action<Order> OnOrderDelivered;
        public event Action<Order> OnOrderExpired;

        private bool initialSpawned;

        public void SetEntities(List<Restaurant> rs, List<Customer> cs)
        {
            restaurants = rs;
            customers   = cs;
            TrySpawnInitial();
        }

        private void Start()
        {
            TrySpawnInitial();
            // 게임 시작/재시작 시 옛 주문 모두 제거 (만료 폭탄 방지)
            var gm = Core.GameManager.Instance;
            if (gm != null) gm.OnGameStarted += HandleGameStarted;
        }

        private void OnDestroy()
        {
            var gm = Core.GameManager.Instance;
            if (gm != null) gm.OnGameStarted -= HandleGameStarted;
        }

        private void HandleGameStarted()
        {
            // 옛 주문 모두 정리
            foreach (var o in orders)
            {
                o.PickupRestaurant?.UnregisterOrder(o);
                o.DeliveryCustomer?.UnregisterOrder(o);
            }
            orders.Clear();
            initialSpawned = false;
            spawnTimer = 0f;
            TrySpawnInitial();
        }

        private void TrySpawnInitial()
        {
            if (initialSpawned) return;
            if (restaurants.Count == 0 || customers.Count == 0) return;
            for (int i = 0; i < initialOrderCount; i++) SpawnOrder();
            initialSpawned = true;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm != null && !gm.IsPlaying) return;

            // 만료 처리
            float now = Time.time;
            for (int i = orders.Count - 1; i >= 0; i--)
            {
                var o = orders[i];
                if (o.State == Order.OrderState.Delivered || o.State == Order.OrderState.Expired) continue;
                if (o.IsLate(now))
                {
                    o.State = Order.OrderState.Expired;
                    TotalExpired++;
                    OnOrderExpired?.Invoke(o);
                    o.PickupRestaurant?.UnregisterOrder(o);
                    o.DeliveryCustomer?.UnregisterOrder(o);
                    Debug.Log($"<color=#E63946>[만료] ❌ {o.Label} — 약속시각 초과, 페널티 -30점</color>");
                }
            }

            // 완료/만료된 것 정리
            orders.RemoveAll(o => o.State == Order.OrderState.Delivered || o.State == Order.OrderState.Expired);

            // 신규 스폰
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnIntervalSeconds && CountActive() < maxActiveOrders)
            {
                spawnTimer = 0f;
                SpawnOrder();
            }
        }

        private int CountActive()
        {
            int c = 0;
            foreach (var o in orders)
                if (o.State != Order.OrderState.Delivered && o.State != Order.OrderState.Expired) c++;
            return c;
        }

        public Order SpawnOrder()
        {
            if (restaurants.Count == 0 || customers.Count == 0) return null;

            var r = restaurants[UnityEngine.Random.Range(0, restaurants.Count)];
            var c = customers[UnityEngine.Random.Range(0, customers.Count)];
            float now = Time.time;
            var order = new Order
            {
                PickupRestaurant = r,
                DeliveryCustomer = c,
                OrderTime = now,
                CookReadyTime = now + r.AverageCookingSeconds,
                DeadlineTime = now + r.AverageCookingSeconds + c.PatienceSeconds,
                RewardScore = 100,
                State = Order.OrderState.Pending,
            };
            orders.Add(order);
            r.RegisterOrder(order);
            c.RegisterOrder(order);
            OnOrderSpawned?.Invoke(order);
            Debug.Log($"<color=#F4A261>[주문] 📦 {order.Label} | 조리 {r.AverageCookingSeconds:F0}s · 약속 {c.PatienceSeconds:F0}s</color>");
            return order;
        }

        /// <summary>
        /// 아직 할당되지 않은 주문 중 라이더 위치에서 가장 가까운 것 반환.
        /// 픽업거리 + 배달거리 합이 최소인 것을 선택 (간단한 휴리스틱).
        /// </summary>
        public Order FindNearestAvailable(Vector3 from)
        {
            Order best = null;
            float bestScore = float.PositiveInfinity;
            foreach (var o in orders)
            {
                if (o.State != Order.OrderState.Pending) continue;
                if (o.PickupRestaurant == null || o.DeliveryCustomer == null) continue;
                float pickup   = Vector3.Distance(from, o.PickupRestaurant.transform.position);
                float delivery = Vector3.Distance(o.PickupRestaurant.transform.position,
                                                  o.DeliveryCustomer.transform.position);
                float score = pickup + delivery;
                if (score < bestScore) { bestScore = score; best = o; }
            }
            return best;
        }

        public void MarkAssigned(Order o) => o.State = Order.OrderState.Assigned;
        public void MarkPickedUp(Order o) => o.State = Order.OrderState.PickedUp;

        public void CompleteOrder(Order o)
        {
            o.State = Order.OrderState.Delivered;
            TotalDelivered++;
            o.PickupRestaurant?.UnregisterOrder(o);
            o.DeliveryCustomer?.UnregisterOrder(o);
            OnOrderDelivered?.Invoke(o);
            float elapsed = Time.time - o.OrderTime;
            Debug.Log($"<color=#2A9D8F>[완료] ✅ {o.Label} | +{o.RewardScore}점 · 소요 {elapsed:F1}s</color>");
        }

        public int CountByState(Order.OrderState state)
        {
            int c = 0;
            foreach (var o in orders) if (o.State == state) c++;
            return c;
        }
    }
}
