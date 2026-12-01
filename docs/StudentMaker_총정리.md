# 대학생 키우기 (StudentMaker) 총정리

작성 기준: 2026-12-01. Unity 6000.6.0f1, uGUI + TextMeshPro, 새 Input System.
목적: GPT에 첨부해 현재 상태를 공유하고, 다음 업데이트 방향을 정하기 위한 문서.

---

## 1. 한눈에 보기

| 항목 | 현재 상태 |
|---|---|
| 게임 형태 | 주간 활동 선택(공부·아르바이트·휴식·특강)을 반복해 학기·졸업 엔딩까지 가는 UI 프로토타입 |
| 화면 | 명세 24개 화면 구현 (23개 화면 + 설정 모달) |
| 모드 | 기본 모드 4년 × 2학기 × 16주 / 체험 모드 2학기 × 3주 |
| 엔딩 | 6종 판정 로직 구현 |
| 데이터 가져오기 | 로컬 TXT·CSV·JSON 공고 파일 가져오기 → 검토 → 원문 대조 확인 흐름 |
| 저장 | 로컬 JSON 저장, 원자적 쓰기(.tmp/.bak), 이어하기 |
| 도트 애니메이션 | 오른쪽 열 하단 정사각형 영역에 활동 상태별 스프라이트 재생 |
| 화면 설정 | 전체 화면 / 창 1280×720 / 1600×900 / 1920×1080(기본) / 2560×1440, 글자 크기 100·115% |
| 빌드 | Windows exe 빌드 성공, 타이틀 시작·종료 및 창 크기 적용 확인 |
| 미완료 | exe 기준 입학→엔딩→재시작→종료 전체 플레이 검증, 일부 해상도·스크롤 검증 |

---

## 2. 화면 구성 (24개)

공통 셸: 상단 헤더(제목·학점·체력·스트레스·돈) / 왼쪽 내비게이션(메인·일정표·내 정보·퀘스트·기록·결과·데이터 관리, 설정) / 가운데 본문 / 오른쪽 열(안내 / 진행 정보 패널 + 활동 도트 정사각형) / 모달·토스트.

| 번호 | 화면 | 구현 파일 (Scripts/UI/Screens) |
|---|---|---|
| 01 | 타이틀 | TitleView.cs |
| 02 | 입학 준비 | AdmissionView.cs |
| 03 | 첫 주 튜토리얼 | TutorialView.cs |
| 04 | 주간 메인 (활동 선택) | WeekView.cs |
| 05 | 일정표 | ScheduleView.cs |
| 06 | 선택 결과 (확정 후) | OutcomeView.cs |
| 07 | 퀘스트 목록 | QuestsView.cs |
| 08 | 장학금 | ScholarshipView.cs |
| 09 | 진로 특강 | CareerView.cs |
| 10 | 공모전 | ContestView.cs |
| 11 | 데이터 가져오기 | ImportView.cs |
| 12 | 검토 | ReviewView.cs |
| 13 | 원문 대조 확인 | VerifyView.cs |
| 14 | 연동 퀘스트 | LinkedQuestView.cs |
| 15 | 학기 결과 | SemesterView.cs |
| 16 | 졸업 엔딩 | EndingView.cs |
| 17 | 최종 결과 | FinalView.cs |
| 18 | 포트폴리오 | PortfolioView.cs |
| 19 | 기록 (이력) | HistoryView.cs |
| 20 | 엔딩 도감 | CollectionView.cs |
| 21 | 다시 보기(리플레이) | ReplayView.cs |
| 22 | 내 정보 | ProfileView.cs |
| 23 | 결과 목록 | ResultsIndexView.cs |
| 24 | 환경 설정 (모달) | GameFlow.OpenSettings |

보조 파일: QuestUI.cs(퀘스트 카드 공통), RunView.cs, ModalHost.cs(모달), Toast.cs(알림), FontService.cs(폰트), UIKit.cs(위젯 생성), UIPrefabLibrary.cs, ShellBuilder.cs(셸·화면 골격 생성), GameFlow.cs(화면 전환·셸 갱신·설정).

