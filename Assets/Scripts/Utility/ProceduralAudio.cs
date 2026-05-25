using UnityEngine;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// 외부 사운드 파일 없이 사인파 합성으로 AudioClip을 만든다.
    /// 짧은 효과음용. 학생이 진짜 SFX 가져오기 전까지의 임시 사운드.
    /// </summary>
    public static class ProceduralAudio
    {
        public const int SampleRate = 44100;

        /// <summary>단일 톤 비프 (정현파 + 지수 감쇠).</summary>
        public static AudioClip Beep(float frequencyHz, float durationSec, float volume = 0.35f,
                                     float decayRate = 4f)
        {
            int samples = (int)(SampleRate * durationSec);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * decayRate);
                data[i] = Mathf.Sin(2f * Mathf.PI * frequencyHz * t) * volume * env;
            }
            return MakeClip(data, "Beep");
        }

        /// <summary>두 톤을 빠르게 연속 — 픽업 신호 같은 "딩-동" 효과.</summary>
        public static AudioClip Chime(float f1, float f2, float durationSec, float volume = 0.35f)
        {
            int samples = (int)(SampleRate * durationSec);
            int half = samples / 2;
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 4f);
                float f = i < half ? f1 : f2;
                data[i] = Mathf.Sin(2f * Mathf.PI * f * t) * volume * env;
            }
            return MakeClip(data, "Chime");
        }

        /// <summary>화음(여러 주파수 동시) — 성공·승리 사운드.</summary>
        public static AudioClip Chord(float[] frequencies, float durationSec, float volume = 0.25f)
        {
            int samples = (int)(SampleRate * durationSec);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 2.5f);
                float sum = 0f;
                foreach (var f in frequencies)
                    sum += Mathf.Sin(2f * Mathf.PI * f * t);
                data[i] = (sum / frequencies.Length) * volume * env;
            }
            return MakeClip(data, "Chord");
        }

        /// <summary>저주파 + 노이즈 — 실패·만료 부저.</summary>
        public static AudioClip Buzzer(float frequencyHz, float durationSec, float volume = 0.35f)
        {
            int samples = (int)(SampleRate * durationSec);
            var data = new float[samples];
            var rng = new System.Random(42);
            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 3f);
                float noise = ((float)rng.NextDouble() - 0.5f) * 0.3f;
                data[i] = (Mathf.Sin(2f * Mathf.PI * frequencyHz * t) + noise) * volume * env;
            }
            return MakeClip(data, "Buzzer");
        }

        private static AudioClip MakeClip(float[] data, string name)
        {
            var clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
