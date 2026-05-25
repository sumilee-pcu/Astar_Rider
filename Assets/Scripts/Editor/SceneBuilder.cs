#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using DeliveryKing.AI;
using DeliveryKing.Core;
using DeliveryKing.Data;
using DeliveryKing.Debugging;
using DeliveryKing.Entities;
using DeliveryKing.Grid;
using DeliveryKing.UI;
using DeliveryKing.Utility;

namespace DeliveryKing.EditorTools
{
    /// <summary>
    /// 메뉴: Tools → 배달왕
    ///   · Setup Demo Scene : 1주차 데모 (라이더 왕복)
    ///   · Setup Full Game  : 전체 게임 (Kenney 픽셀아트 + 사운드 + 애니메이션)
    ///   · 알고리즘 전환    : A* ↔ Dijkstra (Play 중에도 즉시 적용)
    ///   · 씬 정리          : 모든 GameObject 삭제
    /// </summary>
    public static class SceneBuilder
    {
        // ====================================================================
        // 단순 데모 — 라이더 왕복만
        // ====================================================================
        [MenuItem("Tools/배달왕/Setup Demo Scene", priority = 10)]
        public static void BuildDemoScene()
        {
            var scene = SceneManager.GetActiveScene();
            ClearScene();
            SetupCamera();

            CreateCore(out var grid, out var gm);
            CreateTownMap();

            var riderGO = MakeKenneyEntity("Rider", new Vector3(2.5f, 2.5f, 0f),
                                           K.Scooter, SpriteFactory.Colors.Rider, 10);
            var rider = riderGO.AddComponent<DeliveryRider>();
            WireRef(rider, "grid", grid);
            riderGO.AddComponent<DemoRunner>();
            riderGO.AddComponent<RiderRotator>();

            MakeKenneyEntity("Restaurant_Demo", new Vector3(28.5f, 20.5f, 0f),
                             K.RoofRed, SpriteFactory.Colors.RestaurantReady, 5);
            MakeKenneyEntity("Customer_Demo", new Vector3(2.5f, 20.5f, 0f),
                             K.Man, SpriteFactory.Colors.CustomerWaiting, 5);

            var pvGO = new GameObject("PathVisualizer");
            var pv = pvGO.AddComponent<PathVisualizer>();
            WireRef(pv, "rider", rider);
            WireRef(pv, "grid", grid);
            AddPathLineRenderer(rider);

            SaveAndLog(scene, "✅ Demo Scene 세팅 완료 (Kenney 픽셀아트). Play 누르세요.");
        }