---

## 3. 게임 규칙 (Rules.cs / RunStore.cs)

**시작값:** 학점 3.0, 체력 100, 스트레스 0, 돈 300,000원, 진로 0.

**주간 활동 효과 (확정 시 1회)**

| 활동 | 학점 | 체력 | 스트레스 | 돈 | 진로 |
|---|---|---|---|---|---|
| 공부 | +0.2 | −10 | +10 | 0 | 0 |
| 아르바이트 | 0 | −8 | +5 | +40,000 | 0 |
| 휴식 | 0 | +15 | −12 | 0 | 0 |
| 특강 | 0 | −5 | 0 | 0 | +1 |

- 활동은 주당 1회 확정. 선택 중에는 예상 변화만 표시, 확정해야 반영.
- 확정 후 취소는 불가, 다음 주로 진행해야 다음 선택 가능.

**엔딩 판정 순서:** 03 게임 개발 (게임 전공 + 공모전 + 진로 1 이상) → 04 공모전 → 02 학점 3.8 이상 → 05 진로 2 이상 → 06 돈 450,000원 이상 → 01 기본.

**목표 (학기 결과 안내 기준):** 학업(학기 평균 학점 3.5 이상), 진로(해당 학기 특강 1회 이상), 균형(학기 종료 체력 60 이상 & 스트레스 50 이하).

**퀘스트:** 장학금(공부 목표), 진로 특강, 공모전, 연동 퀘스트. 전부 샘플 데이터이며 링크는 example.org 예시.

---

## 4. 데이터 가져오기

- 지원 형식: TXT(탭), CSV(따옴표 이스케이프 포함), JSON(`{"items":[...]}`).
- 행 검증: 필수 필드, 카테고리, 목표 활동, 목표 횟수, 마감일, 중복 ID, 만료 여부, HTTPS 링크만 허용.
- 흐름: 가져오기 → 검토(유효·오류 행 구분) → 원문 대조 확인 → 승인 후 퀘스트 목록에 반영.

---

## 5. 저장·불러오기

- 경로: `persistentDataPath/StudentMakerUI/save_v1.json`, 설정은 `settings_v1.json`.
- 쓰기: `.tmp` 작성 → 기존 파일을 `.bak`로 이동 → 교체. 실패 시 테스트 훅(SimulateFailureOnce)으로 롤백 확인.
- 활동 확정은 스냅샷을 두고 실패하면 롤백(RunStore.Transact).
- 이어하기, 회차 교체(진행 중 회차 교체 시 확인 창, 완료 회차·도감은 유지), 졸업 기록 중복 방지(runId).

---

## 6. 활동 도트 애니메이션 (이번 단계 추가)

- 위치: 오른쪽 열 하단 고정 정사각형. 안내 패널 위에 위치하고, 높이가 부족하면 안내 패널을 먼저 줄이고 정사각형은 비율을 유지하며 줄임.
- 재생: 2×2 시트 4프레임, 프레임당 0.25초 반복, Point 필터(픽셀 아트 선명 유지).
- 상태 연결: 확정된 활동이 있는 결과 화면에서만 해당 애니메이션, 그 밖(선택 중·다음 주 이동 후·타이틀)은 대기.
  - 공부 → study.png (필기하는 학생)
  - 아르바이트 → work.png (카페 알바)
  - 휴식 → rest.png (안락의자)
  - 특강 → career.png (진로 강연)
  - 대기 → idle_backpack.png
  - 수업(class.png), 과제(assignment.png): 시트만 로드되어 있고 아직 연결된 게임 활동 없음

---

## 7. 화면 설정 (이번 단계 추가)

