from pathlib import Path

root=Path('C:/[C]GitHub/StudentMaker');docs=root/'docs'
asset=docs/'에셋_리소스_관리.md'
s=asset.read_text(encoding='utf-8')
overview='''## 실제 적용을 먼저 보기

원본 시트만으로 구분하기 어려운 재생 방식과 UI 적용 결과를 먼저 보여 준다. GIF는 현재 Unity UI의 문서용 테스트 회차에서 촬영한 화면으로 만들었다. 진행 상태를 메모리에서 구성했으며 실제 저장·설정 파일은 변경하지 않았다. 전체 학기 완주나 새 기능 검증을 뜻하는 자료는 아니다.

### 기본틀 → 완성 캐릭터 → 게임 적용

![여자 근로 기본틀에서 완성 캐릭터와 실제 게임 적용까지](media/work_asset_pipeline.png)

왼쪽은 새로 생성한 근로 기본틀, 가운데는 그 기본틀로 만든 원화, 오른쪽은 실제 결과 화면의 캐릭터 영역이다. 원화와 적용 화면의 차이를 같은 줄에서 비교할 수 있다.

### 실제 애니메이션 확대 — GIF

|남녀 근로 비교|공부·휴식 비교|
|---|---|
|![남녀 근로 고정 카운터와 추출 수증기 애니메이션](media/work_comparison.gif)|![여자 공부 필기와 휴식 눈 깜빡임 애니메이션](media/study_rest.gif)|
|몸·카운터·머신은 고정하고 효과만 움직인다. 약 2초 반복.|공부의 필기와 휴식의 작은 움직임을 실제 결과 화면에서 확대했다. 약 2초 반복.|
|[근로 전체 정지 화면](media/play_work_result.png)|[공부 전체 정지 화면](media/play_study_result.png) · [휴식 전체 정지 화면](media/play_rest_result.png)|

GIF는 움직임을 확인하는 용도다. 원본 색상·투명도·프레임 경계를 검수할 때는 아래 PNG 원본과 정지 화면을 사용한다. GIF가 재생되지 않는 뷰어에서는 같은 행의 정지 화면을 열면 된다.

<details>
<summary>선택 → 결과 → 다음 선택 전체 흐름 GIF 펼치기 · 약 13초</summary>

![공부 근로 휴식의 선택 결과와 흰 패널 복원 흐름](media/play_flow.gif)

공부·근로·휴식 순으로 선택 미리보기, 결과 화면, 다음 선택 화면을 보여 준다. 아래 설명띠로 현재 단계를 구분한다. 결과에서 중앙 배경이 드러나고 다음 선택에서 흰 패널이 돌아오는 것을 확인한다. [선택 정지 화면](media/play_selection.png) · [복원된 다음 선택 화면](media/play_restored.png)

</details>

'''
if '## 실제 적용을 먼저 보기' not in s:
    s=s.replace('## 캐릭터\n',overview+'## 캐릭터\n',1)
s=s.replace('## 실제 에셋 이미지\n','## 실제 에셋 이미지\n\n긴 원본 이미지는 분류별로 접어 두었다. 아래 제목을 펼쳐 원본을 확인한다. 현재 사용하는 이미지 43개는 모두 유지한다.\n',1)
groups=[('### 남녀 행동 원본 비교','남녀 일반 행동 원본 12장'),('### 현재 근로 리소스','현재 근로 기본틀·완성 포즈·수증기 원본 5장'),('### 공통 인형폼과 행동별 기본틀','공통 인형폼·행동별 기본틀 8장'),('### 활동 배경 7종','활동 배경 원본 7장'),('### 상태·메뉴 도트 아이콘','상태·메뉴 아이콘 원본 9장'),('### 도트 UI 틀','버튼·패널 틀 원본 2장'),('### 실제 게임 적용 화면','전체 해상도 실제 적용 화면 2장')]
for index,(heading,label) in enumerate(groups):
    start=s.index(heading)
    end=s.index(groups[index+1][0],start) if index+1<len(groups) else s.index('## 이전 제작 프롬프트 기록',start)
    block=s[start:end]
    if '<summary>'+label not in block:
        body=block[len(heading):].strip()
        block=heading+'\n\n<details>\n<summary>'+label+' 펼치기</summary>\n\n'+body+'\n\n</details>\n\n'
        s=s[:start]+block+s[end:]
