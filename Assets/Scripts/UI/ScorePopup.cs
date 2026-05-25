using UnityEngine;
using DeliveryKing.Core;
using DeliveryKing.Data;
using DeliveryKing.Utility;

namespace DeliveryKing.UI
{
    /// <summary>
    /// 배달 성공/만료 시 점수가 위로 떠오르며 사라지는 텍스트.
    /// TextMesh(레거시 3D Text) 사용 — TMP 셋업 불필요.
    /// </summary>
    public class ScorePopup : MonoBehaviour
    {
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private float lifetime = 1.4f;
        [SerializeField] private float floatSpeed = 1.5f;

        private void Start()
        {
            if (orderManager != null)
            {
                orderManager.OnOrderDelivered += o => Spawn(o.DeliveryCustomer.transform.position,
                                                            $"+{o.RewardScore}", SpriteFactory.Colors.ScoreText);
                orderManager.OnOrderExpired   += o => Spawn(o.DeliveryCustomer.transform.position,
                                                            "만료!", SpriteFactory.Colors.PenaltyText);
            }
        }

        private static Font defaultFont;

        private void Spawn(Vector3 worldPos, string text, Color color)
        {
            var go = new GameObject($"Popup_{text}");
            go.transform.position = worldPos + new Vector3(0, 0.5f, -1f);
            var tm = go.AddComponent<TextMesh>();

            // Unity 6의 내장 레거시 폰트 (Arial 대체). TextMesh는 폰트 + 머티리얼 둘 다 필요.
            if (defaultFont == null)
                defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")
                              ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            tm.font = defaultFont;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = defaultFont.material;
            mr.sortingOrder = 100;

            tm.text = text;
            tm.fontSize = 120;
            tm.characterSize = 0.04f;
            tm.color = color;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;

            var anim = go.AddComponent<PopupAnimator>();
            anim.Init(lifetime, floatSpeed, color);
        }

        // 내부 클래스 — 떠오르며 페이드아웃
        private class PopupAnimator : MonoBehaviour
        {
            float life, speed, t;
            TextMesh tm;
            Color baseColor;

            public void Init(float life, float speed, Color c)
            {
                this.life = life; this.speed = speed; baseColor = c;
                tm = GetComponent<TextMesh>();
            }

            private void Update()
            {
                t += Time.deltaTime;
                transform.position += Vector3.up * speed * Time.deltaTime;
                float a = 1f - (t / life);
                if (tm != null) tm.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
                if (t >= life) Destroy(gameObject);
            }
        }
    }
}