        // ====================================================================
        // 전체 게임 — 8주차 내내 사용할 진짜 씬
        // ====================================================================
        [MenuItem("Tools/배달왕/Setup Full Game ★", priority = 11)]
        public static void BuildFullGame()
        {
            var scene = SceneManager.GetActiveScene();
            ClearScene();
            SetupCamera();

            CreateCore(out var grid, out var gm);
            CreateTownMap();

            // OrderManager
            var omGO = new GameObject("OrderManager");
            var orderManager = omGO.AddComponent<OrderManager>();

            // 음식점 5개 — 격자 곳곳에 분산 (Kenney 빌딩 = 지붕+문 합성)
            var restaurants = new List<Restaurant>
            {
                MakeRestaurant("R1_둔산식당",     new Vector3( 6.5f,  6.5f, 0f), "한식", 6f, K.RoofRed,    K.WallDoor),
                MakeRestaurant("R2_갤러리아분식", new Vector3(22.5f,  7.5f, 0f), "분식", 5f, K.RoofGray,   K.WallDoorRed),
                MakeRestaurant("R3_타임월드치킨", new Vector3(15.5f, 13.5f, 0f), "치킨", 9f, K.RoofRedAlt, K.WallDoor),
                MakeRestaurant("R4_엑스포피자",   new Vector3( 4.5f, 18.5f, 0f), "양식", 8f, K.RoofRed,    K.WallDoorWood),
                MakeRestaurant("R5_월평떡볶이",   new Vector3(27.5f, 19.5f, 0f), "분식", 5f, K.RoofGray,   K.WallDoorRed),
            };

            // 고객 8명 — 다른 색·위치 (Man/Woman 교차)
            var customers = new List<Customer>
            {
                MakeCustomer("C1_정부청사", new Vector3( 2.5f, 11.5f, 0f), 75f, K.Man),
                MakeCustomer("C2_둔산초",   new Vector3(10.5f, 21.5f, 0f), 70f, K.Woman),
                MakeCustomer("C3_샤로수길", new Vector3(19.5f, 22.5f, 0f), 70f, K.Man),
                MakeCustomer("C4_충남대",   new Vector3(28.5f, 14.5f, 0f), 75f, K.Woman),
                MakeCustomer("C5_유성온천", new Vector3(13.5f,  3.5f, 0f), 80f, K.Man),
                MakeCustomer("C6_대덕대로", new Vector3(24.5f,  3.5f, 0f), 80f, K.Woman),
                MakeCustomer("C7_월평공원", new Vector3( 1.5f, 15.5f, 0f), 75f, K.Man),
                MakeCustomer("C8_엑스포",   new Vector3(20.5f, 16.5f, 0f), 70f, K.Woman),
            };

            orderManager.SetEntities(restaurants, customers);
            WireRef(gm, "orderManager", orderManager);

            // 라이더 + AI
            var riderGO = MakeKenneyEntity("Rider", new Vector3(16f, 11f, 0f),
                                           K.Scooter, SpriteFactory.Colors.Rider, 10);
            riderGO.transform.localScale = Vector3.one * 1.3f; // 라이더 약간 크게
            var rider = riderGO.AddComponent<DeliveryRider>();
            WireRef(rider, "grid", grid);
            riderGO.AddComponent<RiderRotator>();

            var ai = riderGO.AddComponent<RiderAI>();
            WireRef(ai, "orderManager", orderManager);

            // 시각화 (Scene Gizmo + Game LineRenderer)
            var pvGO = new GameObject("PathVisualizer");
            var pv = pvGO.AddComponent<PathVisualizer>();
            WireRef(pv, "rider", rider);
            WireRef(pv, "grid", grid);
            AddPathLineRenderer(rider);

            // HUD
            var hudGO = new GameObject("HUD");
            var hud = hudGO.AddComponent<HUDController>();
            WireRef(hud, "orderManager", orderManager);
            WireRef(hud, "rider", rider);
            WireRef(hud, "ai", ai);

            // 사운드
            var audioGO = new GameObject("AudioManager");
            audioGO.AddComponent<AudioSource>();
            var audio = audioGO.AddComponent<AudioManager>();
            WireRef(audio, "orderManager", orderManager);

            // 점수 팝업 + 파티클
            var fxGO = new GameObject("Effects");
            var popup = fxGO.AddComponent<ScorePopup>();
            WireRef(popup, "orderManager", orderManager);
            var particles = fxGO.AddComponent<DeliveryParticles>();
            WireRef(particles, "orderManager", orderManager);

            // 카메라 흔들기
            var cam = Camera.main;
            if (cam != null)
            {
                var shake = cam.gameObject.AddComponent<CameraShake>();
                WireRef(shake, "orderManager", orderManager);
            }

            SaveAndLog(scene,
                "✅ Full Game 세팅 완료 (Kenney 픽셀아트 + 사운드 + 파티클).\n" +
                "  · 잔디 배경 + 트리·꽃 장식\n" +
                "  · 음식점 5개 (지붕+문 합성), 색 변화 + 펄스 애니메이션\n" +
                "  · 고객 8개 (남/여 픽셀 캐릭터)\n" +
                "  · 라이더 1명 (스쿠터, 진행방향으로 자동 회전)\n" +
                "  · 자율 AI: 가까운 주문 자동 픽업·배달\n" +
                "  · HUD, 점수 팝업, 별 파티클, 카메라 흔들기\n" +
                "  · 사운드: 주문/픽업/배달/만료/종료 비프\n" +
                "  · 게임 시간 180초 → 종료 화면");
        }

