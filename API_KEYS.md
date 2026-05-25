# API 키 발급 및 관리 가이드

> 학생 각자 본인 키 발급 → 본인 PC에만 보관 → 절대 깃에 올리지 않기

---

## 1. 왜 각자 키를 발급받아야 하나

- 공공데이터 API는 키마다 **일일 호출 한도**가 있음 (보통 10,000건/일)
- 한 사람 키를 8명이 공유하면 5교시 실습 중에 한도 초과
- 키가 노출되면 누군가 악용해 일일 한도 소진 → 다른 학생 실습 불가

→ **각자 발급 + 본인만 보관**이 원칙.

---

## 2. data.go.kr 가입과 키 발급 (10분)

### Step 1. 회원가입
1. https://www.data.go.kr/ 접속
2. 우상단 회원가입 → 일반회원 → 학교 이메일 권장
3. 가입 즉시 로그인 가능

### Step 2. 활용신청 (API별로 각각)
이 프로젝트에서 쓰는 API 3개:

| API | 검색어 | 상세페이지 URL |
|---|---|---|
| **상가(상권)정보** | `상가정보` | https://www.data.go.kr/data/15083033/openapi.do |
| **단기예보** (기상청) | `단기예보 조회서비스` | https://www.data.go.kr/data/15084084/openapi.do |
| **TourAPI 4.0** (선택) | `한국관광공사 국문관광정보` | https://www.data.go.kr/data/15101578/openapi.do |

각 페이지에서:
1. 우측 **활용신청** 버튼
2. "개발계정" 선택, 활용목적: `학교 캡스톤 프로젝트 — 길찾기 알고리즘 학습용 게임 개발`
3. 동의 후 신청 → **대부분 1시간 이내 자동승인** (메일로 알림)
4. 마이페이지 → 오픈API → 개발계정 → 해당 API 클릭 → **일반 인증키(Decoding)** 복사

### Step 3. vworld.kr (도로망용, 5분)
1. https://www.vworld.kr/dev/v4dv_apirefer_s001.do
2. 회원가입 후 → 인증키 발급 → 서비스 URL `*` 입력 (개발용)
3. 발급된 키 복사

---

## 3. 키를 프로젝트에 넣는 법

### 3-1. 템플릿 복사
```bash
cd A_rider/Assets/StreamingAssets
cp api_keys.template.json api_keys.json
```

### 3-2. `api_keys.json` 편집
```json
{
  "DataGoKr_ServiceKey": "여기에_방금_복사한_Decoding_키_붙여넣기",
  "VWorld_ApiKey": "여기에_vworld_키_붙여넣기",
  "SGIS_ConsumerKey": "",
  "SGIS_ConsumerSecret": ""
}
```

### 3-3. 동작 확인
Unity에서 Play → Console에 `[RestaurantApiService] ...` 로그가 정상이면 성공.
`api_keys.json 이 없습니다` 에러가 뜨면 파일 위치 확인.

---

## 4. 절대 하지 말 것

| ❌ 금지 | ✅ 대안 |
|---|---|
| 키를 코드에 하드코딩 (`var key = "abc123";`) | `PublicDataConfig.Load().DataGoKr_ServiceKey` |
| `api_keys.json` 을 깃에 커밋 | `.gitignore` 가 자동으로 막아둠 — `git status` 에 안 보이는 게 정상 |
| 키를 카톡·디스코드에 공유 | 각자 발급 |
| `Resources/` 폴더에 넣기 | `Resources/` 는 빌드에 평문 포함됨 → **반드시 `StreamingAssets/`** |
| Inspector에서 키를 ScriptableObject에 입력 후 커밋 | Inspector 값은 .asset 파일에 평문 저장됨 |

`.gitignore` 가 제대로 작동하는지 확인:
```bash
cd A_rider
git status   # api_keys.json 이 목록에 안 나와야 정상
```

---

## 5. 발급된 키가 동작하지 않을 때

| 증상 | 원인 | 해결 |
|---|---|---|
| `SERVICE_KEY_IS_NOT_REGISTERED_ERROR` | Encoding/Decoding 키 혼동 | **Decoding 키** 사용. Encoding 키라면 한 번 더 URL 디코드 필요 |
| `LIMITED_NUMBER_OF_SERVICE_REQUESTS_EXCEEDS_ERROR` | 일일 한도 초과 | 내일 다시 시도, 또는 운영계정 신청 (한도 ↑) |
| 응답이 XML로 옴 | `type=json` 또는 `dataType=JSON` 파라미터 누락 | URL 끝에 추가 |
| `INVALID_REQUEST_PARAMETER_ERROR` | 좌표가 한국 범위 밖, 또는 필수 파라미터 누락 | API 문서의 필수값 확인 |
| 승인 대기 중 (24시간 넘게) | 활용목적이 너무 짧거나 의심스러움 | 활용목적 더 구체적으로 다시 신청 |

---

## 6. 호출 한도 절약 팁

- `PublicDataApiClient` 가 같은 URL은 메모리 캐시 → 같은 실습 중에는 1회만 호출
- 자주 안 바뀌는 데이터(상가정보)는 한 번 받아서 `StreamingAssets/PublicData/*.json` 으로 저장 후 그걸 로드
- 실시간 데이터(날씨)만 매번 호출

---

## 7. 다음 단계

- [ ] data.go.kr 가입 + 위 3개 API 활용신청
- [ ] 1시간 후 메일 확인 → 키 발급 완료
- [ ] `api_keys.template.json` → `api_keys.json` 복사 후 키 입력
- [ ] Unity Play → Console에서 API 호출 성공 확인
- [ ] (수업) `git status` 로 `api_keys.json` 이 안 보이는지 다 같이 확인
