using System;
using System.IO;
using UnityEngine;

namespace DeliveryKing.Data
{
    /// <summary>
    /// StreamingAssets/api_keys.json 에서 공공데이터 API 키를 로드한다.
    ///
    /// 보안 원칙:
    ///   - 키 파일은 .gitignore 처리되어 절대 커밋되지 않음
    ///   - 학생 각자 발급받아 본인 PC에만 보관
    ///   - 빌드 배포 시에는 키를 서버에서 받아오는 구조로 교체 권장
    /// </summary>
    public static class PublicDataConfig
    {
        [Serializable]
        public class ApiKeys
        {
            /// <summary>data.go.kr 에서 발급받는 통합 인증키 (Decoding 키 사용).</summary>
            public string DataGoKr_ServiceKey;

            /// <summary>vworld.kr 인증키 (도로망·지도).</summary>
            public string VWorld_ApiKey;

            /// <summary>SGIS 통계청 발급 키 (선택).</summary>
            public string SGIS_ConsumerKey;
            public string SGIS_ConsumerSecret;
        }

        private static ApiKeys cached;

        public static ApiKeys Load()
        {
            if (cached != null) return cached;

            string path = Path.Combine(Application.streamingAssetsPath, "api_keys.json");
            if (!File.Exists(path))
            {
                Debug.LogError(
                    "[PublicDataConfig] api_keys.json 이 없습니다.\n" +
                    "→ Assets/StreamingAssets/api_keys.template.json 을 복사해\n" +
                    "   api_keys.json 으로 이름 바꾸고 본인 키를 입력하세요.\n" +
                    "→ 발급 방법은 프로젝트 루트의 API_KEYS.md 참고.");
                return new ApiKeys();
            }

            try
            {
                cached = JsonUtility.FromJson<ApiKeys>(File.ReadAllText(path));
                return cached;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[PublicDataConfig] api_keys.json 파싱 실패: {ex.Message}");
                return new ApiKeys();
            }
        }

        /// <summary>편집기에서 키 파일을 다시 읽고 싶을 때 호출.</summary>
        public static void Reload() => cached = null;
    }
}
