using UnityEngine;
using DeliveryKing.Data;

namespace DeliveryKing.UI
{
    /// <summary>
    /// 게임 시작 시 모달 패널 — 사용자가 어느 지역에서 배달할지 선택.
    /// 프리셋 8개 + 직접 좌표 입력 + 시작 버튼.
    /// 선택 후 DomaDongLoader.BeginLoad() 호출 → API 로드 → 게임 시작.
    /// </summary>
    public class RegionPickerPanel : MonoBehaviour
    {
        [SerializeField] private DomaDongLoader loader;

        private bool dismissed = false;
        private string customLat    = "36.3157";
        private string customLng    = "127.378";
        private string customRadius = "1000";
        private string customName   = "내 동네";

        // 한국 주요 지역 프리셋 — 학생들이 친숙한 동네 중심으로
        private static readonly (string name, double lat, double lng, int radius)[] Presets = {
            ("🍴  대전 도마동",     36.3157, 127.378,  1000),
            ("🏢  대전 둔산동",     36.3504, 127.3845, 1000),
            ("♨️  대전 유성온천",   36.3559, 127.3414, 1200),
            ("🛍   대전 갤러리아",  36.3517, 127.3792,  800),
            ("🚇  서울 강남역",     37.4979, 127.0276, 1000),
            ("🎓  서울 홍대입구",   37.5572, 126.9254, 1000),
            ("🏬  부산 서면",       35.1577, 129.0590, 1200),
            ("🌃  대구 동성로",     35.8693, 128.5957, 1000),
        };

        private GUIStyle titleStyle, headerStyle, hintStyle, labelStyle, buttonStyle, presetStyle, startStyle;
        private Texture2D bgDark, bgPanel, bgPrimary, bgRow;
        private bool stylesReady = false;

        private void Awake()
        {
            bgDark    = MakeTex(new Color(0f, 0f, 0f, 0.78f));
            bgPanel   = MakeTex(new Color(0.10f, 0.13f, 0.20f, 0.99f));
            bgPrimary = MakeTex(new Color(0.95f, 0.30f, 0.20f));
            bgRow     = MakeTex(new Color(1f, 1f, 1f, 0.05f));
        }

