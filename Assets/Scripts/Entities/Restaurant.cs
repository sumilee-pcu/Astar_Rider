using System.Collections.Generic;
using UnityEngine;
using DeliveryKing.Data;
using DeliveryKing.Utility;

namespace DeliveryKing.Entities
{
    /// <summary>
    /// 음식점. 주문이 발생하면 라이더가 픽업하러 오는 지점.
    /// 보유한 주문 상태에 따라 색이 바뀐다 (시각적 피드백).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Restaurant : MonoBehaviour
    {
        [SerializeField] private string restaurantName = "이름없는식당";
        [SerializeField] private string cuisineType = "한식";
        [SerializeField] private float averageCookingSeconds = 8f;

        public string Name => restaurantName;
        public string Cuisine => cuisineType;
        public float AverageCookingSeconds => averageCookingSeconds;

        private SpriteRenderer sr;
        private readonly List<Order> activeOrders = new();
        public IReadOnlyList<Order> ActiveOrders => activeOrders;

        public void Initialize(string name, string cuisine, float cookSec)
        {
            restaurantName = name;
            cuisineType = cuisine;
            averageCookingSeconds = cookSec;
        }

        public void RegisterOrder(Order order) => activeOrders.Add(order);
        public void UnregisterOrder(Order order) => activeOrders.Remove(order);

        private void Awake() => sr = GetComponent<SpriteRenderer>();

        private void Update()
        {
            // 색 갱신: 조리완료 주문 있으면 민트, 조리중이면 주황, 없으면 회색
            float now = Time.time;
            bool hasReady = false, hasCooking = false;
            foreach (var o in activeOrders)
            {
                if (o.State == Order.OrderState.Delivered || o.State == Order.OrderState.Expired) continue;
                if (o.IsCooked(now)) hasReady = true;
                else hasCooking = true;
            }
            sr.color = hasReady ? SpriteFactory.Colors.RestaurantReady
                     : hasCooking ? SpriteFactory.Colors.RestaurantCooking
                     : SpriteFactory.Colors.RestaurantIdle;
        }
    }
}