s=s.replace('![남자 근로 결과 실제 화면](../output/verification/work_station_fixed/Male_work_1.png)','![공부 결과 실제 화면](media/play_study_result.png)')
s=s.replace('![여자 근로 결과 실제 화면](../output/verification/work_station_fixed/Female_work_2.png)','![여자 근로 결과 실제 화면](media/play_work_result.png)')
s=s.replace('다음은 수정된 근로 원화·도트 UI·글꼴·결과 배경이 함께 표시된 실제 Unity 플레이 캡처다.','다음은 현재 공부·근로 원화, 도트 UI·글꼴·결과 배경이 함께 표시된 실제 Unity UI 캡처다. 문서용 테스트 회차에서 촬영했다.')
marker='### 이전 여자 아틀라스 편집 기록 (현재 제작에는 사용하지 않음)'
if '<summary>이전 아틀라스·배경 제작 프롬프트 기록' not in s:
    s=s.replace(marker,'<details>\n<summary>이전 아틀라스·배경 제작 프롬프트 기록 펼치기</summary>\n\n'+marker,1).rstrip()+'\n\n</details>\n'
media_note='''### 문서 미디어 관리

공통 미디어는 `docs/media/`에 저장하고 두 문서가 같은 파일을 참조한다. `play_flow.gif`는 전체 UI 흐름, `work_comparison.gif`와 `study_rest.gif`는 실제 캐릭터 패널을 나란히 놓은 비교다. `work_asset_pipeline.png`는 원본 기본틀·완성 원화·실제 캡처를 배치한 설명 그림이다. 게임 에셋 자체를 수정한 이미지는 아니다.

원본 캡처 60장은 `output/documentation_capture/current/`, 저장·설정 불변 확인은 같은 폴더의 `save_restore.txt`에 있다. GIF의 프레임 수·재생 시간·용량·출처는 [media_manifest.json](media/media_manifest.json)에 기록했다. PNG는 전체 해상도로 보관하고 GIF만 문서 표시 크기로 줄였다. 이 문서 갱신에서는 게임 코드·원화·실행 파일을 변경하지 않았다.

'''
s=s.replace('## 이전 제작 프롬프트 기록',media_note+'## 이전 제작 프롬프트 기록',1)
asset.write_text(s,encoding='utf-8')

