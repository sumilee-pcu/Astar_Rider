using UnityEngine;

namespace DeliveryKing.Utility
{
    /// <summary>
    /// 외부 에셋 없이 런타임에 게임용 스프라이트를 절차적으로 생성한다.
    /// 모든 스프라이트는 64x64 (도로타일만 32x32), PPU=64로 1 unit = 1 grid cell.
    /// 학생이 진짜 에셋을 가져오기 전까지의 '진짜 게임 같은' 임시 그래픽.
    /// </summary>
    public static class SpriteFactory
    {
        private static Sprite cachedSquare, cachedCircle;
        private static Sprite cachedMotorcycle, cachedFoodShop, cachedPerson;
        private static Sprite cachedRoadTile, cachedHeart, cachedStar;

        // ====== 기본 도형 ======
        public static Sprite Square()
        {
            if (cachedSquare != null) return cachedSquare;
            var px = NewCanvas(32);
            FillRect(px, 32, 0, 0, 31, 31, Color.white);
            cachedSquare = MakeSprite(px, 32, "DK_Square", 32);
            return cachedSquare;
        }

        public static Sprite Circle()
        {
            if (cachedCircle != null) return cachedCircle;
            var px = NewCanvas(64);
            FillCircle(px, 64, 32, 32, 30, Color.white);
            cachedCircle = MakeSprite(px, 64, "DK_Circle", 64);
            return cachedCircle;
        }

        // ====== 게임 엔티티 ======

        /// <summary>탑다운 오토바이 — 본체 + 방향 화살표 + 헤드라이트.</summary>
        public static Sprite Motorcycle()
        {
            if (cachedMotorcycle != null) return cachedMotorcycle;
            const int N = 64;
            var px = NewCanvas(N);

            // 그림자
            FillCircle(px, N, 32, 30, 26, new Color(0, 0, 0, 0.25f));

            // 본체 — 둥근 사각형 느낌
            FillCircle(px, N, 32, 32, 22, Color.white);
            FillRect(px, N, 10, 22, 54, 42, Color.white);

            // 가운데 띠 (디테일)
            FillRect(px, N, 10, 30, 54, 34, new Color(0.85f, 0.30f, 0.20f));

            // 방향 화살표 (앞 = 오른쪽) — 삼각형
            FillTriangle(px, N,
                new Vector2Int(58, 32), new Vector2Int(46, 22), new Vector2Int(46, 42),
                new Color(0.15f, 0.15f, 0.2f));

            // 헤드라이트
            FillCircle(px, N, 50, 32, 3, new Color(1f, 1f, 0.6f));

            // 뒤쪽 라이트
            FillCircle(px, N, 14, 32, 2, new Color(0.9f, 0.2f, 0.2f));

            cachedMotorcycle = MakeSprite(px, N, "DK_Motorcycle", 64);
            return cachedMotorcycle;
        }

        /// <summary>음식점 건물 — 사각 건물 + 지붕 + 창문 + 간판.</summary>
        public static Sprite FoodShop()
        {
            if (cachedFoodShop != null) return cachedFoodShop;
            const int N = 64;
            var px = NewCanvas(N);

            // 그림자
            FillRect(px, N, 6, 4, 60, 12, new Color(0, 0, 0, 0.2f));

            // 본체 (사각 건물)
            FillRect(px, N, 6, 8, 58, 52, Color.white);

            // 지붕 (사다리꼴 흉내 — 위쪽이 더 좁은 사각)
            FillRect(px, N, 4, 50, 60, 58, new Color(0.85f, 0.85f, 0.85f));
            FillTriangle(px, N,
                new Vector2Int(4, 58), new Vector2Int(60, 58), new Vector2Int(32, 62),
                new Color(0.85f, 0.85f, 0.85f));

            // 창문 (2x2)
            DrawWindow(px, N, 12, 30, 20, 42);
            DrawWindow(px, N, 26, 30, 34, 42);
            DrawWindow(px, N, 40, 30, 48, 42);

            // 출입문
            FillRect(px, N, 26, 8, 38, 24, new Color(0.3f, 0.2f, 0.1f));
            FillCircle(px, N, 36, 16, 1, new Color(1f, 0.85f, 0.2f)); // 손잡이

            // 간판 (지붕 아래)
            FillRect(px, N, 14, 44, 50, 50, new Color(0.95f, 0.55f, 0.27f));

            cachedFoodShop = MakeSprite(px, N, "DK_FoodShop", 64);
            return cachedFoodShop;
        }