        // ====================================================================
        // 지역 선택 실데이터 시뮬레이션 (Play 시 모달 패널에서 사용자가 지역 선택)
        // ====================================================================
        [MenuItem("Tools/배달왕/Setup 지역 선택 (실API) ⚡", priority = 12)]
        public static void BuildDomaDongLive()
        {
            var scene = SceneManager.GetActiveScene();
            ClearScene();
            SetupCamera();

            CreateCore(out var grid, out var gm);
            // 지역 선택 패널이 사용자 입력을 받을 동안 게임 시작 안 함
            WireBool(gm, "autoStart", false);
            CreateTownMap();

            // OrderManager (음식점 list 비워둠 → DomaDongLoader가 채움)
            var omGO = new GameObject("OrderManager");
            var orderManager = omGO.AddComponent<OrderManager>();

            // 고객 8명 — 지역 독립적 아파트 브랜드명, 인내심 90~110초 (라이더가 다 처리할 시간)
            var customers = new List<Customer>
            {
                MakeCustomer("푸르지오 101동",   new Vector3( 2.5f, 11.5f, 0f), 100f, K.Man),
                MakeCustomer("래미안 202동",     new Vector3(10.5f, 21.5f, 0f),  95f, K.Woman),
                MakeCustomer("자이 303동",       new Vector3(19.5f, 22.5f, 0f),  95f, K.Man),
                MakeCustomer("힐스테이트 404동", new Vector3(28.5f, 14.5f, 0f), 100f, K.Woman),
                MakeCustomer("이편한세상 105동", new Vector3(13.5f,  3.5f, 0f), 105f, K.Man),
                MakeCustomer("더샵 206동",       new Vector3(24.5f,  3.5f, 0f), 110f, K.Woman),
                MakeCustomer("롯데캐슬 307동",   new Vector3( 1.5f, 15.5f, 0f), 100f, K.Man),
                MakeCustomer("위브 408동",       new Vector3(20.5f, 16.5f, 0f),  95f, K.Woman),
            };
            // 빈 restaurants + 8 customers — SetEntities는 음식점이 들어오기 전엔 스폰 안함
            orderManager.SetEntities(new List<Restaurant>(), customers);
            WireRef(gm, "orderManager", orderManager);

            // 라이더 + AI
            var riderGO = MakeKenneyEntity("Rider", new Vector3(16f, 11f, 0f),
                                           K.Scooter, SpriteFactory.Colors.Rider, 10);
            riderGO.transform.localScale = Vector3.one * 1.3f;
            var rider = riderGO.AddComponent<DeliveryRider>();
            WireRef(rider, "grid", grid);
            riderGO.AddComponent<RiderRotator>();
            var ai = riderGO.AddComponent<RiderAI>();
            WireRef(ai, "orderManager", orderManager);

            // 시각화
            var pvGO = new GameObject("PathVisualizer");
            var pv = pvGO.AddComponent<PathVisualizer>();
            WireRef(pv, "rider", rider);
            WireRef(pv, "grid", grid);
            AddPathLineRenderer(rider);

            // HUD
            var hudGO = new GameObject("HUD");
            var hud = hudGO.AddComponent<HUDController>();
            WireRef(hud, "orderManager", orderManager);
            WireRef(hud, "rider", rider);
            WireRef(hud, "ai", ai);

            // 사운드
            var audioGO = new GameObject("AudioManager");
            audioGO.AddComponent<AudioSource>();
            var audio = audioGO.AddComponent<AudioManager>();
            WireRef(audio, "orderManager", orderManager);

            // 점수 팝업 + 파티클
            var fxGO = new GameObject("Effects");
            var popup = fxGO.AddComponent<ScorePopup>();
            WireRef(popup, "orderManager", orderManager);
            var particles = fxGO.AddComponent<DeliveryParticles>();
            WireRef(particles, "orderManager", orderManager);

            // 카메라 흔들기
            var cam = Camera.main;
            if (cam != null)
            {
                var shake = cam.gameObject.AddComponent<CameraShake>();
                WireRef(shake, "orderManager", orderManager);
            }

            // 🌐 RegionLoader — 패널이 BeginLoad 호출할 때까지 대기
            var loaderGO = new GameObject("RegionLoader");
            var loader = loaderGO.AddComponent<DomaDongLoader>();
            WireRef(loader, "orderManager", orderManager);
            WireBool(loader, "autoStartOnPlay", false);
            WireSpriteRef(loader, "roofSprite", K.RoofRed());
            WireSpriteRef(loader, "doorSprite", K.WallDoor());

            // 🎛 지역 선택 모달 패널 (Play 시작 시 화면 가운데 표시)
            var panelGO = new GameObject("RegionPickerPanel");
            var panel = panelGO.AddComponent<RegionPickerPanel>();
            WireRef(panel, "loader", loader);

            SaveAndLog(scene,
                "✅ 지역 선택 라이브 시뮬레이션 세팅 완료.\n" +
                "  · Play 누르면 모달 패널이 뜨고 8개 프리셋 지역 + 직접 좌표 입력 가능\n" +
                "  · 선택 시 공공데이터 상가정보 API 호출 → 해당 지역 음식점 그리드 배치 → 게임 시작\n" +
                "  · API 키는 StreamingAssets/api_keys.json (gitignore로 커밋 방지)\n" +
                "  · 학생이 본인 동네 좌표로 시뮬레이션 가능 — 캡스톤 발표에 효과적");
        }