        private void EnsureStyles()
        {
            if (stylesReady) return;
            titleStyle = new GUIStyle(GUI.skin.label) {
                fontSize = 26, fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white } };
            headerStyle = new GUIStyle(GUI.skin.label) {
                fontSize = 15, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.95f, 0.85f, 0.40f) } };
            hintStyle = new GUIStyle(GUI.skin.label) {
                fontSize = 12, normal = { textColor = new Color(0.7f, 0.75f, 0.85f) } };
            labelStyle = new GUIStyle(GUI.skin.label) {
                fontSize = 13, normal = { textColor = Color.white } };
            presetStyle = new GUIStyle(GUI.skin.button) {
                fontSize = 14, fontStyle = FontStyle.Bold,
                normal = { background = bgRow, textColor = Color.white },
                hover  = { background = bgPrimary, textColor = Color.white },
                padding = new RectOffset(14, 14, 10, 10),
                alignment = TextAnchor.MiddleLeft };
            startStyle = new GUIStyle(GUI.skin.button) {
                fontSize = 17, fontStyle = FontStyle.Bold,
                normal = { background = bgPrimary, textColor = Color.white },
                hover  = { background = bgPrimary, textColor = Color.white },
                padding = new RectOffset(20, 20, 12, 12) };
            buttonStyle = startStyle;
            stylesReady = true;
        }

        private void OnGUI()
        {
            if (dismissed) return;
            if (loader == null) { dismissed = true; return; }
            if (loader.IsLoaded) { dismissed = true; return; }

            EnsureStyles();

            // 배경 (전체화면 dim)
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), bgDark);

            float pw = 640, ph = 620;
            float px = (Screen.width - pw) * 0.5f;
            float py = (Screen.height - ph) * 0.5f;

            // 패널
            GUI.DrawTexture(new Rect(px, py, pw, ph), bgPanel);
            GUI.DrawTexture(new Rect(px, py, pw, 6), bgPrimary); // 상단 코랄 띠

            if (loader.IsLoading)
            {
                DrawLoadingState(px, py, pw, ph);
                return;
            }

            DrawPicker(px, py, pw, ph);
        }

        private void DrawLoadingState(float px, float py, float pw, float ph)
        {
            string msg = $"⏳  {loader.regionName} 음식점 데이터 받는 중...";
            GUI.Label(new Rect(px, py + ph * 0.45f, pw, 40), msg,
                      new GUIStyle(titleStyle) { fontSize = 20 });
            GUI.Label(new Rect(px, py + ph * 0.55f, pw, 24),
                      "공공데이터포털 → 소상공인공단 상가정보 API 호출 중",
                      new GUIStyle(hintStyle) { alignment = TextAnchor.MiddleCenter });
        }

        private void DrawPicker(float px, float py, float pw, float ph)
        {
            // 타이틀
            GUI.Label(new Rect(px, py + 30, pw, 40),
                      "🛵  배달왕 — 어디서 배달할까요?", titleStyle);
            GUI.Label(new Rect(px, py + 70, pw, 22),
                      "지역을 선택하면 그 반경의 진짜 음식점이 격자에 자동 배치됩니다",
                      new GUIStyle(hintStyle) { alignment = TextAnchor.MiddleCenter });

            // 프리셋 헤더
            GUI.Label(new Rect(px + 30, py + 110, pw, 22), "★  빠른 시작 — 8개 지역", headerStyle);

            // 프리셋 버튼 4행 × 2열
            const float btnW = 280, btnH = 46;
            for (int i = 0; i < Presets.Length; i++)
            {
                int row = i / 2, col = i % 2;
                float bx = px + 30 + col * (btnW + 10);
                float by = py + 138 + row * (btnH + 8);
                if (GUI.Button(new Rect(bx, by, btnW, btnH), Presets[i].name, presetStyle))
                    StartRegion(Presets[i].lat, Presets[i].lng, Presets[i].radius,
                                Presets[i].name.Substring(Presets[i].name.IndexOf(' ') + 1));
            }

            // 구분선
            float divY = py + 138 + 4 * (btnH + 8) + 12;
            GUI.DrawTexture(new Rect(px + 30, divY, pw - 60, 1), bgRow);

            // 직접 입력 헤더
            GUI.Label(new Rect(px + 30, divY + 16, pw, 22),
                      "🌐  직접 입력 — 카카오맵 우클릭 → '여기 좌표 보기'", headerStyle);

            // 입력 필드들
            float fy = divY + 50;
            GUI.Label(new Rect(px + 30,  fy, 60, 24), "위도", labelStyle);
            customLat    = GUI.TextField(new Rect(px + 80,  fy, 130, 24), customLat);
            GUI.Label(new Rect(px + 230, fy, 60, 24), "경도", labelStyle);
            customLng    = GUI.TextField(new Rect(px + 280, fy, 130, 24), customLng);
            GUI.Label(new Rect(px + 430, fy, 60, 24), "반경", labelStyle);
            customRadius = GUI.TextField(new Rect(px + 480, fy, 80,  24), customRadius);
            GUI.Label(new Rect(px + 565, fy, 20, 24), "m", labelStyle);

            float fy2 = fy + 34;
            GUI.Label(new Rect(px + 30,  fy2, 60, 24), "지역명", labelStyle);
            customName   = GUI.TextField(new Rect(px + 80,  fy2, 330, 24), customName);

            // 시작 버튼
            float by2 = py + ph - 70;
            if (GUI.Button(new Rect(px + (pw - 220) * 0.5f, by2, 220, 50),
                           "🚀  내 좌표로 시작", startStyle))
            {
                if (double.TryParse(customLat, out var lat) &&
                    double.TryParse(customLng, out var lng) &&
                    int.TryParse(customRadius, out var rad))
                {
                    StartRegion(lat, lng, rad,
                                string.IsNullOrWhiteSpace(customName) ? "사용자 지정" : customName);
                }
                else
                {
                    Debug.LogWarning("[RegionPicker] 위도/경도/반경 숫자 형식 확인");
                }
            }
        }

        private void StartRegion(double lat, double lng, int radius, string name)
        {
            Debug.Log($"<color=#FFC107>[RegionPicker] 선택: {name} ({lat:F4}, {lng:F4}, {radius}m)</color>");
            loader.BeginLoad(lat, lng, radius, name);
        }

        private static Texture2D MakeTex(Color c)
        {
            var t = new Texture2D(1, 1);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}
