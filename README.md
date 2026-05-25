# 🛵 배달왕 (Astar Rider)

> 공공데이터 기반 길찾기 알고리즘 학습용 Unity 6 캡스톤 게임  
> 배재대학교 소프트웨어공학부 · 이수미 교수

학생이 **본인이 사는 지역의 실제 음식점**을 공공데이터 API로 받아 게임 격자에 자동 배치하고, **A\* / Dijkstra 알고리즘**으로 배달 라이더를 자율 운영시키며 길찾기 알고리즘을 시각적으로 학습한다.

![CC0 Assets](https://img.shields.io/badge/Assets-Kenney_CC0-2A9D8F)
![Unity 6](https://img.shields.io/badge/Unity-6000.0.x-1D3557)
![License](https://img.shields.io/badge/License-MIT-E63946)

---

## 빠른 시작 (5분)

### 1. Unity 6 설치
[Unity Hub](https://unity.com/download) → Editor 6000.0.x LTS 설치 (Korean Language Pack 권장)

### 2. 프로젝트 받기
```bash
git clone https://github.com/sumilee-pcu/Astar_Rider.git
```
Unity Hub → **Add project from disk** → `Astar_Rider` 폴더 선택

첫 로딩 3~5분 소요 (`Library/` 자동 생성).

### 3. API 키 발급 (10분)
공공데이터포털에서 본인 키 발급 — [상세 가이드 보기](API_KEYS.md)
1. https://www.data.go.kr 가입
2. **"상가(상권)정보"** 검색 → 활용신청 (자동승인)
3. 마이페이지 → 오픈API → 일반 인증키(**Decoding**) 복사

### 4. 키 파일 만들기
```bash
cd Assets/StreamingAssets
cp api_keys.template.json api_keys.json
# api_keys.json 열어서 DataGoKr_ServiceKey 값에 본인 키 붙여넣기
```
`api_keys.json` 은 `.gitignore` 처리되어 절대 커밋되지 않음.

### 5. Play!
Unity → 메뉴 **Tools → 배달왕 → Setup 지역 선택 (실API) ⚡** 클릭 → ▶ Play

시작 화면에서 8개 프리셋 중 선택 OR 본인 동네 좌표 직접 입력:
- 위도/경도: 카카오맵에서 우클릭 → "여기 좌표 보기"
- 반경: 1000m 권장
- 시작 → 실제 음식점이 격자에 배치되며 배달 시뮬레이션 시작

---

## 핵심 기능

| | |
|---|---|
| **알고리즘 비교** | A* ↔ Dijkstra 즉시 전환, Scene 뷰에서 탐색 영역 차이 시각화 |
| **자율 AI** | 가장 가까운 주문 자동 픽업·조리대기·배달, 시간보너스 계산 |
| **실데이터** | 소상공인공단 상가정보 API로 실제 음식점 위경도 → 격자 매핑 |
| **지역 선택** | 8개 프리셋 (대전·서울·부산·대구) + 직접 좌표 입력 |
| **HUD** | 시간·점수·완료/만료·활성주문 패널·알고리즘 전환 버튼 |
| **이펙트** | 별 파티클·점수 팝업·카메라 흔들기·절차적 사운드 |

---

## 메뉴 구성 (Tools → 배달왕)

| 메뉴 | 용도 |
|---|---|
| **Setup Demo Scene** | 1주차 데모 — 라이더 두 지점 왕복, 알고리즘 시각화 |
| **Setup Full Game ★** | 오프라인 — 하드코딩 5개 음식점, API 키 없이도 동작 |
| **Setup 지역 선택 (실API) ⚡** | 본격 — 시작 시 지역 선택 패널, 실제 음식점 로드 |
| **알고리즘 전환 A* ↔ Dijkstra** | Play 중에도 즉시 적용, 탐색 영역 변화 즉시 관찰 |
| **씬 정리 (모두 삭제)** | 빈 씬으로 초기화 |

---

## 8주 캡스톤 학습 로드맵

| 주차 | 알고리즘 | 게임 마일스톤 |
|---|---|---|
| 1 | 그래프·격자 표현 | 환경 구축, 첫 API 호출 |
| 2 | Dijkstra | 단일 배달 최단경로 |
| 3 | 표준 A* | 휴리스틱 도입, Dijkstra와 비교 |
| 4 | Weighted A* | 가중치 슬라이더 UI, admissibility 깨짐 체험 |
| 5 | Multi-goal A* | 픽업→배달 다중 목적지 |
| 6 | Time Window A* | 조리완료·약속시각 제약 휴리스틱 |
| 7 | D* Lite | 실시간 교통·날씨 변동 시 경로 재계산 |
| 8 | 발표·논문화 | 알고리즘별 KPI 비교 (탐색 노드 수·경로 길이·지각 건수) |

---

## 폴더 구조

```
Astar_Rider/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/         GameManager, AudioManager, DemoRunner
│   │   ├── Grid/         GridSystem, GridNode
│   │   ├── Pathfinding/  IPathfinder, AStarPathfinder, DijkstraPathfinder
│   │   ├── Entities/     DeliveryRider, Restaurant, Customer
│   │   ├── AI/           RiderAI (자율 운영)
│   │   ├── Data/         Order, OrderManager, DomaDongLoader, PublicDataConfig
│   │   ├── UI/           HUDController (IMGUI), RegionPickerPanel, ScorePopup
│   │   ├── Debug/        PathVisualizer (Gizmo), PathLineRenderer (Game 뷰)
│   │   ├── Utility/      SpriteFactory, ProceduralAudio, RiderRotator,
│   │   │                 EntityPulse, DeliveryParticles, CameraShake
│   │   └── Editor/       SceneBuilder, KenneySprites, KenneyImportPostprocessor
│   ├── ThirdParty/Kenney/   픽셀아트 (CC0)
│   │   ├── TinyTown/        잔디·건물·울타리·트리 (133 tiles)
│   │   ├── TinyBattle/      유닛·아이콘 (199 tiles)
│   │   └── PixelVehicle/    차량·캐릭터·소품 (76 PNGs)
│   └── StreamingAssets/
│       ├── api_keys.template.json   ← 학생용 빈 템플릿
│       ├── api_keys.json            ← ⚠ gitignore 처리, 본인 키 입력
│       └── PublicData/              ← API 응답 캐시
├── Packages/manifest.json
├── ProjectSettings/
├── API_KEYS.md                       ← API 키 발급 상세 가이드
└── README.md
```

---

## 공공데이터 API

| API | 용도 | 출처 |
|---|---|---|
| 상가(상권)정보 | 음식점 위경도·업종 | 소상공인시장진흥공단 |
| 단기예보 (선택) | 날씨에 따른 라이더 속도 조정 (6주차) | 기상청 |

키 발급은 [API_KEYS.md](API_KEYS.md) 참고.

---

## 보안 — API 키 보호

- `api_keys.json` 은 `.gitignore` 에 등록되어 **절대 깃에 커밋되지 않음**
- 각 학생은 본인 키를 본인 PC에만 보관
- 호출 한도: 10,000건/일 (학생 1명당, Play 1회당 1건 소비)

확인:
```bash
git status   # api_keys.json 이 목록에 안 보여야 정상
```

---

## 라이선스

**MIT** — [LICENSE](LICENSE) 참고

### 사용된 외부 에셋

| 에셋 | 라이선스 | 출처 |
|---|---|---|
| Tiny Town | CC0 1.0 | [Kenney.nl](https://kenney.nl/assets/tiny-town) |
| Tiny Battle | CC0 1.0 | [Kenney.nl](https://kenney.nl/assets/tiny-battle) |
| Pixel Vehicle Pack | CC0 1.0 | [Kenney.nl](https://kenney.nl/assets/pixel-vehicle-pack) |

모든 외부 에셋은 CC0 (Public Domain)으로 자유 사용 가능.

---

## 기여 · 문의

- 이슈: [GitHub Issues](https://github.com/sumilee-pcu/Astar_Rider/issues)
- 강의: 배재대학교 소프트웨어공학부 캡스톤 (2026-1)
