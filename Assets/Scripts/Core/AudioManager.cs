using UnityEngine;
using DeliveryKing.Data;
using DeliveryKing.Utility;

namespace DeliveryKing.Core
{
    /// <summary>
    /// 게임 이벤트에 따라 절차적 SFX를 재생한다.
    /// OrderManager·GameManager 이벤트를 구독해서 자동 동작.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private float masterVolume = 0.5f;
        [SerializeField] private OrderManager orderManager;

        private AudioSource src;
        private AudioClip clipOrderSpawn, clipPickup, clipDeliver, clipExpire, clipGameEnd;

        private void Awake()
        {
            src = GetComponent<AudioSource>();
            src.playOnAwake = false;
            src.volume = masterVolume;

            // 절차적 클립 미리 생성 (실행 중 알로케이션 회피)
            clipOrderSpawn = ProceduralAudio.Beep(660f, 0.12f, 0.25f);
            clipPickup     = ProceduralAudio.Chime(523f, 784f, 0.25f);        // C5 → G5
            clipDeliver    = ProceduralAudio.Chord(new[] {523f, 659f, 784f}, 0.55f); // C major
            clipExpire     = ProceduralAudio.Buzzer(180f, 0.35f);
            clipGameEnd    = ProceduralAudio.Chord(new[] {392f, 494f, 587f, 784f}, 1.2f, 0.22f);
        }

        private void Start()
        {
            if (orderManager != null)
            {
                orderManager.OnOrderSpawned   += _ => Play(clipOrderSpawn);
                orderManager.OnOrderDelivered += _ => Play(clipDeliver);
                orderManager.OnOrderExpired   += _ => Play(clipExpire);
            }
            var gm = GameManager.Instance;
            if (gm != null) gm.OnGameEnded += () => Play(clipGameEnd);
        }

        public void PlayPickup() => Play(clipPickup);

        private void Play(AudioClip clip)
        {
            if (clip != null) src.PlayOneShot(clip, masterVolume);
        }
    }
}
