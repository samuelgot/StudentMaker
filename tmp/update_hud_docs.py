from pathlib import Path
import json
from PIL import Image, ImageChops
root=Path('C:/[C]GitHub/StudentMaker')
docs=root/'docs'
manifest=docs/'asset_generation_prompts.json'
data=json.loads(manifest.read_text(encoding='utf-8-sig'))
data['statusNavIcons']=[dict(asset='Resources/PixelIcons/'+x['key']+'.png',prompt=x['prompt'],transparent_background=True) for x in json.loads((root/'tmp/icon_manifest_addition.json').read_text(encoding='utf-8'))]
manifest.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
asset=docs/'에셋_리소스_관리.md'
old=asset.read_text(encoding='utf-8-sig')
prompts=old[old.index('## 재생성 프롬프트'):old.index('## 오늘 변경한 코드')].strip()
asset.write_text('''# 에셋 리소스 관리

갱신: 2026-12-16

이 파일에 리소스 목록과 교체 기준을 계속 갱신한다. 기획 기준은 [대학생 키우기 기획서](대학생키우기_기획서.md), 생성에 사용한 전체 프롬프트는 [asset_generation_prompts.json](asset_generation_prompts.json)에 보관한다. 아래 경로는 `Assets/StudentMaker/UIPrototype/` 기준이다.

## 캐릭터

|파일|구성|용도|
|---|---|---|
|Resources/ActivitySheets/idle_backpack.png|2×2|남자 대기|
|같은 폴더의 study / work / rest / career / class / assignment.png|각 2×2|공부·근로·휴식·진로·수업·과제|
|Resources/ActivitySheets/female_atlas_stable.png|4열×7행|여자 현재 적용본|
|Resources/ActivitySheets/female_atlas.png|4열×7행|여자 이전 원본, 복구용|

여자 행 순서는 대기·공부·근로·휴식·진로·수업·과제다. 각 행동은 4프레임, 재생 간격은 0.25초다. 남자 시트는 좌상→우상→좌하→우하 순서로 읽는다. 여자 수정본은 948×1659 RGBA이며 셀 좌표는 실수 나눗셈으로 계산한다. Point·Clamp·무압축·Mipmap 끔·알파 사용, 최대 크기 2048로 임포트한다.

선택 화면은 고른 활동의 첫 프레임을 표시한다. 공부를 고르면 공부 자세로 바뀌되 계속 움직이지 않는다. 확정 결과에서만 애니메이션을 재생한다. 여자는 `AnchoredSpriteMotion`으로 몸·발·가구를 첫 프레임에 고정하고 손·눈·소품 영역만 바꾼다. 고정 4영역과 행동 1영역을 겹치지 않게 그려 잔상을 막는다.

이번 공부 캐릭터 누락은 파괴된 Sprite가 정적 캐시에 남아 있던 문제였다. `ActivityDot`은 프레임과 텍스처의 생존 여부를 확인하고, 플레이 시작 시 캐시를 초기화한다. 여자 분할 Sprite도 원본 참조와 각 영역을 검사해 필요하면 다시 생성한다. 배열이 존재하는지만 검사하거나 파괴된 Sprite의 `rect`를 읽지 않는다.

## 활동 배경

경로: `Resources/ActivityBackgrounds/`. 성별 공용, 인물 없는 환경 이미지다.

|파일|장소|표시 시점|
|---|---|---|
|idle.png|캠퍼스|대기·일반 메뉴|
|study.png|도서관|공부|
|work.png|카페|아르바이트|
|rest.png|정원|휴식|
|career.png|세미나실|진로 특강|
|class.png|강의실|일정표 수업|
|assignment.png|노트북 작업 공간|과제·장학 신청서·공모전 준비|

배경은 모든 UI 뒤에서 종횡비를 유지해 화면을 채운다. 선택 중 중앙 본문은 흰색 불투명 면이다. 확정 결과에서는 중앙 면과 테두리를 투명하게 하고 전체 흰 덮개의 알파를 0.30에서 0.08로 낮춘다. 제목·요약·2×2 수치 카드에는 읽기용 면을 남기고 행동 캐릭터를 표시한다. 다음 선택에서 중앙 흰 면을 복원한다. 상단 두 상태 패널은 흰 불투명 면을 유지한다.

## 상태·메뉴 아이콘

경로: `Resources/PixelIcons/`. 이번에 내장 image_gen으로 생성한 투명 PNG 9종이다. 임포트는 Point·Clamp·무압축·Mipmap 끔·알파 사용, 최대 크기 256이다. 원본 PNG는 보존한다.

|파일|표현|적용 위치|
|---|---|---|
|gpa.png|파란 책·금색 장식|학점|
|health.png|빨간 하트|체력|
|stress.png|보라색 구름·번개|스트레스|
|money.png|금색 동전|자금|
|home.png|캠퍼스 건물|메인|
|schedule.png|달력|일정표|
|quests.png|체크 표시 두루마리|퀘스트|
|history.png|남색 기록장|기록|
|menu.png|금색 가로줄 세 개|메뉴|

`PixelIcons`가 리소스를 읽어 실제 텍스트 옆에 배치한다. 상단은 52, 하단은 40 디자인 단위다. 아이콘은 입력을 가로채지 않으며 메뉴 버튼 전체가 터치 영역이다. 색만으로 구분하지 않도록 이름을 함께 표시한다.

## UI 프레임과 글꼴

`Resources/PixelUI/button.png`, `panel.png`는 생성한 도트 틀이다. 9-slice로 모서리를 유지하며 크림 면·짙은 청록 글자·녹색 선택 강조를 사용한다. `PixelFrameProxy`로 틀을 레이아웃 계산에서 제외해 원본 크기 때문에 버튼이 늘어나지 않게 한다.

글꼴은 Galmuri11 일반/굵은체다. 원본은 `Fonts/Galmuri/`, TMP 비트맵은 `Resources/PixelFonts/CampusPixelKorean.asset`과 `CampusPixelKoreanBold.asset`이다. 22pt RASTER_HINTED·2048 아틀라스·Point·Bitmap 셰이더·동적 다중 아틀라스를 사용한다. 한글 이름 입력과 줄바꿈은 실제 텍스트로 처리한다. 재생성 메뉴는 `StudentMaker/Mobile/Rebuild Pixel Korean Fonts`다. 제작자 Lee Minseo(quiple), SIL OFL 1.1이며 라이선스 원문은 `Fonts/Galmuri/OFL.md`에 있다.

## 새 캐릭터 제작 기준

`Art/CharacterTemplates/male_mannequin.png`, `female_mannequin.png`와 `character_template_catalog.json`을 참조한다. 각각 1536×1024, 3열×2행이다. 열은 정면·오른쪽 측면·후면, 위 행은 기본 머리와 회색 옷, 아래 행은 머리를 뺀 긴팔·긴바지 기본형이다. 게임에서 직접 재생하는 시트가 아니라 작화 참조용이다.

새 유학생이나 행동을 만들 때 인형폼과 기존 행동 시트를 함께 참조한다. 머리색·눈 색·머리 형태·피부색·옷을 바꾸고 몸 비율·관절·발 기준선·외곽선·카메라는 유지한다. 행동은 4프레임을 기본으로 하며 필요한 손·눈·소품만 움직인다. 셀 정렬과 고정 영역을 확인한 뒤 실제 리소스로 교체한다. 여자 행동 영역이 달라지면 코드의 분할 좌표도 함께 검수한다.

## 씬·실행 파일·검증

`Scenes/Title.unity`와 `StudentLifeUI.unity` 모두 수정 UI를 저장했다. 두 씬을 다시 열어 아이콘 9개, 숨긴 상단 타이틀, 일시적 Sprite 참조 0개를 확인했다. 이전 씬은 `Scenes/Backups/`에 보관한다. 편집 미리보기 재설치는 StudentLifeUI 씬에서 `StudentMaker/Mobile/Install Mobile UI In Current Scene`을 실행한다.

최신 Windows 실행 파일: `Builds/Windows_MobileUI/StudentMaker.exe`. 이번 빌드는 성공, 오류 0건이다. 패키지 셰이더 등 기존 경고 503건은 남아 있다.

|검증|결과|자료|
|---|---|---|
|남녀 선택 자세·공부 Sprite 강제 삭제 후 복원·결과 재생|48개 통과|output/verification/sprite_hud_fix/|
|가로 화면·노치·주요 터치 영역·글꼴·결과·저장 복원|173개 통과|output/mobile_review/hud_icons/|
|여자 몸·발·가구 고정과 국소 행동|기존 98개 통과|output/verification/anchored_result/|
|1학년 1학기 16주 진행|기존 77개 통과|output/demo_first_semester/frames/|

52초 데모는 `output/demo_first_semester/대학생키우기_1학년1학기_데모.mp4`에 있다. 모바일 UI 개편 전 녹화이므로 현재 화면 확인에는 최신 검증 PNG를 사용한다. Android/iOS 실기기의 터치·키보드·회전·성능과 최종 팔레트 검수는 남아 있다.

'''+prompts+'\n',encoding='utf-8')
plan=docs/'대학생키우기_기획서.md'
old=plan.read_text(encoding='utf-8-sig')
rules=old[old.index('## 핵심 규칙'):old.index('## 캐릭터와 배경 연출')].strip()
quest=old[old.index('장학, 진로 특강'):old.index('## 이번 갱신 및 후속 작업')].strip()
plan.write_text('''# 대학생 키우기 기획서

갱신: 2026-12-16

이 문서를 기준으로 계속 수정한다. 리소스 목록과 제작 기준은 [에셋 리소스 관리](에셋_리소스_관리.md)에 둔다.

## 게임 개요와 진행

가로 모바일 화면으로 즐기는 대학생활 육성 게임이다. 매주 공부·아르바이트·휴식·진로 활동을 선택하고 학점·체력·스트레스·자금을 관리한다. 활동 기록은 학기 결산, 졸업 엔딩, 포트폴리오로 이어진다. 남녀 선택은 외형에만 영향을 주며 능력치와 보상은 같다.

타이틀 → 입학 준비 → 튜토리얼 → 주간 선택 → 결과 → 다음 주 → 학기 결산 → 다음 학기 → 졸업 → 최종 능력치·포트폴리오·이력 → 재도전 순으로 진행한다. 일반 모드는 8학기×16주, 전시 모드는 2학기×3주다.

입학 준비에서 이름(최대 12자), 성별, 전공, 목표(학업·진로·균형), 모드를 정한다. 빈 이름은 ‘대학생’, 기본 전공은 게임공학이다. 성별 선택 시 캐릭터를 바로 바꾸고 회차에 저장한다. 성별 필드가 없는 이전 저장은 남자로 읽는다. 기존 진행을 교체할 때는 게임 안의 확인창을 거친다.

'''+rules+'''

## 가로 화면 구성

기준 해상도는 1280×720이며 높이를 기준으로 확대한다. 노치와 홈 제스처 영역을 피하고 가로 양방향 회전을 지원한다. Windows에서도 같은 UI를 쓴다.

상단은 두 개의 독립된 흰 패널이다. 왼쪽은 주간 본문의 시작점과 폭에 맞추고 학점·체력·스트레스·자금을 같은 폭의 네 칸에 배치한다. 각 칸은 색상 도트 아이콘, 항목명, 현재 값으로 구성한다. 오른쪽은 캐릭터 패널 폭에 맞춘 ‘진행 정보’ 버튼이다. 인게임 상단 게임명은 표시하지 않는다. 시작 화면의 게임명은 유지한다.

중앙 왼쪽은 선택과 본문, 오른쪽은 캐릭터다. 공부·아르바이트·휴식은 큰 가로 카드로 표시하며 예상 효과를 카드 안에 쓴다. 선택 전에는 확정을 잠그고 고른 뒤 활성화한다. 확정 버튼은 스크롤 밖 아래쪽에 고정한다. 상세 설명과 일정·퀘스트 요약은 진행 정보에서 읽는다.

하단은 메인·일정표·퀘스트·기록·메뉴 다섯 버튼이다. 각 이름 앞에 건물·달력·두루마리·기록장·가로줄 도트 아이콘을 붙인다. 내 정보·결과·설정은 메뉴에서 열며 개발용 데이터 관리는 접근을 제한한다. 진행 단계에 따른 메뉴 잠금은 유지한다.

일반 버튼 높이는 84, 하단은 88, 주간 카드는 170 디자인 단위다. 844×390 에디터 화면에서 주요 터치 영역 44픽셀 이상을 확인했다. 긴 본문은 세로 스크롤, 많은 분류 탭은 가로 스와이프를 사용한다. 한글은 Galmuri11 도트 글꼴로 표시하고 텍스트 입력과 줄바꿈을 지원한다.

## 행동과 배경

공부는 도서관, 아르바이트는 카페, 휴식은 정원, 진로는 세미나실, 수업은 강의실, 과제는 노트북 작업 공간을 사용한다. 일반 대기는 캠퍼스다. 선택을 바꾸면 배경과 캐릭터의 활동 자세를 함께 바꾸되 첫 프레임으로 정지한다. 공부 선택 중에는 공부 캐릭터가 보인다. 일정표와 관련 준비 화면도 활동 환경을 미리 보여 주며 확정 전에는 능력치나 주차를 바꾸지 않는다.

확정 결과에서만 해당 행동의 4프레임을 0.25초 간격으로 재생한다. 여자 캐릭터는 몸·발·책상·의자를 고정하고 손·눈·소품만 움직인다. 남녀 모두 선택 화면으로 돌아가면 프레임과 타이머를 초기화한다. 파괴된 Sprite는 캐시에서 다시 사용하지 않고 재생성한다.

선택 중에는 중앙 흰 면을 유지한다. 결과에서는 중앙 면과 테두리를 임시로 투명하게 해 배경과 행동을 드러낸다. 결과 문장, 제목, 2×2 수치 카드에는 작은 읽기용 면을 남긴다. 다음 선택과 다른 메뉴에서는 중앙 흰 면을 복원한다. 배경과 캐릭터는 터치 입력을 가로채지 않는다.

## 퀘스트·엔딩·저장

'''+quest+'''

## 캐릭터 확장

새 유학생과 추가 행동은 남녀 인형폼 및 기존 행동 시트를 참조한다. 머리색·눈 색·머리 형태·피부색·옷은 캐릭터 설정에 맞춰 바꾸고 몸 비율·기준선·관절·카메라는 유지한다. 국적과 외형은 개별 설정으로 정한다. 인형폼은 작화 기준이며 자동 조립 기능은 아직 없다. 프레임 정렬과 움직일 영역을 검수한 뒤 게임에 적용한다.

## 구현 확인과 남은 작업

상단 두 패널, 아이콘 9종, 공부 표시와 Sprite 캐시 복구는 시작 씬과 메인 씬에 저장했다. 최신 Windows 미리보기는 `Builds/Windows_MobileUI/StudentMaker.exe`다. 빌드 성공, 오류 0건이며 기존 패키지 경고 503건이 남아 있다.

이번 남녀 캐릭터 검증 48개, 모바일 UX 검증 173개를 통과했다. Sprite 강제 삭제 후 복원, 선택 중 정지, 결과 재생, 844×390·1280×720·1920×900, 노치 모사, 주요 터치 영역, 저장·설정 복원을 확인했다. 근거는 `output/verification/sprite_hud_fix/`와 `output/mobile_review/hud_icons/`다.

기존 1학년 1학기 검증은 16주 전체를 플레이해 77개 항목을 통과했다. 공부 6회·근로 4회·휴식 5회·특강 1회, 종료 학점 4.2·체력 78·스트레스 20·자금 460,000원·진로역량 1이었다. 52초 영상은 `output/demo_first_semester/대학생키우기_1학년1학기_데모.mp4`에 보관한다. 이 영상은 모바일 UI 개편 전 기록이다.

다음 검수는 Android/iOS 실기기의 터치·키보드·회전·성능, 배경과 캐릭터의 팔레트 통일, 사운드와 전환 효과다. 새 행동을 추가할 때마다 고정 영역과 셀 정렬을 다시 확인한다.
''',encoding='utf-8')
out=root/'output/verification/sprite_hud_fix'
crop=tuple(map(int,(out/'crop.txt').read_text().split(',')))
checks=[]
for gender in ['Male','Female']:
    for state in ['none','Study','Work','Rest']:
        base=Image.open(out/f'{gender}_{state}_0.png').convert('RGBA').crop(crop)
        for i in range(1,4):
            other=Image.open(out/f'{gender}_{state}_{i}.png').convert('RGBA').crop(crop)
            assert ImageChops.difference(base,other).convert('RGB').getbbox() is None
            checks.append(f'PASS {gender} {state} sample {i}: portrait pixels unchanged')
(out/'pixel_checks.txt').write_text('\n'.join(checks)+'\n',encoding='utf-8')
print('Updated both documents and 9 icon prompts; 24 pixel comparisons passed.')
