using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace DeliveryKing.Data.Services
{
    /// <summary>
    /// 소상공인시장진흥공단 상가(상권)정보 API.
    /// 반경 내 음식점 좌표·업종을 받아온다.
    ///
    /// 응답 구조 (확인된 실제 형태):
    /// { "header": {...}, "body": { "items": [...], "totalCount": N } }
    /// — 표준 공공데이터 wrapper(`response.body.items.item`)와 다름.
    ///
    /// 문서: https://www.data.go.kr/data/15083033/openapi.do
    /// </summary>
    public static class RestaurantApiService
    {
        private const string BASE_URL =
            "https://apis.data.go.kr/B553077/api/open/sdsc2/storeListInRadius";

        /// <summary>
        /// 위경도 좌표 반경 내 음식점 조회.
        /// indsLclsCd=I2 → 음식 업종 대분류.
        /// </summary>
        public static async Task<List<StoreRecord>> GetNearbyRestaurantsAsync(
            double lat, double lng, int radiusMeters = 1000, int numOfRows = 100)
        {
            var key = PublicDataConfig.Load().DataGoKr_ServiceKey;
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogWarning("[RestaurantApiService] DataGoKr_ServiceKey 없음");
                return new List<StoreRecord>();
            }

            string url = $"{BASE_URL}" +
                         $"?serviceKey={key}" +
                         $"&radius={radiusMeters}" +
                         $"&cx={lng}" +
                         $"&cy={lat}" +
                         $"&indsLclsCd=I2" +
                         $"&numOfRows={numOfRows}" +
                         $"&pageNo=1" +
                         $"&type=json";

            var resp = await PublicDataApiClient.GetAsync<StoreApiResponse>(url);
            if (resp?.Header?.ResultCode != null && resp.Header.ResultCode != "00")
            {
                Debug.LogError($"[RestaurantApiService] API 에러: {resp.Header.ResultCode} - {resp.Header.ResultMsg}");
                return new List<StoreRecord>();
            }
            int total = resp?.Body?.TotalCount ?? 0;
            int got   = resp?.Body?.Items?.Count ?? 0;
            Debug.Log($"[RestaurantApiService] 응답 OK — totalCount={total}, 받은={got}");
            return resp?.Body?.Items ?? new List<StoreRecord>();
        }

        // ===== 응답 모델 (상가정보 API 전용) =====
        public class StoreApiResponse
        {
            [JsonProperty("header")] public StoreApiHeader Header;
            [JsonProperty("body")]   public StoreApiBody Body;
        }

        public class StoreApiHeader
        {
            [JsonProperty("resultCode")] public string ResultCode;
            [JsonProperty("resultMsg")]  public string ResultMsg;
            [JsonProperty("description")] public string Description;
        }

        public class StoreApiBody
        {
            [JsonProperty("items")]      public List<StoreRecord> Items;
            [JsonProperty("totalCount")] public int TotalCount;
            [JsonProperty("pageNo")]     public int PageNo;
            [JsonProperty("numOfRows")]  public int NumOfRows;
        }

        /// <summary>
        /// 상가 한 건. 상가정보 API 주요 필드만 매핑.
        /// 전체 필드는 API 명세서(header.columns) 참고.
        /// </summary>
        public class StoreRecord
        {
            [JsonProperty("bizesId")]      public string Id;
            [JsonProperty("bizesNm")]      public string Name;        // 상호명
            [JsonProperty("indsLclsNm")]   public string LargeCat;    // 대분류 (음식)
            [JsonProperty("indsMclsNm")]   public string MediumCat;   // 중분류 (예: 한식, 주점, 분식)
            [JsonProperty("indsSclsNm")]   public string SmallCat;    // 소분류
            [JsonProperty("rdnmAdr")]      public string RoadAddress; // 도로명주소
            [JsonProperty("lnoAdr")]       public string LotAddress;  // 지번주소
            [JsonProperty("lon")]          public double Longitude;
            [JsonProperty("lat")]          public double Latitude;
            [JsonProperty("ctprvnNm")]     public string Province;    // 시도
            [JsonProperty("signguNm")]     public string Sigungu;     // 시군구
            [JsonProperty("adongNm")]      public string AdminDong;   // 행정동 (예: 도마1동)
        }
    }
}