        // ====================================================================
        // 알고리즘 전환 (Play 중에도 즉시 적용)
        // ====================================================================
        [MenuItem("Tools/배달왕/알고리즘 전환 A* ↔ Dijkstra", priority = 20)]
        public static void ToggleAlgorithm()
        {
            var rider = Object.FindFirstObjectByType<DeliveryRider>();
            if (rider == null) { Debug.LogWarning("Rider 가 씬에 없습니다."); return; }
            var cur = rider.Pathfinder;
            rider.Pathfinder = cur is Pathfinding.AStarPathfinder
                ? (Pathfinding.IPathfinder)new Pathfinding.DijkstraPathfinder()
                : new Pathfinding.AStarPathfinder();
            Debug.Log($"🔁 알고리즘 변경: {rider.Pathfinder.AlgorithmName}");
        }

        [MenuItem("Tools/배달왕/씬 정리 (모두 삭제)", priority = 30)]
        public static void ClearMenu()
        {
            if (!EditorUtility.DisplayDialog("씬 정리", "현재 씬의 모든 GameObject를 삭제할까요?", "삭제", "취소"))
                return;
            ClearScene();
            Debug.Log("🧹 씬 정리 완료.");
        }

        // ====================================================================
        // 헬퍼 — Kenney 스프라이트 자동 fallback
        // ====================================================================

        /// <summary>Kenney 스프라이트 헬퍼 (lazy load delegate).</summary>
        private static class K
        {
            public static System.Func<Sprite> Grass        = KenneySprites.Grass;
            public static System.Func<Sprite> GrassFlower  = KenneySprites.GrassFlower;
            public static System.Func<Sprite> Dirt         = KenneySprites.Dirt;
            public static System.Func<Sprite> DirtAlt      = KenneySprites.DirtAlt;
            public static System.Func<Sprite> DirtAlt2     = KenneySprites.DirtAlt2;
            public static System.Func<Sprite> GrassPath    = KenneySprites.GrassPath;
            public static System.Func<Sprite> Sand         = KenneySprites.Sand;
            public static System.Func<Sprite> FenceH       = KenneySprites.FenceH;
            public static System.Func<Sprite> FenceV       = KenneySprites.FenceV;
            public static System.Func<Sprite> FenceCorner  = KenneySprites.FenceCorner;
            public static System.Func<Sprite> Tree         = KenneySprites.Tree;
            public static System.Func<Sprite> TreeOrange   = KenneySprites.TreeOrange;
            public static System.Func<Sprite> Flower       = KenneySprites.Flower;
            public static System.Func<Sprite> RoofRed      = KenneySprites.RoofRed;
            public static System.Func<Sprite> RoofGray     = KenneySprites.RoofGray;
            public static System.Func<Sprite> RoofRedAlt   = KenneySprites.RoofRedAlt;
            public static System.Func<Sprite> WallDoor     = KenneySprites.WallDoor;
            public static System.Func<Sprite> WallDoorRed  = KenneySprites.WallDoorRed;
            public static System.Func<Sprite> WallDoorWood = KenneySprites.WallDoorWood;
            public static System.Func<Sprite> Man          = KenneySprites.Man;
            public static System.Func<Sprite> Woman        = KenneySprites.Woman;
            public static System.Func<Sprite> Scooter      = KenneySprites.Scooter;
        }

