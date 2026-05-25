using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using DeliveryKing.Core;
using DeliveryKing.Data.Services;
using DeliveryKing.Entities;
using DeliveryKing.Utility;

namespace DeliveryKing.Data
{
    /// <summary>
    /// 임의의 지역(위경도 + 반경)의 실제 음식점을 공공데이터 API로 받아 격자에 배치.
    /// 클래스명이 DomaDongLoader 인 이유: 파일명·meta GUID 호환성을 위해 유지 (실제로는 일반 RegionLoader).
    /// 사용 흐름:
    ///   1. autoStartOnPlay=false 로 두고 RegionPickerPanel 가 사용자 입력 받음
    ///   2. 패널이 BeginLoad(lat, lng, radius, name) 호출
    ///   3. API 응답 → 음식점 배치 → GameManager.StartGame() 호출 → 타이머 시작
    /// </summary>
    public class DomaDongLoader : MonoBehaviour
    {
        [Header("기본값 — 패널/Inspector에서 덮어쓰기 가능")]
        public double centerLat = 36.3157;
        public double centerLng = 127.378;
        public int radiusMeters = 1000;
        public string regionName = "대전 도마동";
        [SerializeField] private int maxRestaurants = 8;

        [Header("연결")]
        [SerializeField] private OrderManager orderManager;

        [Header("프리팹용 스프라이트 (Restaurant 외형)")]
        [SerializeField] private Sprite roofSprite;
        [SerializeField] private Sprite doorSprite;

        [Header("그리드 매핑")]
        [SerializeField] private int gridW = 32;
        [SerializeField] private int gridH = 24;
        [SerializeField] private int padding = 4;

        [Header("자동 시작 (true=Play 누르면 즉시 API, false=패널 입력 기다림)")]
        [SerializeField] private bool autoStartOnPlay = false;

        public bool IsLoading { get; private set; }
        public bool IsLoaded  { get; private set; }

        private async void Start()
        {
            if (autoStartOnPlay) await DoLoad();
        }

        /// <summary>RegionPickerPanel 이 사용자 선택 후 호출.</summary>
        public async void BeginLoad(double lat, double lng, int radius, string regionName)
        {
            if (IsLoading || IsLoaded) return;
            this.centerLat = lat;
            this.centerLng = lng;
            this.radiusMeters = radius;
            this.regionName = string.IsNullOrWhiteSpace(regionName) ? "사용자 지정" : regionName;
            await DoLoad();
        }

        private async Task DoLoad()
        {
            IsLoading = true;
            Debug.Log($"<color=#9CDCFE>[{regionName}] 상가정보 API 호출 — 중심 ({centerLat:F4}, {centerLng:F4}), 반경 {radiusMeters}m</color>");

            List<RestaurantApiService.StoreRecord> list = null;
            try
            {
                list = await RestaurantApiService.GetNearbyRestaurantsAsync(
                    centerLat, centerLng, radiusMeters, maxRestaurants * 6);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[{regionName}] API 호출 실패: {ex.Message}");
                IsLoading = false;
                return;
            }

            if (list == null || list.Count == 0)
            {
                Debug.LogWarning($"[{regionName}] 응답 비어있음 — 좌표·반경 확인 필요");
                IsLoading = false;
                return;
            }

            var ordered = list
                .Where(r => r.Latitude > 0 && r.Longitude > 0)
                .OrderBy(r => Haversine(r.Latitude, r.Longitude, centerLat, centerLng))
                .Take(maxRestaurants)
                .ToList();

            if (ordered.Count == 0) { Debug.LogWarning($"[{regionName}] 유효 좌표 없음"); IsLoading = false; return; }

            double minLat = ordered.Min(r => r.Latitude);
            double maxLat = ordered.Max(r => r.Latitude);
            double minLng = ordered.Min(r => r.Longitude);
            double maxLng = ordered.Max(r => r.Longitude);
            double latSpan = Mathf.Max(0.0005f, (float)(maxLat - minLat));
            double lngSpan = Mathf.Max(0.0005f, (float)(maxLng - minLng));

            ClearExistingRestaurants();

            var spawned = new List<Restaurant>();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"<color=#2A9D8F>[{regionName}] 🏪 실제 음식점 {ordered.Count}개 배치 (소상공인공단 API)</color>");
            int idx = 1;
            var usedCells = new HashSet<(int, int)>();
            foreach (var rec in ordered)
            {
                float gx = (float)((rec.Longitude - minLng) / lngSpan) * (gridW - 2 * padding) + padding;
                float gy = (float)((rec.Latitude - minLat) / latSpan) * (gridH - 2 * padding) + padding;

                // 격자 셀 중심에 스냅 — 라이더 도착 판정이 정확해짐
                int cellX = Mathf.FloorToInt(gx);
                int cellY = Mathf.FloorToInt(gy);
                // 같은 셀에 음식점이 겹치면 빈 인접 셀로 분산
                int tries = 0;
                while (usedCells.Contains((cellX, cellY)) && tries < 16)
                {
                    cellX = (cellX + (tries % 4 == 0 ? 1 : tries % 4 == 1 ? -1 : 0)) % gridW;
                    cellY = (cellY + (tries % 4 == 2 ? 1 : tries % 4 == 3 ? -1 : 0)) % gridH;
                    cellX = Mathf.Clamp(cellX, padding, gridW - padding - 1);
                    cellY = Mathf.Clamp(cellY, padding, gridH - padding - 1);
                    tries++;
                }
                usedCells.Add((cellX, cellY));
                var snappedPos = new Vector3(cellX + 0.5f, cellY + 0.5f, 0f);

                var r = SpawnRestaurant(rec.Name, rec.MediumCat, snappedPos);
                spawned.Add(r);
                sb.AppendLine($"  {idx,2}. <b>{rec.Name}</b> ({rec.MediumCat}) " +
                              $"@ {rec.AdminDong}  →  셀 ({cellX}, {cellY})  " +
                              $"<color=#888888>· {rec.RoadAddress}</color>");
                idx++;
            }
            Debug.Log(sb.ToString());

