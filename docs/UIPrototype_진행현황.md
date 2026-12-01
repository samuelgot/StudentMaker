# 대학생 키우기 UI 프로토타입 — 진행 현황

작성일: 2026-12-01 · 프로젝트: StudentMaker (Unity 6000.6.0f1) · 대상 실행서: `StudentMaker_Claude_UnityMCP.md` (24개 화면)

## 1. 한눈에 보기

| 항목 | 상태 |
|---|---|
| Unity MCP 연결 | 정상 (에디터 응답 확인) |
| TextMesh Pro 필수 리소스 | 가져오기 요청 완료 (`Assets/TextMesh Pro/` 생성 확인) |
| C# 스크립트 작성 | 완료 (13개 파일, 약 4,000줄) |
| 컴파일 | 오류 없음 (마지막 확인 시점 기준) |
| 진입 씬 생성 | 완료 (`Assets/StudentMaker/UIPrototype/Scenes/StudentLifeUI.unity`) |
| 한글 폰트 에셋 | 생성 완료 (`KoreanUI SDF.asset`, Malgun Gothic 기반, 한글 글리프 확인) |
| 플레이 검증 | **일부만 완료**. 1차 실행에서 화면 전환 버그 발견 → 수정. 2차 검증은 중단됨 |
| 24개 화면 열람 | 미확인 (수정 후 재검증 필요) |
| 해상도·폰트 점검 (1920×1080 / 1280×720 / 1024×768) | 미실시 |
| Windows 빌드 저장·이어하기 점검 | 미실시 |

현재 상태: Unity 에디터는 **Play Mode가 켜져 있습니다** (중단된 검증 명령이 시작한 상태). 끄거나 그대로 두어도 됩니다.

## 2. 만들어진 파일

```
Assets/StudentMaker/UIPrototype/
├─ Scenes/StudentLifeUI.unity          진입 씬 (AppRoot, EventSystem, Canvas 포함)
├─ Fonts/KoreanUI SDF.asset            한글 TMP 폰트 에셋
├─ Editor/StudentLifeUIGenerator.cs    메뉴 StudentMaker > UI Prototype > Generate StudentLifeUI Scene
└─ Scripts/
   ├─ Core/
   │  ├─ Models.cs         데이터 모델 (RunState, Stats, HistoryEntry, QuestDef, CompletedRun, SaveRoot …)
   │  ├─ Rules.cs          주차·능력치 변화·학기 결산·엔딩 판정·날짜 규칙
   │  ├─ RunStore.cs       회차·퀘스트·활동 확정·졸업·승인 처리 (변경 전 스냅샷 → 저장 실패 시 복원)
   │  ├─ QuestCatalog.cs   가상 예시 4개, TXT/CSV/JSON 읽기, 행 검증, 중복·만료·URL 검사
   │  └─ SaveService.cs    persistentDataPath에 JSON 저장 (임시 파일 → 백업 → 교체)
   └─ UI/
      ├─ GameFlow.cs       화면 전환, 셸 갱신, 키보드(Tab/Esc/방향키), 설정 모달, 저장 실패 처리
      ├─ ShellBuilder.cs   Header/Nav/Content/Context/Overlay/Toast 생성 + 23개 화면 View 생성
      ├─ ScreenView.cs     화면 기반 클래스, 능력치 표 공통 로직
      ├─ UIKit.cs          버튼·선택행·데이터행·입력칸·드롭다운·스크롤 등 위젯 빌더
      ├─ Overlay.cs        모달 대화상자, 토스트, 한글 폰트 선택
      └─ Screens/
         ├─ ScreensMain.cs    01 Title, 02 Admission, 03 Tutorial, 04 Week, 05 Schedule, 06 Outcome, 22 Profile, 23 ResultsIndex
         ├─ ScreensQuest.cs   07 Quests, 08 Scholarship, 09 Career, 10 Contest, 11 Import, 12 Review, 13 Verify, 14 LinkedQuest
         └─ ScreensResult.cs  15 Semester, 16 Ending, 17 Final, 18 Portfolio, 19 History, 20 Collection, 21 Replay
```