        private static void ClearScene()
        {
            var scene = SceneManager.GetActiveScene();
            foreach (var go in scene.GetRootGameObjects()) Object.DestroyImmediate(go);
        }

        private static Camera SetupCamera()
        {
            var camGO = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 14f;
            cam.transform.position = new Vector3(16f, 12f, -10f);
            cam.backgroundColor = new Color(0.20f, 0.45f, 0.30f); // 잔디 톤
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGO.AddComponent<AudioListener>();
            return cam;
        }

        private static void CreateCore(out GridSystem grid, out GameManager gm)
        {
            var gmGO = new GameObject("GameManager");
            gm = gmGO.AddComponent<GameManager>();

            var gridGO = new GameObject("Grid");
            grid = gridGO.AddComponent<GridSystem>();
        }

        // ====================================================================
        // 마을 맵 — 잔디 + 도로망 + 음식점 부지 + 울타리 + 트리 클러스터
        // ====================================================================
        private const int MAP_W = 32, MAP_H = 24;

        // 도로 좌표 (격자 셀 인덱스)
        private const int ROAD_H_Y = 11; // 가로 메인도로 y 행
        private const int ROAD_V_X = 16; // 세로 메인도로 x 열

        // 음식점 부지 (음식점 좌표와 매핑 — Full Game 의 R1~R5 위치 참고)
        private static readonly Vector2Int[] RESTAURANT_GROUND_CENTERS = {
            new(6, 6), new(22, 7), new(15, 13), new(4, 18), new(27, 19),
        };

        // 카카오맵 톤 팔레트
        private static class MapColor
        {
            public static readonly Color Base       = new(0.94f, 0.92f, 0.86f); // 베이지
            public static readonly Color RoadMain   = new(0.99f, 0.99f, 0.99f); // 흰 큰길
            public static readonly Color RoadSide   = new(0.93f, 0.93f, 0.91f); // 좁은 길
            public static readonly Color RoadEdge   = new(0.80f, 0.80f, 0.78f); // 도로 경계선
            public static readonly Color BuildingBg = new(0.86f, 0.83f, 0.76f); // 건물 부지
            public static readonly Color ApartmentBlock = new(0.76f, 0.73f, 0.65f); // 회색 아파트
            public static readonly Color ApartmentShadow = new(0.62f, 0.59f, 0.52f); // 그림자
            public static readonly Color Park       = new(0.78f, 0.87f, 0.68f); // 공원 잔디
            public static readonly Color ParkDark   = new(0.62f, 0.75f, 0.55f); // 진한 잔디
        }

