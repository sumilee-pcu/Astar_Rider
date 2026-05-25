using System.Collections.Generic;
using UnityEngine;
using DeliveryKing.Data;
using DeliveryKing.Utility;

namespace DeliveryKing.Entities
{
    /// <summary>
    /// 주문 고객. 자신을 향한 주문이 있으면 색이 바뀐다.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Customer : MonoBehaviour
    {
        [SerializeField] private string customerLabel = "고객";
        [SerializeField] private float patienceSeconds = 60f;

        public string Label => customerLabel;
        public float PatienceSeconds => patienceSeconds;

        private SpriteRenderer sr;
        private readonly List<Order> incomingOrders = new();

        public void Initialize(string label, float patience)
        {
            customerLabel = label;
            patienceSeconds = patience;
        }

        public void RegisterOrder(Order order) => incomingOrders.Add(order);
        public void UnregisterOrder(Order order) => incomingOrders.Remove(order);

        private void Awake() => sr = GetComponent<SpriteRenderer>();

        private void Update()
        {
            bool waiting = false;
            foreach (var o in incomingOrders)
            {
                if (o.State == Order.OrderState.Delivered || o.State == Order.OrderState.Expired) continue;
                waiting = true; break;
            }
            sr.color = waiting ? SpriteFactory.Colors.CustomerWaiting : SpriteFactory.Colors.CustomerIdle;
        }
    }
}
