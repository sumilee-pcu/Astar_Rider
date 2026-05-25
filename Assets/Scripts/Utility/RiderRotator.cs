using UnityEngine;
using DeliveryKing.Entities;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// 라이더가 진행 방향을 바라보도록 회전 + 좌향 시 수평 미러링.
    /// 스쿠터 스프라이트는 '오른쪽'을 정면으로 그려져 있으므로,
    /// 왼쪽으로 갈 때는 180° 회전(거꾸로 뒤집힘) 대신 flipX 로 처리한다.
    /// </summary>
    [RequireComponent(typeof(DeliveryRider))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class RiderRotator : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 720f; // deg/sec

        private SpriteRenderer sr;
        private Vector3 lastPosition;
        private float targetAngle;

        private void Awake() => sr = GetComponent<SpriteRenderer>();
        private void Start() => lastPosition = transform.position;

        [SerializeField] private float maxTiltDegrees = 25f; // 수직 이동 시 90° 눕지 않게

        private void Update()
        {
            Vector3 delta = transform.position - lastPosition;
            if (delta.sqrMagnitude > 0.0001f)
            {
                float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
                if (angle > 90f || angle < -90f)
                {
                    // 좌측 향함 → 수평 미러링 + 보각
                    sr.flipX = true;
                    targetAngle = 180f - angle;
                    while (targetAngle > 180f)  targetAngle -= 360f;
                    while (targetAngle < -180f) targetAngle += 360f;
                }
                else
                {
                    sr.flipX = false;
                    targetAngle = angle;
                }
                // 수직 이동(90°/-90°) 시 스쿠터가 옆으로 눕지 않도록 살짝 기울이기만
                targetAngle = Mathf.Clamp(targetAngle, -maxTiltDegrees, maxTiltDegrees);
                lastPosition = transform.position;
            }

            float currentZ = transform.eulerAngles.z;
            float newZ = Mathf.MoveTowardsAngle(currentZ, targetAngle, rotationSpeed * Time.deltaTime);
            transform.eulerAngles = new Vector3(0, 0, newZ);
        }
    }
}