        private static void CreateTownMap()
        {
            var root = new GameObject("TownMap");

            // ① 베이지 베이스 (맵앱 도시 영역)
            CreateSolidRect(root.transform, "Layer_Base",
                            new Vector3(MAP_W/2f, MAP_H/2f, 0.6f),
                            new Vector2(MAP_W, MAP_H), MapColor.Base, -100);

            // ② 메인 가로도로 (흰 큰길, y=ROAD_H_Y) — 폭 2.6, 경계선 포함
            CreateRoad(root.transform, "Road_Main_H",
                       new Vector3(MAP_W/2f, ROAD_H_Y + 0.5f, 0.55f),
                       new Vector2(MAP_W, 2.6f), MapColor.RoadMain);

            // ③ 메인 세로도로 (x=ROAD_V_X)
            CreateRoad(root.transform, "Road_Main_V",
                       new Vector3(ROAD_V_X + 0.5f, MAP_H/2f, 0.55f),
                       new Vector2(2.6f, MAP_H), MapColor.RoadMain);

            // ④ 사이드 도로 — 각 음식점 부지에서 가장 가까운 메인도로로 연결
            foreach (var c in RESTAURANT_GROUND_CENTERS)
            {
                bool goesVertical = Mathf.Abs(c.y - ROAD_H_Y) < Mathf.Abs(c.x - ROAD_V_X);
                if (goesVertical)
                {
                    int y1 = Mathf.Min(c.y, ROAD_H_Y);
                    int y2 = Mathf.Max(c.y, ROAD_H_Y);
                    CreateRoad(root.transform, $"SideRoad_x{c.x}",
                               new Vector3(c.x + 0.5f, (y1 + y2)/2f + 0.5f, 0.52f),
                               new Vector2(1.6f, y2 - y1 + 1), MapColor.RoadSide);
                }
                else
                {
                    int x1 = Mathf.Min(c.x, ROAD_V_X);
                    int x2 = Mathf.Max(c.x, ROAD_V_X);
                    CreateRoad(root.transform, $"SideRoad_y{c.y}",
                               new Vector3((x1 + x2)/2f + 0.5f, c.y + 0.5f, 0.52f),
                               new Vector2(x2 - x1 + 1, 1.6f), MapColor.RoadSide);
                }
            }

            // ⑤ 음식점 부지 (3.5×3.5 베이지-진한 건물 블록)
            for (int i = 0; i < RESTAURANT_GROUND_CENTERS.Length; i++)
            {
                var c = RESTAURANT_GROUND_CENTERS[i];
                CreateSolidRect(root.transform, $"Lot_R{i+1}",
                                new Vector3(c.x + 0.5f, c.y + 0.5f, 0.48f),
                                new Vector2(3.5f, 3.5f), MapColor.BuildingBg, -88);
            }

            // ⑥ 공원 패치 (몇 군데 녹지)
            (Vector2 pos, Vector2 size)[] parks = {
                (new(10.5f,  6f), new(2.5f, 2.0f)),
                (new(20.5f, 15.5f), new(2.5f, 2.0f)),
                (new( 2.5f, 16f), new(2.0f, 2.5f)),
                (new(30f,    6.5f), new(2.0f, 2.5f)),
                (new(10f,   17f), new(2.5f, 2.5f)),
            };
            foreach (var (pos, size) in parks)
                CreateSolidRect(root.transform, "Park",
                                new Vector3(pos.x, pos.y, 0.50f),
                                size, MapColor.Park, -82);

            // ⑦ 배경 아파트 블록 (음식점이 아닌 회색 건물들 — 맵에 도시 밀도 부여)
            (Vector2 pos, Vector2 size)[] apts = {
                (new( 3f,   3f),   new(2.5f, 2.5f)),
                (new(29.5f, 3f),   new(2.5f, 2.5f)),
                (new( 9.5f,  3f),  new(3f,   2f)),
                (new(23.5f,  3f),  new(3f,   2f)),
                (new( 1.5f, 11.5f), new(1.5f, 2.5f)),
                (new(30.5f, 11.5f), new(1.5f, 2.5f)),
                (new( 7f,   21f),  new(3f,   2f)),
                (new(24f,   21f),  new(3f,   2f)),
                (new(14f,   21f),  new(2f,   2f)),
            };
            foreach (var (pos, size) in apts)
                CreateApartmentBlock(root.transform, pos, size);

            // ⑧ 트리 (공원 영역에만 살짝)
            ScatterParkTrees(root.transform, parks);
        }