        /// <summary>고객(사람) — 머리 + 몸통.</summary>
        public static Sprite Person()
        {
            if (cachedPerson != null) return cachedPerson;
            const int N = 64;
            var px = NewCanvas(N);

            // 그림자
            FillCircle(px, N, 32, 12, 18, new Color(0, 0, 0, 0.25f));

            // 몸통 (사다리꼴 느낌 — 위 좁고 아래 넓음)
            FillTriangle(px, N,
                new Vector2Int(20, 8), new Vector2Int(44, 8), new Vector2Int(32, 36),
                Color.white);
            FillRect(px, N, 22, 8, 42, 28, Color.white);

            // 머리 (원)
            FillCircle(px, N, 32, 44, 11, Color.white);

            // 눈
            FillCircle(px, N, 28, 46, 1, new Color(0.15f, 0.15f, 0.2f));
            FillCircle(px, N, 36, 46, 1, new Color(0.15f, 0.15f, 0.2f));

            cachedPerson = MakeSprite(px, N, "DK_Person", 64);
            return cachedPerson;
        }

        /// <summary>배경 아스팔트 타일 (16x16) — 픽셀아트 톤으로 미세한 노이즈 + 살짝 어두운 경계.</summary>
        public static Sprite RoadTile()
        {
            if (cachedRoadTile != null) return cachedRoadTile;
            const int N = 16;
            var px = NewCanvas(N);
            var baseCol = new Color(0.28f, 0.30f, 0.34f); // 아스팔트 그레이
            var noise1  = new Color(0.32f, 0.34f, 0.38f); // 밝은 점
            var noise2  = new Color(0.24f, 0.26f, 0.30f); // 어두운 점
            var edge    = new Color(0.20f, 0.22f, 0.26f); // 경계선

            var rng = new System.Random(7);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int r = rng.Next(100);
                    px[y * N + x] = r < 10 ? noise1 : r < 18 ? noise2 : baseCol;
                }
            // 미세한 경계 (오른쪽·위쪽 1px)
            for (int i = 0; i < N; i++)
            {
                px[(N - 1) * N + i] = edge; // top
                px[i * N + (N - 1)] = edge; // right
            }
            cachedRoadTile = MakeSprite(px, N, "DK_Asphalt", 16);
            return cachedRoadTile;
        }

        /// <summary>차선 표시 — 노란 점선 (가로방향).</summary>
        public static Sprite LaneMarkingH()
        {
            const int N = 16;
            var px = NewCanvas(N);
            // 가운데 행에 노란 점선 (절반만 채움)
            var line = new Color(1f, 0.85f, 0.20f);
            for (int x = 2; x <= 9; x++)
            {
                px[(N/2) * N + x] = line;
                px[(N/2 - 1) * N + x] = line;
            }
            return MakeSprite(px, N, "DK_LaneH", 16);
        }

        /// <summary>하트 — 배달 성공 파티클용.</summary>
        public static Sprite Heart()
        {
            if (cachedHeart != null) return cachedHeart;
            const int N = 32;
            var px = NewCanvas(N);
            var col = new Color(0.95f, 0.30f, 0.45f);
            // 두 개의 원 + 삼각형
            FillCircle(px, N, 10, 20, 6, col);
            FillCircle(px, N, 22, 20, 6, col);
            FillTriangle(px, N,
                new Vector2Int(3, 18), new Vector2Int(29, 18), new Vector2Int(16, 3), col);
            cachedHeart = MakeSprite(px, N, "DK_Heart", 32);
            return cachedHeart;
        }

        /// <summary>별 — 점수 획득 파티클용.</summary>
        public static Sprite Star()
        {
            if (cachedStar != null) return cachedStar;
            const int N = 32;
            var px = NewCanvas(N);
            var col = new Color(1f, 0.85f, 0.15f);
            // 단순화: 두 개 겹친 삼각형
            FillTriangle(px, N,
                new Vector2Int(16, 2), new Vector2Int(4, 22), new Vector2Int(28, 22), col);
            FillTriangle(px, N,
                new Vector2Int(16, 30), new Vector2Int(4, 12), new Vector2Int(28, 12), col);
            cachedStar = MakeSprite(px, N, "DK_Star", 32);
            return cachedStar;
        }

