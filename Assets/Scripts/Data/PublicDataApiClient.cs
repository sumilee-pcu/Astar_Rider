using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace DeliveryKing.Data
{
    /// <summary>
    /// 공공데이터 REST API 공용 HTTP 클라이언트.
    ///
    /// 특징:
    ///   - 비동기 (async/await, Unity 6 Awaitable)
    ///   - 메모리 캐시 — 같은 URL 재호출 시 네트워크 안 탐 (실습 중 호출 한도 절약)
    ///   - Newtonsoft.Json 으로 중첩 구조 파싱
    ///
    /// 공공데이터포털 표준 응답 wrapper(DataGoKrResponse&lt;T&gt;) 도 함께 제공.
    /// </summary>
    public static class PublicDataApiClient
    {
        private static readonly Dictionary<string, string> cache = new();

        /// <summary>GET 요청 → JSON 파싱.</summary>
        public static async Task<T> GetAsync<T>(string url, bool useCache = true)
        {
            if (useCache && cache.TryGetValue(url, out var cachedJson))
                return JsonConvert.DeserializeObject<T>(cachedJson);

            using var req = UnityWebRequest.Get(url);
            req.timeout = 15;

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[PublicDataApiClient] 호출 실패 ({req.responseCode}): {req.error}\nURL: {url}");
                return default;
            }

            string json = req.downloadHandler.text;
            if (useCache) cache[url] = json;

            try { return JsonConvert.DeserializeObject<T>(json); }
            catch (Exception ex)
            {
                Debug.LogError($"[PublicDataApiClient] JSON 파싱 실패: {ex.Message}\n응답: {json[..Mathf.Min(300, json.Length)]}");
                return default;
            }
        }

        /// <summary>캐시 초기화 (실시간 데이터 강제 갱신 시).</summary>
        public static void ClearCache() => cache.Clear();

        // =====================================================================
        // 공공데이터포털(data.go.kr) 표준 응답 wrapper
        // 대부분 API가 아래 형태를 따른다:
        //   { "response": { "header": {...}, "body": { "items": [...] } } }
        // =====================================================================

        public class DataGoKrResponse<T>
        {
            [JsonProperty("response")]
            public DataGoKrResponseBody<T> Response;
        }

        public class DataGoKrResponseBody<T>
        {
            public DataGoKrHeader Header;
            public DataGoKrBody<T> Body;
        }

        public class DataGoKrHeader
        {
            public string ResultCode;
            public string ResultMsg;
        }

        public class DataGoKrBody<T>
        {
            public DataGoKrItems<T> Items;
            public int NumOfRows;
            public int PageNo;
            public int TotalCount;
        }

        public class DataGoKrItems<T>
        {
            public List<T> Item;
        }
    }
}