        /// <summary>도로 사각형 + 양옆 경계선 (얇은 짙은 색).</summary>
        private static void CreateRoad(Transform parent, string name, Vector3 center, Vector2 size, Color color)
        {
            CreateSolidRect(parent, name, center, size, color, -90);
            // 경계선 (위/아래 또는 좌/우)
            const float edgeT = 0.08f;
            if (size.x > size.y)
            {
                CreateSolidRect(parent, name + "_EdgeTop", center + new Vector3(0,  size.y/2f - edgeT/2f, 0),
                                new Vector2(size.x, edgeT), MapColor.RoadEdge, -89);
                CreateSolidRect(parent, name + "_EdgeBtm", center + new Vector3(0, -size.y/2f + edgeT/2f, 0),
                                new Vector2(size.x, edgeT), MapColor.RoadEdge, -89);
            }
            else
            {
                CreateSolidRect(parent, name + "_EdgeL", center + new Vector3(-size.x/2f + edgeT/2f, 0, 0),
                                new Vector2(edgeT, size.y), MapColor.RoadEdge, -89);
                CreateSolidRect(parent, name + "_EdgeR", center + new Vector3( size.x/2f - edgeT/2f, 0, 0),
                                new Vector2(edgeT, size.y), MapColor.RoadEdge, -89);
            }
        }

        /// <summary>회색 아파트 블록 + 그림자 (게임 로직과 무관, 배경 도시 밀도용).</summary>
        private static void CreateApartmentBlock(Transform parent, Vector2 center, Vector2 size)
        {
            var pos = new Vector3(center.x, center.y, 0.42f);
            // 그림자 (살짝 어긋남)
            CreateSolidRect(parent, "ApartmentShadow",
                            pos + new Vector3(0.12f, -0.12f, 0),
                            size, MapColor.ApartmentShadow, -71);
            // 본체
            CreateSolidRect(parent, "Apartment", pos, size, MapColor.ApartmentBlock, -70);
        }

        /// <summary>단색 사각형 — Square 스프라이트 + 색 틴트 + 스케일.</summary>
        private static GameObject CreateSolidRect(Transform parent, string name,
                                                    Vector3 center, Vector2 size, Color color, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = center;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Square();
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            return go;
        }