- 설정 → 화면: 전체 화면(모니터 해상도), 창 1280×720, 1600×900, 1920×1080(기본), 2560×1440.
- 글자 크기: 100% / 115%.
- 저장 키: `fullscreen`, `windowWidth`, `windowHeight`, `fontScalePercent`. 기본 1920×1080 창 모드.
- 전체 화면을 골라도 마지막 창 크기는 보존.

---

## 8. 에셋과 리소스

| 종류 | 위치 | 내용 |
|---|---|---|
| 활동 스프라이트 시트 7종 | UIPrototype/Resources/ActivitySheets/ | 1254×1254, 2×2 4프레임 투명 PNG. 런타임 로드 |
| 한글 폰트 | UIPrototype/Fonts/KoreanUI SDF v3.asset | 맑은 고딕 기반 TMP SDF, 글리프 535개 포함 |
| 씬 | UIPrototype/Scenes/StudentLifeUI.unity | 생성기로 생성. AppRoot, EventSystem, Canvas, Main Camera |
| UI 목업 참고 이미지 | 원본 ZIP의 UI_Mockups 폴더 (30종) | 프로젝트 내 미포함. 화면 설계 참고용 |

원본 에셋 ZIP: `C:\Users\USER\Downloads\StudentMaker_All_Assets.zip` (Spritesheets 7종, UI_Mockups 30종).

---

## 9. 코드 구조

```
UIPrototype/
  Scripts/Core/   Models.cs, Rules.cs, RunStore.cs, SaveService.cs, QuestCatalog.cs
  Scripts/UI/     GameFlow.cs, ShellBuilder.cs, UIKit.cs, ScreenView.cs, ModalHost.cs,
                  Toast.cs, FontService.cs, UIPrefabLibrary.cs, WidgetRefs.cs, FontTag.cs, ActivityDot.cs
  Scripts/UI/Screens/   화면별 View 24개 파일 (한 파일 = 한 클래스)
  Scripts/Demo/   DemoRecorder.cs (플레이 녹화용 자동 클릭 스크립트)
  Editor/         StudentLifeUIGenerator.cs (씬·폰트 생성, 메뉴: StudentMaker/UI Prototype)
  Resources/ActivitySheets/   도트 스프라이트 시트
  Fonts/, Scenes/
```

- 설계 원칙: 능력치 변경은 RunStore만 수행, 화면은 표시만 담당. 셸·화면 골격은 ShellBuilder가 생성하고 에디터 생성기와 런타임이 같은 코드를 씀.
- 주의: MonoBehaviour 클래스명과 파일명이 다르면 씬 컴포넌트가 깨져 exe가 실행 직후 종료됨 (이번 빌드 문제의 원인). 클래스마다 파일을 나눴음.

---

## 10. 검증 결과

| 항목 | 결과 |
|---|---|
| Unity Play Mode 전체 흐름 (타이틀→엔딩→재시작→종료) | 통과 (스크립트 클릭 기준, 이전 단계) |
| 한글 글자 깨짐 | 해결 (폰트 v3, 글리프 535개) |
| 토스트·버튼 겹침, 필터 줄바꿈 | 해결 |
| exe 실행 (타이틀 시작, 종료 확인 창) | 통과 |
| exe 입학→1학기 11주차 진행, 장학금 퀘스트 수락 | 통과 (로그 오류 없음) |
| 도트 상태 전이 (대기→공부/근로 확정→다음 주 대기) | Play Mode 통과 |
| 설정 모달 재열기 NullReference | 발견 후 수정, exe에서 재확인 |
| 창 크기: 기본 1920×1080 / 2560×1440 창 / 전체 화면 | exe 확인 (설정 파일 직접 작성 및 모달 적용) |
| 설정 모달 클릭으로 창 크기 변경 | exe 확인 (2560×1440 ↔ 1920×1080) |

---

## 11. 알려진 문제와 미검증 항목