        // ====== 도메인 컬러 팔레트 ======
        public static class Colors
        {
            public static readonly Color Rider             = new(0.95f, 0.30f, 0.20f); // 코랄 (오토바이 본체 색)
            public static readonly Color RiderCarrying     = new(0.96f, 0.76f, 0.05f); // 노랑 (음식 든 상태)
            public static readonly Color RestaurantIdle    = new(0.55f, 0.55f, 0.58f);
            public static readonly Color RestaurantCooking = new(0.96f, 0.64f, 0.38f);
            public static readonly Color RestaurantReady   = new(0.16f, 0.72f, 0.50f);
            public static readonly Color CustomerIdle      = new(0.50f, 0.52f, 0.60f);
            public static readonly Color CustomerWaiting   = new(1.00f, 0.78f, 0.30f);
            public static readonly Color PathLine          = new(0.35f, 0.92f, 0.55f);
            public static readonly Color ScoreText         = new(1.00f, 0.85f, 0.15f);
            public static readonly Color PenaltyText       = new(1.00f, 0.30f, 0.30f);
        }

        // ============================================================
        // 픽셀 그리기 헬퍼
        // ============================================================
        private static Color[] NewCanvas(int n) => new Color[n * n];

        private static Sprite MakeSprite(Color[] px, int n, string name, float ppu)
        {
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            tex.SetPixels(px);
            tex.Apply();
            var s = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), ppu);
            s.name = name;
            return s;
        }

        private static void Plot(Color[] px, int w, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= w || y >= w) return;
            if (c.a >= 1f) { px[y * w + x] = c; return; }
            var bg = px[y * w + x];
            px[y * w + x] = Color.Lerp(bg, c, c.a);
        }

        private static void FillRect(Color[] px, int w, int x1, int y1, int x2, int y2, Color c)
        {
            for (int y = y1; y <= y2; y++)
                for (int x = x1; x <= x2; x++) Plot(px, w, x, y, c);
        }

        private static void FillCircle(Color[] px, int w, int cx, int cy, int r, Color c)
        {
            int r2 = r * r;
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                    if (dx * dx + dy * dy <= r2) Plot(px, w, cx + dx, cy + dy, c);
        }

        private static void FillTriangle(Color[] px, int w, Vector2Int a, Vector2Int b, Vector2Int c, Color col)
        {
            // 단순 바운딩박스 + 베리센트릭
            int minX = Mathf.Min(a.x, b.x, c.x), maxX = Mathf.Max(a.x, b.x, c.x);
            int minY = Mathf.Min(a.y, b.y, c.y), maxY = Mathf.Max(a.y, b.y, c.y);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (InsideTriangle(x, y, a, b, c)) Plot(px, w, x, y, col);
                }
            }
        }

        private static bool InsideTriangle(int px, int py, Vector2Int a, Vector2Int b, Vector2Int c)
        {
            int d1 = Sign(px, py, a, b);
            int d2 = Sign(px, py, b, c);
            int d3 = Sign(px, py, c, a);
            bool hasNeg = (d1 < 0) || (d2 < 0) || (d3 < 0);
            bool hasPos = (d1 > 0) || (d2 > 0) || (d3 > 0);
            return !(hasNeg && hasPos);
        }

        private static int Sign(int px, int py, Vector2Int a, Vector2Int b)
            => (px - b.x) * (a.y - b.y) - (a.x - b.x) * (py - b.y);

        private static void DrawWindow(Color[] px, int N, int x1, int y1, int x2, int y2)
        {
            FillRect(px, N, x1, y1, x2, y2, new Color(1f, 0.92f, 0.55f)); // 노란 창문
            // 십자 창틀
            int mx = (x1 + x2) / 2, my = (y1 + y2) / 2;
            for (int y = y1; y <= y2; y++) Plot(px, N, mx, y, new Color(0.3f, 0.25f, 0.15f));
            for (int x = x1; x <= x2; x++) Plot(px, N, x, my, new Color(0.3f, 0.25f, 0.15f));
        }
    }
}
