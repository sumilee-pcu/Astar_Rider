using UnityEngine;
using DeliveryKing.Core;
using DeliveryKing.Data;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// 배달 성공·만료 시 카메라 흔들기 (juicy feedback).
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private float deliverMagnitude = 0.12f;
        [SerializeField] private float expireMagnitude  = 0.25f;
        [SerializeField] private float duration = 0.25f;

        private Vector3 basePosition;
        private float shakeUntil;
        private float currentMagnitude;

        private void Start()
        {
            basePosition = transform.position;
            if (orderManager != null)
            {
                orderManager.OnOrderDelivered += _ => Trigger(deliverMagnitude);
                orderManager.OnOrderExpired   += _ => Trigger(expireMagnitude);
            }
        }

        public void Trigger(float magnitude)
        {
            currentMagnitude = magnitude;
            shakeUntil = Time.time + duration;
        }

        private void LateUpdate()
        {
            if (Time.time < shakeUntil)
            {
                float strength = (shakeUntil - Time.time) / duration * currentMagnitude;
                Vector2 offset = Random.insideUnitCircle * strength;
                transform.position = basePosition + new Vector3(offset.x, offset.y, 0);
            }
            else
            {
                transform.position = basePosition;
            }
        }

        // 카메라 위치가 외부에서 변경되면 base를 다시 잡아야 함
        public void ResetBase() => basePosition = transform.position;
    }
}
