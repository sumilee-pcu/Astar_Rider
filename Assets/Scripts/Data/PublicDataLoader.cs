using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DeliveryKing.Data
{
    /// <summary>
    /// StreamingAssets/PublicData/ 아래의 공공데이터 JSON을 로드한다.
    /// 실제 API 호출 대신 미리 받아둔 스냅샷을 쓰면 오프라인에서도 동작.
    /// </summary>
    public static class PublicDataLoader
    {
        [System.Serializable]
        public class RestaurantRecord
        {
            public string name;
            public string cuisine;
            public float lat;
            public float lng;
        }

        [System.Serializable]
        public class RestaurantDataset
        {
            public string source;        // 예: "소상공인시장진흥공단 상가정보"
            public string region;        // 예: "대전광역시 서구"
            public RestaurantRecord[] items;
        }

        public static RestaurantDataset LoadRestaurants(string fileName = "restaurants_daejeon.json")
        {
            string path = Path.Combine(Application.streamingAssetsPath, "PublicData", fileName);
            if (!File.Exists(path))
            {
                Debug.LogWarning($"[PublicDataLoader] 파일 없음: {path}");
                return null;
            }
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<RestaurantDataset>(json);
        }
    }
}
