using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace DeliveryKing.Data.Services
{
    /// <summary>
    /// 기상청 단기예보 조회 API.
    /// 격자 좌표(nx, ny) 기준 1시간 단위 예보 — 비/눈/기온/풍속.
    ///
    /// 게임 활용:
    ///   - PTY (강수형태) 1·2·4 → 라이더 속도 -30%
    ///   - SKY 4(흐림) → 주문 발생 확률 +20%
    ///
    /// 문서: https://www.data.go.kr/data/15084084/openapi.do
    /// </summary>
    public static class WeatherApiService
    {
        private const string BASE_URL =
            "http://apis.data.go.kr/1360000/VilageFcstInfoService_2.0/getVilageFcst";

        /// <summary>
        /// nx,ny 격자 좌표의 단기예보 조회.
        /// 대전 둔산동: nx=67, ny=100 (예시).
        /// </summary>
        public static async Task<List<ForecastItem>> GetVilageForecastAsync(int nx, int ny)
        {
            var key = PublicDataConfig.Load().DataGoKr_ServiceKey;
            if (string.IsNullOrEmpty(key))
            {
                Debug.LogWarning("[WeatherApiService] DataGoKr_ServiceKey 없음");
                return new List<ForecastItem>();
            }

            // 기상청 단기예보는 발표시각이 정해져있다: 02,05,08,11,14,17,20,23시
            var now = DateTime.Now;
            var baseDateTime = GetLatestBaseTime(now);
            string baseDate = baseDateTime.ToString("yyyyMMdd");
            string baseTime = baseDateTime.ToString("HHmm");

            string url = $"{BASE_URL}" +
                         $"?serviceKey={key}" +
                         $"&numOfRows=100" +
                         $"&pageNo=1" +
                         $"&dataType=JSON" +
                         $"&base_date={baseDate}" +
                         $"&base_time={baseTime}" +
                         $"&nx={nx}" +
                         $"&ny={ny}";

            var resp = await PublicDataApiClient
                .GetAsync<PublicDataApiClient.DataGoKrResponse<ForecastItem>>(url);

            return resp?.Response?.Body?.Items?.Item ?? new List<ForecastItem>();
        }

        private static DateTime GetLatestBaseTime(DateTime now)
        {
            int[] bases = { 2, 5, 8, 11, 14, 17, 20, 23 };
            for (int i = bases.Length - 1; i >= 0; i--)
            {
                // 발표 후 10분 지나야 데이터 조회 가능
                if (now.Hour > bases[i] || (now.Hour == bases[i] && now.Minute >= 10))
                    return new DateTime(now.Year, now.Month, now.Day, bases[i], 0, 0);
            }
            // 새벽 → 전날 23시 데이터
            return new DateTime(now.Year, now.Month, now.Day, 23, 0, 0).AddDays(-1);
        }

        /// <summary>한 시점의 한 가지 예보 항목 (PTY, SKY, T1H 등).</summary>
        public class ForecastItem
        {
            public string BaseDate;
            public string BaseTime;
            /// <summary>카테고리: PTY(강수형태), SKY(하늘상태), T1H(기온), RN1(1시간강수량) 등.</summary>
            public string Category;
            public string FcstDate;
            public string FcstTime;
            public string FcstValue;
            public int Nx;
            public int Ny;
        }
    }
}
