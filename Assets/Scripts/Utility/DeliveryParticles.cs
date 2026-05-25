using UnityEngine;
using DeliveryKing.Data;
using DeliveryKing.Utility;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// 배달 성공 시 고객 위치에 별 파티클을 뿌린다.
    /// Unity ParticleSystem 사용.
    /// </summary>
    public class DeliveryParticles : MonoBehaviour
    {
        [SerializeField] private OrderManager orderManager;

        private void Start()
        {
            if (orderManager != null)
                orderManager.OnOrderDelivered += o => Burst(o.DeliveryCustomer.transform.position,
                                                           SpriteFactory.Star(),
                                                           SpriteFactory.Colors.ScoreText);
        }

        private void Burst(Vector3 pos, Sprite sprite, Color color)
        {
            var go = new GameObject("DeliveryBurst");
            go.transform.position = pos + new Vector3(0, 0, -0.5f);

            var ps = go.AddComponent<ParticleSystem>();
            // AddComponent 직후 자동 재생되므로 설정 변경 전에 정지
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 0.5f;
            main.loop = false;
            main.startLifetime = 0.8f;
            main.startSpeed = 3f;
            main.startSize = 0.4f;
            main.startColor = color;
            main.maxParticles = 30;
            main.stopAction = ParticleSystemStopAction.Destroy;

            var emission = ps.emission;
            emission.SetBursts(new ParticleSystem.Burst[] {
                new ParticleSystem.Burst(0f, 18) });

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.2f;

            var velocityOverLifetime = ps.velocityOverLifetime;
            velocityOverLifetime.enabled = true;
            // x/y/z 모두 같은 MinMaxCurve 모드여야 함 (Unity 규칙)
            velocityOverLifetime.x = new ParticleSystem.MinMaxCurve(-0.8f, 0.8f);
            velocityOverLifetime.y = new ParticleSystem.MinMaxCurve(1f, 3f); // 위로
            velocityOverLifetime.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var sizeOverLifetime = ps.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            var curve = new AnimationCurve();
            curve.AddKey(0f, 1f);
            curve.AddKey(1f, 0.2f);
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

            // 텍스처 시트 모듈로 별 스프라이트 사용
            var tsa = ps.textureSheetAnimation;
            tsa.enabled = true;
            tsa.mode = ParticleSystemAnimationMode.Sprites;
            tsa.AddSprite(sprite);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.sortingOrder = 50;

            // 설정 완료 후 재생 시작
            ps.Play();
        }
    }
}