            if (orderManager != null)
            {
                var existingCustomers = FindObjectsByType<Customer>(FindObjectsSortMode.None).ToList();
                orderManager.SetEntities(spawned, existingCustomers);
                Debug.Log($"<color=#2A9D8F>[{regionName}] ✅ OrderManager 갱신 완료 — 주문 발생 시작</color>");
            }

            // 게임 타이머 시작 (Ready 상태였으면)
            var gm = GameManager.Instance;
            if (gm != null && gm.CurrentState == GameManager.State.Ready)
            {
                gm.StartGame();
                Debug.Log($"<color=#FFC107>[GameManager] ⏱ 게임 시작 — {gm.TotalDuration:F0}초 카운트다운</color>");
            }

            IsLoaded  = true;
            IsLoading = false;
        }

        private Restaurant SpawnRestaurant(string name, string cuisine, Vector3 pos)
        {
            var root = new GameObject($"API_{name}");
            root.transform.position = pos;

            var roofGO = new GameObject("Roof");
            roofGO.transform.SetParent(root.transform);
            roofGO.transform.localPosition = new Vector3(0, 0.5f, 0);
            var roofSr = roofGO.AddComponent<SpriteRenderer>();
            roofSr.sprite = roofSprite ?? SpriteFactory.Square();
            roofSr.sortingOrder = 6;

            var doorGO = new GameObject("Door");
            doorGO.transform.SetParent(root.transform);
            doorGO.transform.localPosition = new Vector3(0, -0.5f, 0);
            var doorSr = doorGO.AddComponent<SpriteRenderer>();
            doorSr.sprite = doorSprite ?? SpriteFactory.Square();
            doorSr.sortingOrder = 5;

            var rootSr = root.AddComponent<SpriteRenderer>();
            rootSr.sprite = roofSprite ?? SpriteFactory.Square();
            rootSr.enabled = false;

            var r = root.AddComponent<Restaurant>();
            float cookSec = (cuisine ?? "").Contains("치킨") ? 9f
                          : (cuisine ?? "").Contains("피자") ? 8f
                          : (cuisine ?? "").Contains("분식") ? 5f
                          : (cuisine ?? "").Contains("주점") ? 7f : 6f;
            r.Initialize(name, cuisine, cookSec);

            var tinter = root.AddComponent<MultiSpriteTinter>();
            tinter.Init(new[] { roofSr, doorSr });

            root.AddComponent<EntityPulse>();
            return r;
        }

        private void ClearExistingRestaurants()
        {
            var existing = FindObjectsByType<Restaurant>(FindObjectsSortMode.None);
            int removed = 0;
            foreach (var r in existing)
            {
                if (r.gameObject.name.StartsWith("API_")) continue;
                Destroy(r.gameObject);
                removed++;
            }
            if (removed > 0) Debug.Log($"[{regionName}] 기존 음식점 {removed}개 제거 (API 데이터로 교체)");
        }

        private static double Haversine(double lat1, double lng1, double lat2, double lng2)
        {
            const double R = 6371000;
            double dLat = (lat2 - lat1) * Mathf.Deg2Rad;
            double dLng = (lng2 - lng1) * Mathf.Deg2Rad;
            double a = Mathf.Sin((float)dLat / 2f) * Mathf.Sin((float)dLat / 2f) +
                       Mathf.Cos((float)lat1 * Mathf.Deg2Rad) * Mathf.Cos((float)lat2 * Mathf.Deg2Rad) *
                       Mathf.Sin((float)dLng / 2f) * Mathf.Sin((float)dLng / 2f);
            return R * 2 * Mathf.Atan2(Mathf.Sqrt((float)a), Mathf.Sqrt(1f - (float)a));
        }
    }
}
