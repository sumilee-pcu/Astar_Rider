#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace DeliveryKing.EditorTools
{
    /// <summary>
    /// Kenney CC0 픽셀아트 팩의 핵심 스프라이트를 이름으로 로드한다.
    /// 에디터 전용 — 씬 빌드 시 SerializedObject가 스프라이트 참조를 직렬화한다.
    /// 런타임에는 별도 로드 불필요.
    ///
    /// 팩 출처: kenney.nl (모두 CC0 1.0)
    ///   · Tiny Town    : 잔디·건물·도로
    ///   · Tiny Battle  : 캐릭터 유닛 (다양한 색)
    ///   · Pixel Vehicle: 차량·캐릭터 (도시 톤)
    /// </summary>
    public static class KenneySprites
    {
        private const string BASE = "Assets/ThirdParty/Kenney/";

        // ===== 배경 / 환경 =====
        public static Sprite Grass()        => Load(BASE + "TinyTown/tile_0000.png");
        public static Sprite GrassFlower()  => Load(BASE + "TinyTown/tile_0001.png");
        public static Sprite Dirt()         => Load(BASE + "TinyTown/tile_0040.png"); // 흙길
        public static Sprite DirtAlt()      => Load(BASE + "TinyTown/tile_0041.png");
        public static Sprite DirtAlt2()     => Load(BASE + "TinyTown/tile_0042.png");
        public static Sprite GrassPath()    => Load(BASE + "TinyTown/tile_0024.png"); // 잔디+흙
        public static Sprite Sand()         => Load(BASE + "TinyTown/tile_0036.png");

        // ===== 울타리 =====
        public static Sprite FenceH()       => Load(BASE + "TinyTown/tile_0044.png");
        public static Sprite FenceV()       => Load(BASE + "TinyTown/tile_0045.png");
        public static Sprite FenceCorner()  => Load(BASE + "TinyTown/tile_0046.png");

        // ===== 건물 (음식점) — 2-타일 합성: 지붕 위 + 문 아래 =====
        public static Sprite RoofRed()      => Load(BASE + "TinyTown/tile_0064.png");
        public static Sprite RoofGray()     => Load(BASE + "TinyTown/tile_0060.png");
        public static Sprite RoofRedAlt()   => Load(BASE + "TinyTown/tile_0065.png");
        public static Sprite WallDoor()     => Load(BASE + "TinyTown/tile_0084.png");
        public static Sprite WallDoorRed()  => Load(BASE + "TinyTown/tile_0085.png");
        public static Sprite WallDoorWood() => Load(BASE + "TinyTown/tile_0086.png");

        // ===== 캐릭터 =====
        public static Sprite Man()          => Load(BASE + "PixelVehicle/PNG/Characters/man.png");
        public static Sprite Woman()        => Load(BASE + "PixelVehicle/PNG/Characters/woman.png");
        public static Sprite ManWalk1()     => Load(BASE + "PixelVehicle/PNG/Characters/man_walk1.png");
        public static Sprite ManWalk2()     => Load(BASE + "PixelVehicle/PNG/Characters/man_walk2.png");
        public static Sprite WomanWalk1()   => Load(BASE + "PixelVehicle/PNG/Characters/woman_walk1.png");
        public static Sprite WomanWalk2()   => Load(BASE + "PixelVehicle/PNG/Characters/woman_walk2.png");

        // ===== 차량 (라이더) =====
        public static Sprite Scooter()      => Load(BASE + "PixelVehicle/PNG/Cars/scooter.png");
        public static Sprite Cycle()        => Load(BASE + "PixelVehicle/PNG/Cars/cycle.png");
        public static Sprite SedanBlue()    => Load(BASE + "PixelVehicle/PNG/Cars/sedan_blue.png");

        // ===== 소품 =====
        public static Sprite SignStreet()   => Load(BASE + "PixelVehicle/PNG/Props/sign_street.png");
        public static Sprite TrafficLight() => Load(BASE + "PixelVehicle/PNG/Props/light.png");
        public static Sprite Barrier()      => Load(BASE + "PixelVehicle/PNG/Props/barrier.png");

        // ===== 트리 / 장식 (Tiny Town) =====
        public static Sprite Tree()         => Load(BASE + "TinyTown/tile_0003.png");
        public static Sprite TreeOrange()   => Load(BASE + "TinyTown/tile_0004.png");
        public static Sprite Bush()         => Load(BASE + "TinyTown/tile_0006.png");
        public static Sprite Flower()       => Load(BASE + "TinyTown/tile_0007.png");

        private static Sprite Load(string path)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null) Debug.LogWarning($"[KenneySprites] 못 찾음: {path}");
            return s;
        }

        public static bool IsAvailable()
            => AssetDatabase.LoadAssetAtPath<Sprite>(BASE + "TinyTown/tile_0000.png") != null;
    }
}
#endif