**미검증**
- exe에서 학기 결과 → 졸업 엔딩 → 재시작 → 종료 전체 흐름 (11주차까지만 확인).
- 작은 창(1280×720)과 4:3 화면에서의 레이아웃, 안내 패널 스크롤 시 도트 위치 유지.
- 프레임 재생 속도 육안 확인, 아르바이트 선택 후 취소 시 도트 동작의 실제 클릭 확인.
- 관리자 화면(11~13) 실제 조작.
- 전체 화면 전환의 exe 클릭 확인 (설정 파일 방식으로는 확인함).

**밸런스 의문**
- 공부만 반복하면 11주차에 체력 0, 스트레스 100이 됨. 체력 0에서의 처리(강제 휴식 등)가 정의되어 있는지 확인 필요.

**구조적 한계**
- 수업·과제 도트 시트는 연결할 게임 활동이 없음.
- Unity 편집기 Game 뷰는 해상도 변경을 무시함. 창 크기 확인은 exe 빌드로만 가능.

**정리 필요**
- 빌드 폴더: `C:\GitHub\StudentLife_Build`, `_Build2`, `_Build3`, `_Build4`는 깨진 빌드. 삭제 여부 미정.
- `C:\GitHub\StudentLife_Final`: 화면 설정 기능 추가 전 빌드(창 1920×1080 고정).
- `C:\GitHub\StudentLife_Res`: 화면 설정 반영 최신 빌드.
- `docs/UIPrototype_진행현황.md`: 최신 상태 미반영 (도트, 설정, exe 검증 결과 갱신 필요).
- `docs/gameplay_demo.mp4`: 최종 exe가 아니라 편집기 Play Mode 녹화 기준.

**테스트 데이터**
- 편집기 Play 테스트에서 세이브가 여러 번 초기화됨. 실제 플레이 데이터가 필요하면 다시 만들어야 함.

---

## 12. 빌드

| 결과물 | 경로 | 비고 |
|---|---|---|
| 1차 최종 빌드 | `C:\GitHub\StudentLife_Final\StudentLife.exe` | 화면 설정 추가 전 |
| 최신 빌드 | `C:\GitHub\StudentLife_Res\StudentLife.exe` | 화면 설정·설정 모달 수정 반영 |

빌드 방법: 편집기에서 BuildPipeline.BuildPlayer, 대상 StandaloneWindows64, 씬은 EditorBuildSettings의 활성 씬 (StudentLifeUI.unity 1개).

---

## 13. 업데이트 후보 (GPT와 방향 정할 때 참고)

1. **게임 밸런스**: 체력·스트레스 한계 처리, 활동별 수치 재조정, 엔딩 조건 재검토.
2. **활동 확장**: 수업·과제 활동 추가 (도트 시트 연결 완료 상태). 학기 과제·시험 이벤트 추가 가능.
3. **화면 완성도**: 작은 창·4:3 레이아웃 검증, 도트 영역 크기 세부 조정, 안내 패널 디자인 정리.
4. **플레이 검증 자동화**: DemoRecorder처럼 exe에서 클릭 시나리오를 돌려 엔딩까지 검증하는 체계.
5. **데이터 연동**: 실제 공고 데이터 연결 방식 (현재는 샘플), 가져오기 검증 규칙 확장.
6. **저장 안정성**: 다중 세이브 슬롯, 세이브 손상 복구 UI.
7. **정리 작업**: 깨진 빌드 폴더 삭제, 진행현황 문서 갱신, 데모 녹화 재촬영 (최종 exe 기준).

---

## 14. GPT에 물어볼 질문 예시

- 체력 0 / 스트레스 100 상태의 처리 방식으로 무엇이 적절한가?
- 수업·과제 활동을 넣을 때 능력치 수치와 엔딩 조건을 어떻게 잡을 것인가?
- 작은 창에서 안내 패널과 도트 정사각형의 우선순위를 어떻게 정할 것인가?
- 플레이 검증을 자동화할 때 exe 클릭 방식 대신 쓸 수 있는 방법이 있는가?