path=docs/'대학생키우기_기획서.md';s=path.read_text(encoding='utf-8')
s=s.replace('문서 버전: 2.0','문서 버전: 2.1',1)
intro='''### 시각 자료 읽는 순서

|확인할 내용|문서 위치|자료|
|---|---|---|
|선택·결과·다음 선택의 전체 흐름|4.1절|약 13초 전체 UI GIF|
|작은 화면의 글자·상태값·버튼 배치|10.3절|전체 해상도 선택·결과 PNG|
|근로 고정 카운터와 일반 행동의 차이|11.1절|실제 패널 비교 GIF 2종|
|기본틀부터 게임에 적용하기까지|12장|기본틀·완성 원화·적용 화면 비교|

GIF는 현재 Unity UI에서 메모리상의 문서용 테스트 회차를 구성해 촬영했다. 실제 저장·설정은 변경하지 않았다. 움직임 설명용으로 사용하며 전체 학기 완주·저장 처리 시험과는 구분한다. GIF가 재생되지 않는 뷰어를 위해 같은 절에 정지 화면 링크를 둔다. PNG는 전체 해상도, GIF는 표시 크기와 용량을 줄인 비교 자료다.

'''
s=s.replace('## 목차\n',intro+'## 목차\n',1)
flow='''#### 현재 UI로 보는 선택·결과·복귀 — GIF

![공부 아르바이트 휴식의 선택 결과와 다음 선택 실제 화면 흐름](media/play_flow.gif)

**볼 부분:** 선택 카드와 예상 효과 → 확정 결과의 수치·배경·행동 → 다음 선택의 흰 패널 복원. 화면 아래 설명띠로 현재 단계를 구분한다. 공부·근로·휴식을 순서대로 보여 주는 약 13초 반복이며, 같은 상태를 계속 읽으려면 [선택 화면](media/play_selection.png), [공부 결과](media/play_study_result.png), [복원 화면](media/play_restored.png)을 연다. 캡처는 UI 설명용 테스트 상태이며 아래 데이터 흐름의 저장 성공·실패 처리를 검증하는 자료는 아니다.

'''
s=s.replace('```mermaid\nflowchart TD',flow+'```mermaid\nflowchart TD',1)
start=s.index('### 10.3 실제 적용 화면')
end=s.index('## 11. 캐릭터·배경·애니메이션',start)
s=s[:start]+'''### 10.3 실제 적용 화면

#### 선택 중 — 흰 패널과 읽기 중심 배치

![현재 가로 UI에서 공부를 선택한 실제 화면](media/play_selection.png)

상단 왼쪽에는 네 상태값이 같은 폭으로 놓이고, 오른쪽에는 진행 정보가 있다. 중앙 선택 카드는 예상 효과를 표시하며, 오른쪽 캐릭터는 공부 자세의 첫 프레임으로 정지한다. 확정 버튼은 본문 스크롤 밖에 남고 하단 아이콘과 이름으로 메뉴를 구분한다.

#### 결과 — 배경과 행동을 드러내는 배치

![현재 가로 UI에서 공부 결과를 표시한 실제 화면](media/play_study_result.png)

선택한 활동의 결과 문장과 실제 전후 값을 표시한다. 중앙 큰 흰 면은 사라지고 제목·요약·2×2 수치 카드만 읽기용 면을 남긴다. 중앙과 오른쪽 캐릭터는 같은 활동을 보여 준다. 다음 선택으로 돌아가면 [흰 패널을 복원한 화면](media/play_restored.png)으로 전환한다. 이 변화의 연속 동작은 4.1절 GIF에서 확인한다.

''' +s[end:]
comparison='''#### 실제 결과 화면에서 확대해 보는 애니메이션 — GIF

|남녀 근로: 고정 원화 + 효과|공부·휴식: 일반 행동 프레임|
|---|---|
|![남녀 근로의 카운터 고정과 수증기 효과 비교 GIF](media/work_comparison.gif)|![공부 필기와 휴식 눈 깜빡임의 실제 패널 GIF](media/study_rest.gif)|
|카운터·머신·몸 크기는 같게 유지하고 컵 위 효과만 변한다.|공부의 작은 필기 동작과 휴식의 눈 깜빡임을 비교한다.|
|[근로 전체 PNG](media/play_work_result.png)|[공부 전체 PNG](media/play_study_result.png) · [휴식 전체 PNG](media/play_rest_result.png)|

두 GIF는 실제 1280×720 결과 캡처에서 캐릭터 패널만 같은 범위로 잘라 나란히 놓았다. 약 0.25초 간격의 8개 캡처를 2초로 반복한다. GIF의 256색 변환 때문에 색·알파 검수는 원본 PNG로 하고, 동작·고정 범위 비교는 GIF로 확인한다.

'''
s=s.replace('### 11.2 환경 매핑',comparison+'### 11.2 환경 매핑',1)
pipeline='''### 기본틀·완성 원화·게임 적용 비교

![여자 근로 기본틀에서 완성 에셋과 실제 게임 적용으로 이어지는 과정](media/work_asset_pipeline.png)

왼쪽 기본틀에서 몸 비율·팔·발·카운터·머신의 배치를 정한 뒤 가운데 완성 캐릭터에 머리와 의복을 적용했다. 오른쪽은 그 원화가 결과 화면에 표시된 실제 캡처다. 이 자료는 제작 단계의 연결을 보여 주며, 원본 에셋과 생성 프롬프트는 에셋 문서에서 확인한다.

'''
s=s.replace('## 13. 시스템 구조와 모듈 책임',pipeline+'## 13. 시스템 구조와 모듈 책임',1)
note='''### 17.4 문서용 촬영 자료

이번 문서 미디어는 `output/documentation_capture/current/`의 실제 Unity UI 캡처 60장으로 제작했다. 남녀 각 공부·근로·휴식의 선택 1장, 결과 8장, 복귀 1장을 기록했다. 테스트 회차의 상태는 메모리에서 구성했고 촬영 후 복원했다. 저장·설정 파일 6개의 존재 여부와 바이트가 촬영 전후 일치함을 확인했다. 이 자료를 기존 기능 인수 시험의 새 통과 건수에 합산하지 않는다.

두 문서의 GIF·PNG는 `docs/media/`에서 공유하며 [미디어 목록](media/media_manifest.json)에 출처·재생 시간·크기를 기록한다. 이번 작업은 문서·설명용 미디어 갱신이며 게임 원화·규칙·실행 파일의 변경은 없다.

'''
s=s.replace('## 18. 캡스톤 개발 계획·역할·산출물',note+'## 18. 캡스톤 개발 계획·역할·산출물',1)
path.write_text(s,encoding='utf-8')
print('Updated both existing documents with shared GIFs, full-resolution stills and asset application comparison.')