        /// <summary>공원 영역에 작은 트리·꽃 산포.</summary>
        private static void ScatterParkTrees(Transform parent, (Vector2 pos, Vector2 size)[] parks)
        {
            var rng = new System.Random(99);
            foreach (var (pos, size) in parks)
            {
                int n = 2 + rng.Next(3);
                for (int i = 0; i < n; i++)
                {
                    float x = pos.x + ((float)rng.NextDouble() - 0.5f) * size.x * 0.7f;
                    float y = pos.y + ((float)rng.NextDouble() - 0.5f) * size.y * 0.7f;
                    int kind = rng.Next(3);
                    var s = kind switch { 0 => K.Tree(), 1 => K.TreeOrange(), _ => K.Flower() };
                    if (s == null) continue;
                    var go = new GameObject("ParkTree");
                    go.transform.SetParent(parent);
                    go.transform.position = new Vector3(x, y, 0.3f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = s;
                    sr.sortingOrder = -60;
                    go.transform.localScale = Vector3.one * 0.7f;
                }
            }
        }

        /// <summary>한 종류의 스프라이트를 drawMode=Tiled 로 영역에 깐다.</summary>
        private static GameObject CreateTiledLayer(Transform parent, string name,
                                                    System.Func<Sprite> spriteFn,
                                                    Vector3 center, Vector2 size, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = center;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spriteFn() ?? SpriteFactory.RoadTile();
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingOrder = sortingOrder;
            return go;
        }

        // (legacy: ScatterStreetTrees 함수 — 카카오맵 스타일로 전환 시 ScatterParkTrees 로 대체됨)

        // (legacy: ScatterDecorativeBuildings — 카카오맵 스타일에서는 회색 아파트 블록(CreateApartmentBlock)으로 대체됨)

        private static GameObject MakeKenneyEntity(string name, Vector3 pos,
                                                   System.Func<Sprite> spriteFn,
                                                   Color fallbackColor, int sortingOrder)
        {
            var go = new GameObject(name) { transform = { position = pos } };
            var sr = go.AddComponent<SpriteRenderer>();
            var s = spriteFn();
            if (s != null) sr.sprite = s;
            else { sr.sprite = SpriteFactory.Circle(); sr.color = fallbackColor; }
            sr.sortingOrder = sortingOrder;
            return go;
        }

        /// <summary>음식점 — 지붕(위) + 문(아래) 2-타일 합성.</summary>
        private static Restaurant MakeRestaurant(string name, Vector3 pos, string cuisine,
                                                 float cookSec,
                                                 System.Func<Sprite> roofFn,
                                                 System.Func<Sprite> doorFn)
        {
            var root = new GameObject(name) { transform = { position = pos } };
            // 자식 1 — 지붕 (위, 빌딩 상단 절반)
            var roofGO = new GameObject("Roof") { transform = { parent = root.transform } };
            roofGO.transform.localPosition = new Vector3(0, 0.5f, 0);
            var roofSr = roofGO.AddComponent<SpriteRenderer>();
            roofSr.sprite = roofFn() ?? SpriteFactory.Square();
            roofSr.sortingOrder = 6;

            // 자식 2 — 문/벽 (아래)
            var doorGO = new GameObject("Door") { transform = { parent = root.transform } };
            doorGO.transform.localPosition = new Vector3(0, -0.5f, 0);
            var doorSr = doorGO.AddComponent<SpriteRenderer>();
            doorSr.sprite = doorFn() ?? SpriteFactory.Square();
            doorSr.sortingOrder = 5;

            // 상태에 따른 색 변화는 root에 부착된 Restaurant.cs가 SpriteRenderer 찾아서 처리.
            // 문/지붕 모두 색이 변하도록 자식 SpriteRenderer 등록 — 간단히 root에도 SpriteRenderer 추가
            var rootSr = root.AddComponent<SpriteRenderer>();
            rootSr.sprite = roofFn() ?? SpriteFactory.Square(); // 같은 색이 적용되도록 같은 sprite
            rootSr.enabled = false; // 안 보이게 — 색 추적용

            var r = root.AddComponent<Restaurant>();
            r.Initialize(name, cuisine, cookSec);

            // Tint 라우터: Restaurant의 색 변화를 자식들에게도 전파
            var tinter = root.AddComponent<MultiSpriteTinter>();
            tinter.Init(new[] { roofSr, doorSr });

            root.AddComponent<EntityPulse>();
            return r;
        }

        private static Customer MakeCustomer(string name, Vector3 pos, float patience,
                                             System.Func<Sprite> spriteFn)
        {
            var go = MakeKenneyEntity(name, pos, spriteFn, SpriteFactory.Colors.CustomerIdle, 4);
            // 캐릭터 살짝 크게
            go.transform.localScale = Vector3.one * 1.1f;
            var c = go.AddComponent<Customer>();
            c.Initialize(name, patience);
            return c;
        }

        private static void AddPathLineRenderer(DeliveryRider rider)
        {
            var lrGO = new GameObject("PathLine");
            var lr = lrGO.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            var plr = lrGO.AddComponent<PathLineRenderer>();
            WireRef(plr, "rider", rider);
        }

        private static void WireRef(Object target, string propName, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(propName);
            if (prop == null) { Debug.LogWarning($"필드 '{propName}' 못 찾음 on {target.GetType().Name}"); return; }
            prop.objectReferenceValue = value;
            so.ApplyModifiedProperties();
        }

        private static void WireSpriteRef(Object target, string propName, Sprite sprite)
            => WireRef(target, propName, sprite);

        private static void WireBool(Object target, string propName, bool value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(propName);
            if (prop == null) { Debug.LogWarning($"필드 '{propName}' 못 찾음 on {target.GetType().Name}"); return; }
            prop.boolValue = value;
            so.ApplyModifiedProperties();
        }

        private static void SaveAndLog(Scene scene, string msg)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log(msg);
        }
    }
}
#endif