화면 24(설정)는 별도 화면이 아니라 모달로 구현했습니다 (`GameFlow.OpenSettings`).

## 3. 화면별 구현 현황

| ID | 화면 | 코드 작성 | 열람 확인 |
|---|---|---|---|
| 01 | 타이틀 | ✅ | 미확인 |
| 02 | 입학 준비 | ✅ | 미확인 |
| 03 | 첫 주 안내 | ✅ | 미확인 |
| 04 | 주간 메인 | ✅ | 미확인 |
| 05 | 주간 일정표 | ✅ | 미확인 |
| 06 | 선택 결과 | ✅ | 미확인 |
| 07 | 학생지원 활동 목록 | ✅ | 미확인 |
| 08 | 장학금 | ✅ | 미확인 |
| 09 | 진로 특강 | ✅ | 미확인 |
| 10 | 공모전·창업 | ✅ | 미확인 |
| 11 | 공지 수집 (관리자) | ✅ | 미확인 |
| 12 | 데이터 검토 (관리자) | ✅ | 미확인 |
| 13 | 출처·기한 검증 (관리자) | ✅ | 미확인 |
| 14 | 연동 퀘스트 | ✅ | 미확인 |
| 15 | 학기 결과 | ✅ | 미확인 |
| 16 | 졸업 엔딩 | ✅ | 미확인 |
| 17 | 최종 능력치 | ✅ | 미확인 |
| 18 | 포트폴리오 | ✅ | 미확인 |
| 19 | 선택 이력 | ✅ | 미확인 |
| 20 | 엔딩 도감 | ✅ | 미확인 |
| 21 | 재도전 | ✅ | 미확인 |
| 22 | 내 정보 | ✅ | 미확인 |
| 23 | 결과 목록 | ✅ | 미확인 |
| 24 | 환경 설정 (모달) | ✅ | 미확인 |

"열람 확인"은 Play Mode에서 해당 화면을 실제로 열어 예외 없이 그려지는지 본 것입니다. 1차 실행에서 2개(타이틀·입학)만 열렸고 나머지는 예외로 실패했습니다 (아래 5번 참고).

## 4. 검증 결과

### 4-1. 1차 기능 검증 (Play Mode, 전시 모드 기준 실행)

PASS (통과):

- 새 회차 생성 후 초기값 학점 3.0 / 체력 100 / 스트레스 0 / 자금 300,000원
- 공부 1회 확정 → 학점 3.2 / 체력 90 / 스트레스 10 / 300,000원
- 같은 주 두 번째 확정 차단 (기록 1건 유지)
- 다음 주 → 주차 +1
- 장학 퀘스트 수락 후 공부 1회로 완료, 완료 후 재수락 차단
- 특강: 체력 −5, 진로역량 +1 (80 → 75, 0 → 1)
- 저장 후 재로드 시 상태 동일
- 공지 파일 읽기
  - 내장 CSV 샘플: 6행 중 정상 2행, 오류 행은 개별 표시
  - TXT(탭 구분) 1행 정상 처리
  - JSON `{"items":[...]}` 1행 정상 처리
  - 헤더 누락 → 배치 거부
  - 없는 파일 경로 → 배치 거부

FAIL 또는 미확정 — **테스트 설계 오류**(코드 버그 아님):

- 공모전 3회 공부 완료, 저장 실패 롤백, 학기 종료·졸업, 도감 해금 확인이 실패했습니다.
- 원인: 1차 테스트를 전시 모드(주 3회)로 돌렸는데, 특강까지 진행하면 3주차에서 이미 학기가 끝났습니다. 이후 명령이 막힌 것입니다.
- 이 항목들은 **기본 모드(16주)** 로 다시 돌려야 합니다. 2차 검증 스크립트는 준비됐지만 실행 전에 중단되었습니다.

### 4-2. 화면 열람 검증 — 버그 발견 및 수정

