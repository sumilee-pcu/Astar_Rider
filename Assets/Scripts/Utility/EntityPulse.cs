using UnityEngine;
using DeliveryKing.Data;
using DeliveryKing.Entities;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// 활성 주문이 있을 때 부드럽게 스케일을 펄스시킨다.
    /// Restaurant·Customer 양쪽 모두 사용.
    /// </summary>
    public class EntityPulse : MonoBehaviour
    {
        [SerializeField] private float baseScale = 1f;
        [SerializeField] private float amplitude = 0.08f;
        [SerializeField] private float frequency = 2.5f;

        private Restaurant restaurant;
        private Customer customer;

        private void Awake()
        {
            restaurant = GetComponent<Restaurant>();
            customer   = GetComponent<Customer>();
            baseScale  = transform.localScale.x;
        }

        private void Update()
        {
            bool active = (restaurant != null && HasActiveOrder(restaurant.ActiveOrders))
                       || (customer != null && customer.GetComponent<Customer>() != null && IsBeingDeliveredTo());
            float s = active
                ? baseScale + Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * amplitude
                : Mathf.Lerp(transform.localScale.x, baseScale, Time.deltaTime * 6f);
            transform.localScale = new Vector3(s, s, 1f);
        }

        private static bool HasActiveOrder(System.Collections.Generic.IReadOnlyList<Order> orders)
        {
            foreach (var o in orders)
                if (o.State != Order.OrderState.Delivered && o.State != Order.OrderState.Expired)
                    return true;
            return false;
        }

        private bool IsBeingDeliveredTo()
        {
            // Customer의 incomingOrders 는 private이므로 컴포넌트 색상으로 간접 판단할 수도 있지만
            // 여기서는 단순화: 펄스는 Restaurant 위주 사용 권장.
            return false;
        }
    }
}
