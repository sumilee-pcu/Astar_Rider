# 🛵 배달왕 (Astar Rider)

> 공공데이터 기반 길찾기 알고리즘 학습용 Unity 6 캡스톤 게임
> 배재대학교 소프트웨어공학부 · 이수미 교수

학생이 **본인이 사는 지역의 실제 음식점**을 공공데이터 API로 받아 격자에 자동 배치하고, **A\* / Dijkstra 알고리즘**으로 배달 라이더를 자율 운영시키며 길찾기 알고리즘을 시각적으로 학습한다.

![CC0 Assets](https://img.shields.io/badge/Assets-Kenney_CC0-2A9D8F)
![Unity 6](https://img.shields.io/badge/Unity-6000.0.x-1D3557)
![License](https://img.shields.io/badge/License-MIT-E63946)

---

## 📑 목차

1. [빠른 시작](#-빠른-시작-5분)
2. [A* 알고리즘 이론](#-a-알고리즘-이론)
3. [GitHub 사용법](#-github-사용법-처음-써보는-학생용)
4. [핵심 기능](#-핵심-기능)
5. [8주 캡스톤 로드맵](#-8주-캡스톤-학습-로드맵)
6. [폴더 구조](#-폴더-구조)
7. [라이선스 · 크레딧](#-라이선스)

---

## 🚀 빠른 시작 (5분)

### 1. Unity 6 설치
[Unity Hub](https://unity.com/download) → Editor **6000.0.x LTS** 설치 (Korean Language Pack 권장)

### 2. 프로젝트 받기
```bash
git clone https://github.com/sumilee-pcu/Astar_Rider.git
```
Unity Hub → **Add project from disk** → `Astar_Rider` 폴더 선택 (첫 로딩 3~5분)

### 3. API 키 발급 (10분 + 승인 ~1시간)
1. https://www.data.go.kr 회원가입
2. 검색 → **"상가정보"** → 활용신청 (자동승인)
3. 마이페이지 → 오픈API → **일반 인증키(Decoding)** 복사
4. 자세히: [API_KEYS.md](API_KEYS.md)

### 4. 키 파일 만들기
```bash
cd Assets/StreamingAssets
cp api_keys.template.json api_keys.json
# api_keys.json 의 DataGoKr_ServiceKey 값에 본인 키 붙여넣기
```
> `api_keys.json` 은 `.gitignore` 처리되어 **절대 커밋되지 않음**.

### 5. Play
Unity → **Tools → 배달왕 → Setup 지역 선택 (실API) ⚡** → ▶ Play
→ 시작 패널에서 본인 동네 좌표 입력 (카카오맵 우클릭 → 좌표 보기)

---

## 🧭 A* 알고리즘 이론

길찾기(Pathfinding)는 **그래프 위 두 노드 사이의 최단 경로**를 찾는 문제. 게임 AI·내비게이션·로보틱스·네트워크 라우팅 모두 같은 문제다.

### 1. 격자(Grid)도 그래프다

```
. . . . . .
. ▓ ▓ . . .
. ▓ S . . .     S = 시작
. . . . . G     G = 목표
. . . . . .     ▓ = 벽
```

각 셀을 **노드(node)**, 인접 셀로의 이동을 **간선(edge)** 이라 보면, 격자맵은 8방향 또는 4방향 그래프다. 이 프로젝트는 8방향(대각선 포함) 격자를 사용한다.

이동 비용:
- 직각(상하좌우): **1.0**
- 대각선: **√2 ≈ 1.414**

### 2. 다익스트라 (Dijkstra) — 모든 방향 탐색

다익스트라는 **시작점에서부터의 거리** g(n) 만 기준으로 가까운 노드를 차례로 확장한다.

```python
while openSet:
    current = openSet.pop_min_g()      # g값이 가장 작은 노드
    closedSet.add(current)
    if current == goal: return path

    for neighbor in current.neighbors:
        tentative_g = current.g + cost(current, neighbor)
        if tentative_g < neighbor.g:
            neighbor.g = tentative_g
            neighbor.parent = current
            openSet.add(neighbor)
```

**특징**:
- 최단 경로 **항상 보장** (모든 가중치 ≥ 0)
- 시작점에서 **사방으로 부채꼴 모양**으로 탐색
- 목표가 어디에 있든 똑같이 탐색 → **느림**

### 3. A* — 목표 방향으로 집중

A*는 다익스트라에 **휴리스틱(heuristic)** 을 더한다.

```
f(n) = g(n) + h(n)
```

| 기호 | 의미 |
|---|---|
| g(n) | 시작점에서 n 까지의 **실제 누적 비용** |
| h(n) | n 에서 목표까지의 **예상 비용** (직선거리 같은 추정치) |
| f(n) | 두 값의 합 — **이 경로를 거쳐 목표까지 가는 전체 예상 비용** |

매 단계마다 **f(n)이 가장 작은 노드를 먼저 확장**. 목표 방향으로 휴리스틱이 안내해 주기 때문에 다익스트라보다 훨씬 적은 노드를 탐색한다.

### 4. 휴리스틱 함수 — 어떻게 추정하나

격자맵에서 자주 쓰는 휴리스틱 3가지:

| 이름 | 공식 | 적합한 이동 |
|---|---|---|
| **맨해튼(Manhattan)** | h = \|dx\| + \|dy\| | 4방향 (상하좌우만) |
| **유클리드(Euclidean)** | h = √(dx² + dy²) | 자유 회전 (8방향 미만) |
| **옥타일(Octile)** | h = max(dx,dy) + (√2 − 1) · min(dx,dy) | **8방향 격자 (이 프로젝트)** |

옥타일 거리는 대각선 비용 √2 를 정확히 반영해 **8방향 격자에서 admissible 한 최선의 휴리스틱**.

이 프로젝트에서: [AStarPathfinder.cs](Assets/Scripts/Pathfinding/AStarPathfinder.cs)

```csharp
private static float Heuristic(GridNode a, GridNode b)
{
    int dx = Mathf.Abs(a.X - b.X);
    int dy = Mathf.Abs(a.Y - b.Y);
    const float D = 1f, D2 = 1.41421356f;
    return D * (dx + dy) + (D2 - 2 * D) * Mathf.Min(dx, dy);
}
```

### 5. Admissibility(허용성) — 최단 경로 보장의 조건

> **h(n) 은 절대로 실제 최단 비용을 과대평가하면 안 된다.**

이를 만족하면 A* 가 **반드시 최단 경로**를 찾는다.

- 옥타일 거리는 격자에서 **물리적으로 가능한 최단 거리** → admissible
- 직선거리(유클리드) 도 admissible (실제 경로는 항상 직선보다 길거나 같음)
- "두 배로 가깝다고 거짓말" 같은 휴리스틱은 NOT admissible → 비최적해 가능

### 6. Weighted A* — 빠른 대신 비최적

```
f(n) = g(n) + ω·h(n)   (ω > 1)
```

휴리스틱에 가중치 ω 를 곱하면 **목표 쪽으로 더 빨리 돌진**한다. 탐색 노드 수는 줄지만 최단 경로 보장은 깨진다. **속도와 최적성의 trade-off**.

- ω = 1 : 표준 A* (최단 보장)
- ω = 2 : 약 30% 빠르고 약 5% 더 긴 경로
- ω → ∞ : 그리디 베스트퍼스트 (탐색 최소, 자주 막다른 길)

### 7. 두 알고리즘 시각 비교 (이 프로젝트로 직접 확인)

Play 중에 **Tools → 배달왕 → 알고리즘 전환 A\* ↔ Dijkstra** 메뉴 클릭 → Scene 뷰에서 즉시 확인:

```
[Dijkstra]                       [A*]
  ░░░░░░░                          ░
  ░░░░░░░░░                       ░░
S░░░░░░░░░G                     S░░░░░░░G
  ░░░░░░░░░                       ░░
  ░░░░░░░                          ░

탐색 영역: 사방 부채꼴            탐색 영역: 목표 방향 집중
같은 길이의 경로 발견              같은 길이의 경로 발견
```

**경로 길이는 똑같지만 탐색한 노드 수가 다름** — A* 가 훨씬 효율적.

### 8. 시간복잡도

| 알고리즘 | 시간복잡도 | 비고 |
|---|---|---|
| Dijkstra | O((V + E) log V) | 모든 노드 탐색 |
| A* | O(b^d) (최악) | 휴리스틱이 좋을수록 b 감소 |
| A* (perfect h) | O(d) | 절대 막다른길 안 가는 이상적 경우 |

b = 평균 분기수, d = 시작-목표 거리. 휴리스틱이 정확할수록 분기수가 줄어 빨라진다.

### 9. 캡스톤에서 확장할 알고리즘

| 주차 | 알고리즘 | 핵심 아이디어 |
|---|---|---|
| 5 | **Multi-goal A*** | 픽업 + 배달 = 두 목적지 순차 처리, TSP 결합 |
| 6 | **Time Window A*** | 조리완료·약속시각 = 시간창 제약, h(n) 에 시간 페널티 |
| 7 | **D\* Lite** | 실시간 변동(교통·날씨) 대응, 변경 부분만 재탐색 |

각 주차마다 [IPathfinder.cs](Assets/Scripts/Pathfinding/IPathfinder.cs) 인터페이스를 구현한 새 클래스를 만들고, [DeliveryRider.Pathfinder](Assets/Scripts/Entities/DeliveryRider.cs) 에 할당하면 끝 — **알고리즘 swap-in/out** 구조로 설계됨.

---

## 🐙 GitHub 사용법 (처음 써보는 학생용)

### 1. Git이 뭔가요?

코드의 **변경 이력 관리 시스템**. "어제 잘 되던 게 오늘 안 됨" 같은 상황에서 되돌리거나, 여러 명이 같이 개발할 때 충돌 없이 합치는 도구. GitHub은 그 Git 저장소를 인터넷에 올려두는 곳.

### 2. 처음 한 번만 — Git 설치

#### macOS
```bash
# Xcode Command Line Tools 깔리면 git도 같이 설치됨
xcode-select --install
```

#### Windows
https://git-scm.com/download/win → 설치 (옵션은 기본값으로)

설치 확인:
```bash
git --version
# git version 2.x.x  ← 이렇게 나오면 OK
```

### 3. 본인 이름 설정 (커밋 작성자로 기록됨)

```bash
git config --global user.name "홍길동"
git config --global user.email "본인이메일@pcu.ac.kr"
```

### 4. 프로젝트 받기 (clone)

```bash
git clone https://github.com/sumilee-pcu/Astar_Rider.git
cd Astar_Rider
```

`Astar_Rider` 폴더가 생기고 그 안에 모든 코드가 들어있음.

### 5. 교수가 코드 업데이트했을 때 — 최신 받기 (pull)

수업 진행 중 교수가 새 기능 추가하면 다음 명령어로 받기:
```bash
cd Astar_Rider
git pull
```

만약 본인이 코드를 수정해 둔 게 있어서 충돌나면:
```bash
git stash         # 본인 변경사항 임시 저장
git pull          # 교수 코드 받기
git stash pop     # 임시 저장 복원 (충돌 발생 시 수동 해결)
```

### 6. 본인 작업 저장하기 (브랜치 + 커밋 + 푸시)

#### 6-1. 본인 브랜치 만들기 (필수 — main 직접 수정 X)
```bash
git checkout -b 본인이름-week3-astar
# 예: git checkout -b hong-week3-astar
```

#### 6-2. 코드 수정 → 변경사항 확인
```bash
git status        # 어떤 파일이 바뀌었는지 보기
git diff          # 자세한 변경 내용 보기
```

#### 6-3. 커밋 (변경 저장)
```bash
git add .                              # 모든 변경사항 스테이징
git commit -m "3주차: A* 휴리스틱 가중치 조정"
```

좋은 커밋 메시지 예시:
- ✅ "3주차: A* 휴리스틱 가중치 1.5 적용"
- ✅ "fix: 라이더가 벽에 끼는 버그 수정"
- ❌ "수정함" (뭐를 수정한지 모름)
- ❌ "asdf" (의미 없음)

#### 6-4. GitHub 에 푸시
```bash
git push -u origin 본인이름-week3-astar
```

GitHub 에서 본인 브랜치 확인 가능. 푸시 시 비밀번호 묻으면 **Personal Access Token** 필요 (8단계 참고).

### 7. GitHub 인증 (Personal Access Token)

GitHub 은 2021년부터 비밀번호 push 막혀서 **토큰** 필요:

1. github.com → 우상단 본인 아바타 → **Settings**
2. 좌측 맨 아래 **Developer settings**
3. **Personal access tokens → Tokens (classic)**
4. **Generate new token (classic)**
5. Note: "Astar_Rider 캡스톤", Expiration: 90 days
6. Scopes: **repo** 체크
7. **Generate token** → 화면에 표시된 토큰 즉시 복사 (다시 안 보임)

이후 `git push` 시 Username = GitHub ID, Password = **토큰 붙여넣기**.

토큰을 매번 안 묻게 하려면 (macOS):
```bash
git config --global credential.helper osxkeychain
```

또는 더 편한 방법 — **GitHub CLI 설치**:
```bash
brew install gh        # Mac
gh auth login          # 브라우저로 한 번에 인증
```

### 8. 자주 쓰는 Git 명령어 치트시트

| 명령어 | 설명 |
|---|---|
| `git status` | 현재 상태 (어떤 파일 바뀜) |
| `git diff` | 변경 내용 자세히 |
| `git add .` | 모든 변경 스테이징 |
| `git commit -m "메시지"` | 커밋 만들기 |
| `git push` | 원격에 올리기 |
| `git pull` | 원격에서 받기 |
| `git log --oneline -10` | 최근 10개 커밋 보기 |
| `git checkout -b 새브랜치` | 새 브랜치 생성 + 이동 |
| `git checkout main` | main 브랜치로 이동 |
| `git branch` | 모든 브랜치 보기 |
| `git stash` | 변경사항 임시 보관 |
| `git stash pop` | 임시 보관 복원 |

### 9. 실수했을 때

| 상황 | 명령어 |
|---|---|
| 마지막 커밋 메시지 고치고 싶음 | `git commit --amend -m "새 메시지"` |
| 마지막 커밋 통째로 취소 (변경은 유지) | `git reset HEAD~1` |
| 특정 파일을 원본으로 되돌리기 | `git checkout -- 파일명` |
| 모든 미커밋 변경사항 버리기 | `git checkout .` (주의: 복구 불가) |
| 푸시 전 잘못된 브랜치명 | `git branch -m 새이름` |

### 10. 캡스톤 워크플로우 (권장)

```
[매주 수업 시작 전]
  git checkout main
  git pull           ← 교수 최신 코드 받기

[본인 과제 작업]
  git checkout -b 본인이름-week5
  ... 코드 작성 ...
  git add .
  git commit -m "5주차: Multi-goal A* 구현"
  git push -u origin 본인이름-week5

[GitHub 에서]
  → Pull Request 생성 (교수 리뷰 받기)
  → 또는 본인 작품으로 보관만
```

### 11. 절대 하지 말 것 ⚠️

- ❌ `git push --force` (남의 작업 덮어쓰기)
- ❌ `api_keys.json` 커밋 (이 프로젝트는 .gitignore로 막혀있음)
- ❌ 비밀번호·토큰을 코드에 하드코딩
- ❌ `git add 압축파일.zip` (큰 바이너리 X — Library/ 등은 자동 제외됨)

---

## ⚙️ 핵심 기능

| | |
|---|---|
| **알고리즘 비교** | A* ↔ Dijkstra 즉시 전환, Scene 뷰에서 탐색 영역 차이 시각화 |
| **자율 AI** | 가장 가까운 주문 자동 픽업·조리대기·배달, 시간보너스 계산 |
| **실데이터** | 소상공인공단 상가정보 API로 실제 음식점 위경도 → 격자 매핑 |
| **지역 선택** | 8개 프리셋 (대전·서울·부산·대구) + 직접 좌표 입력 |
| **HUD** | 시간·점수·완료/만료·활성주문 패널·알고리즘 전환 버튼 |
| **이펙트** | 별 파티클·점수 팝업·카메라 흔들기·절차적 사운드 |

### 메뉴 구성 (Tools → 배달왕)

| 메뉴 | 용도 |
|---|---|
| **Setup Demo Scene** | 1주차 데모 — 라이더 두 지점 왕복, 알고리즘 시각화 |
| **Setup Full Game ★** | 오프라인 — 하드코딩 5개 음식점, API 키 없이도 동작 |
| **Setup 지역 선택 (실API) ⚡** | 본격 — 시작 시 지역 선택 패널, 실제 음식점 로드 |
| **알고리즘 전환 A\* ↔ Dijkstra** | Play 중에도 즉시 적용, 탐색 영역 변화 즉시 관찰 |
| **씬 정리 (모두 삭제)** | 빈 씬으로 초기화 |

---

## 📅 8주 캡스톤 학습 로드맵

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

## 📂 폴더 구조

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

## 📜 라이선스

**MIT** — [LICENSE](LICENSE) 참고

### 사용된 외부 에셋

| 에셋 | 라이선스 | 출처 |
|---|---|---|
| Tiny Town | CC0 1.0 | [Kenney.nl](https://kenney.nl/assets/tiny-town) |
| Tiny Battle | CC0 1.0 | [Kenney.nl](https://kenney.nl/assets/tiny-battle) |
| Pixel Vehicle Pack | CC0 1.0 | [Kenney.nl](https://kenney.nl/assets/pixel-vehicle-pack) |

모든 외부 에셋은 CC0 (Public Domain)으로 자유 사용·배포 가능.

### 공공데이터

- 소상공인시장진흥공단 상가(상권)정보 API — 데이터 출처 표기 시 자유 사용

---

## 🙋 문의

- 이슈: [GitHub Issues](https://github.com/sumilee-pcu/Astar_Rider/issues)
- 강의: 배재대학교 소프트웨어공학부 캡스톤 (2026-1)