- 증상: 타이틀·입학 외 모든 화면 열기에서 `NullReferenceException`.
- 원인: 직렬화된 `GameFlow.views` 목록에서 대부분 참조가 null이 되었습니다. 실제 화면 컴포넌트(ScreenHost 아래 23개)는 정상입니다.
- 조치: 시작 시 ScreenHost 아래 컴포넌트에서 목록을 다시 수집하도록 수정 (`GameFlow.RefreshViewList`).
- **상태: 수정은 적용됐지만 재검증은 하지 못했습니다.**

### 4-3. 씬 생성 시 경고

- 생성 과정에서 "LiberationSans SDF 폰트에 한글 없음" 경고가 많이 나왔습니다. 텍스트를 만들 때 폰트를 바꾸기 전에 기본 폰트가 먼저 적용되어 생긴 경고입니다.
- 확인 결과, 저장된 씬의 텍스트(`GameTitle` 등)는 모두 한글 폰트를 사용합니다. 기본 폰트를 쓰는 텍스트는 없습니다. 기능에는 영향이 없습니다.

## 5. 알려진 문제·미확정 사항

1. **화면 열람 재검증 필요** — 4-2의 수정이 실제로 해결했는지 확인해야 합니다.
2. **2차 기능 검증 미실행** — 기본 모드 16주 진행, 공모전 완료, 저장 실패 롤백, 학기·졸업·엔딩, 도감 해금을 다시 돌려야 합니다.
3. **Play Mode 상태** — 현재 켜져 있습니다.
4. **실행서와 다른 점 (의도한 편차)**
   - 실행서는 프리팹(StatCell, NavButton 등)을 권장했지만, 지금은 코드로 위젯을 만듭니다. 프리팹 참조 필드는 있고 비어 있으면 코드 생성으로 대체됩니다.
   - 실행서 5장의 "입학 시 학점 30"과 8장 인수 검사의 "학점 3.2"는 맞습니다. 입학 값 3.0에서 공부 1회 후 3.2가 되기 때문입니다.
   - 실행서의 "전시 모드 3주×2학기"는 구현에 반영했습니다.
5. **1024×768, 1280×720 레이아웃 미검증** — 좁은 화면용 폭 축소(좌측 180, 우측 270)만 코드에 있습니다.
6. **글자 크기 115% 미검증**.
7. **Windows 빌드 저장·이어하기 미검증**.
8. **관리자 화면(11~13)** — `-admin` 실행 옵션 또는 개발 빌드에서만 보이도록 했습니다. 실제로 노출되는지 확인 필요.
9. **Git 커밋 없음** — 실행서에 따라 커밋·푸시는 하지 않았습니다. 현재 변경 파일이 많이 섞여 있습니다 (아래 6번).

## 6. Git 상태 참고

`git status` 기준으로 이 작업과 무관한 변경도 있습니다. 커밋 전에 나눠서 확인하는 것을 권장합니다.

- 이번 작업으로 생긴 것: `Assets/StudentMaker/`, `Assets/TextMesh Pro/`, `Assets/StudentMaker.meta`
- Unity가 자동으로 바꾼 설정 파일: `ProjectSettings/EditorBuildSettings.asset`, `ProjectSettings/QualitySettings.asset`, `ProjectSettings/SceneTemplateSettings.json`
- 작업 전부터 수정돼 있던 파일: `UniversalRenderPipelineGlobalSettings.asset`, `ShaderGraphSettings.asset`, `ProjectAuditorSettings.asset`, `iet-framework/Settings.json`

## 7. 다음 단계

1. Play Mode를 끄고 컴파일 오류가 없는지 확인
2. 2차 기능 검증 실행 (기본 모드 16주 → 학기·졸업, 전시 모드로 도감 비교)
3. 24개 화면을 모두 열어 예외 없는지 확인, 필요하면 스크린샷으로 겹침 확인
4. 1920×1080, 1280×720, 1024×768 해상도 점검
5. Windows 빌드에서 저장·이어하기 점검
6. 결과를 바탕으로 이 문서 갱신
