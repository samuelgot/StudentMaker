from pathlib import Path
from PIL import Image
import json, hashlib
root=Path('C:/[C]GitHub/StudentMaker'); base=root/'Assets/StudentMaker/UIPrototype'
generation=json.loads((root/'tmp/female_rig_generation.json').read_text(encoding='utf-8'))
manifest=root/'docs/asset_generation_prompts.json'
data=json.loads(manifest.read_text(encoding='utf-8-sig'))
data['femaleMannequinV2']={'tool':'built-in image_gen','transparent_background':True,'base':{'asset':'Art/CharacterTemplates/female_mannequin.png','prompt':generation['basePrompt'],'reference':'Art/CharacterTemplates/male_mannequin.png'},'actions':[]}
catalog_path=base/'Art/CharacterTemplates/character_template_catalog.json'
catalog=json.loads(catalog_path.read_text(encoding='utf-8-sig'))
catalog['schemaVersion']=2
catalog['requiredWorkflow']=['Generate a NEW character/action mannequin first','Inspect anatomy and frame registration','Generate finished character from that mannequin','Register complete frames to furniture/foot anchors','Inspect all frames in motion before applying']
catalog['policy']='Mandatory for every new character and every new action; see /AGENTS.md'
catalog['femaleActionTemplates']=[]
for x in generation['entries']:
    key=x['key']; template='Art/CharacterTemplates/FemaleActions/'+key+'.png'; art='Resources/ActivitySheets/FemaleActivities/'+key+'.png'
    entry={'key':key,'template':template,'templatePrompt':x['templatePrompt'],'character':art,'characterPrompt':x['characterPrompt'],'references':['Art/CharacterTemplates/female_mannequin.png','Resources/ActivitySheets/'+('idle_backpack' if key=='idle' else key)+'.png'],'templateSha256':hashlib.sha256((base/template).read_bytes()).hexdigest(),'characterSha256':hashlib.sha256((base/art).read_bytes()).hexdigest()}
    if key=='work':entry['registrationEditPrompt']=(root/'tmp/female_work_retry_prompt.txt').read_text(encoding='utf-8').strip()
    data['femaleMannequinV2']['actions'].append(entry)
    im=Image.open(base/art)
    catalog['femaleActionTemplates'].append({'key':key,'template':template,'character':art,'columns':2,'rows':2,'width':im.width,'height':im.height,'frameOrder':['top-left','top-right','bottom-left','bottom-right'],'templateSha256':entry['templateSha256'],'characterSha256':entry['characterSha256']})
catalog['sourceCharacterSheets']['female']='Resources/ActivitySheets/FemaleActivities/{action}.png'
catalog['actionContract']['renderer']='Complete frame only; no rectangular body stitching. Whole-frame anchor offsets in FemaleActivities/registration.json.'
manifest.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
catalog_path.write_text(json.dumps(catalog,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
asset=root/'docs/에셋_리소스_관리.md'
text=asset.read_text(encoding='utf-8')
start=text.index('## 캐릭터\n');end=text.index('## 활동 배경')
text=text[:start]+'''## 캐릭터

남자는 기존 `Resources/ActivitySheets/`의 idle_backpack·study·work·rest·career·class·assignment.png를 유지한다. 여자는 아래 새 행동별 시트를 사용한다.

|구분|경로|구성|
|---|---|---|
|여자 공통 기본틀|Art/CharacterTemplates/female_mannequin.png|정면·오른쪽 측면·후면, 머리 있는 회색 옷/머리 없는 기본형 3×2|
|여자 행동 기본틀|Art/CharacterTemplates/FemaleActions/{행동}.png|행동마다 새로 생성한 중립 회색 마네킹 2×2|
|여자 완성 캐릭터|Resources/ActivitySheets/FemaleActivities/{행동}.png|해당 행동 기본틀에서 만든 여자 대학생 2×2|
|기준점 보정|같은 폴더의 registration.json|발·가구 기준점에 맞춘 프레임 전체 위치 보정|
|이전 공통 기본틀|Art/CharacterTemplates/female_mannequin_legacy.png|비교·복구용|
|이전 여자 아틀라스|Resources/ActivitySheets/female_atlas.png, female_atlas_stable.png|비교·복구용, 현재 재생에는 사용하지 않음|

행동 키는 idle·study·work·rest·career·class·assignment다. 새 시트는 각각 1254×1254 RGBA, 한 셀 627×627이며 좌상→우상→좌하→우하 순으로 읽는다. 4프레임, 간격 0.25초다. Point·Clamp·무압축·Mipmap 끔·알파 사용, 최대 크기 2048로 임포트한다.

남자 행동 시트로 자세와 가구 구성을 정하고, 새 여자 공통 기본틀 → 행동별 기본틀 → 완성 캐릭터 순으로 제작했다. 기본틀은 회색 옷과 머리 없는 인형 형태이며, 완성본에는 짙은 머리·청록 후드·청바지·운동화를 적용했다. 근로는 앞치마를 추가한다. 진로는 남자 참조와 같은 책상·안내책자 동작이다.

이전 방식은 정렬이 다른 프레임에서 신체 일부를 사각형으로 잘라 합쳐 팔과 몸의 경계가 어긋날 수 있었다. 현재 `ActivityDot`은 완성 프레임 전체를 표시한다. 신체 분할 합성은 사용하지 않는다. 근로·진로 등의 셀 배치 차이는 발·가구 기준점으로 프레임 전체를 평행 이동해 맞춘다. 크기나 신체 부위를 따로 늘리거나 움직이지 않는다. 기준점 산출 스크립트는 `tmp/female_registration.py`, 결과는 `registration.json`이다.

선택 중에는 고른 행동의 첫 프레임으로 정지하고 결과에서만 재생한다. Sprite와 텍스처의 생존 여부 검사, 플레이 시작 시 캐시 초기화, 파괴된 Sprite 재생성은 유지한다.

''' +text[end:]
start=text.index('## 새 캐릭터 제작 기준');end=text.index('## 씬·실행 파일·검증')
text=text[:start]+'''## 새 캐릭터·새 행동 제작 규칙

**새 캐릭터와 새 행동은 매번 해당 기본틀부터 새로 생성한다.** 기존 완성 캐릭터의 외형만 바꿔 이 단계를 생략하지 않는다. 프로젝트 `AGENTS.md`에도 같은 규칙을 기록했다.

1. 기존 남자 캐릭터와 성별 공통 인형폼을 참조해 해당 캐릭터·행동의 기본틀을 새로 만든다. 관절·측면 카메라·발 기준선과 가구 배치를 먼저 정한다.
2. 기본틀의 연결 상태와 프레임 위치를 확인한다.
3. 그 기본틀을 입력 참조로 사용해 머리색·눈 색·머리 형태·피부색·의복을 적용한다. 몸 비율·관절·발 기준선·카메라를 유지한다.
4. 같은 크기의 4프레임으로 구성하고 필요한 손·눈·소품만 움직인다. 완성 프레임 전체로 재생하며 어긋난 신체를 잘라 합치지 않는다.
5. 프레임별 캡처와 실제 재생에서 얼굴·몸·발·가구 정렬, 손목·팔·책상 경계의 연결을 검수한다. 위치 차이는 전체 프레임의 기준점으로 보정하고 그림 자체가 달라지면 수정·재생성한다.
6. 사용한 기본틀·참조·프롬프트·출력과 파일 해시를 `character_template_catalog.json`과 `docs/asset_generation_prompts.json`에 남긴 뒤 게임에 적용한다.

남자 공통 인형폼 `Art/CharacterTemplates/male_mannequin.png`는 유지한다. 기본틀은 작화 참조이며 자동 조립 기능은 아니다. 기본틀과 완성 행동 시트의 연결은 카탈로그에서 확인한다.

''' +text[end:]
text=text.replace('|여자 몸·발·가구 고정과 국소 행동|기존 98개 통과|output/verification/anchored_result/|','|여자 완성 프레임 7행동·결과 환경·중앙 투명화/복원|최신 105개 검증|output/verification/female_mannequin_v2/final/|')
asset.write_text(text,encoding='utf-8')
plan=root/'docs/대학생키우기_기획서.md';text=plan.read_text(encoding='utf-8')
text=text.replace('여자 캐릭터는 몸·발·책상·의자를 고정하고 손·눈·소품만 움직인다.','여자 캐릭터는 남자를 참조한 새 공통 기본틀과 행동별 기본틀을 거쳐 제작한다. 행동별 2×2 시트의 완성 프레임을 통째로 재생하며 신체 분할 합성은 사용하지 않는다. 발·가구 기준점 차이는 프레임 전체 위치로 보정한다. 몸·발·가구를 고정하고 손·눈·소품만 움직이는 것을 제작 기준으로 한다.')
text=text.replace('새 유학생과 추가 행동은 남녀 인형폼 및 기존 행동 시트를 참조한다.','새 유학생과 추가 행동은 매번 해당 캐릭터·행동의 기본틀부터 새로 생성한다. 남녀 인형폼 및 기존 남자 행동 시트를 참조해 기본틀을 검수한 후, 그 기본틀로 완성 캐릭터를 만든다. 이 순서는 프로젝트 `AGENTS.md`의 필수 규칙이다.')
text=text.replace('프레임 정렬과 움직일 영역을 검수한 뒤 게임에 적용한다.','프레임 정렬과 팔·손목·몸의 연결을 실제 재생으로 검수한 뒤 게임에 적용한다. 새 여자 시트 7종은 `Resources/ActivitySheets/FemaleActivities/`, 행동 기본틀은 `Art/CharacterTemplates/FemaleActions/`에 보관한다. 참조·프롬프트·출력 해시는 고정 에셋 문서와 카탈로그에 기록한다.')
text=text.replace('이번 남녀 캐릭터 검증 48개, 모바일 UX 검증 173개를 통과했다.','이전 남녀 선택 화면 검증 48개, 모바일 UX 검증 173개를 통과했다. 이번 기본틀 교체 후에는 7행동 완성 프레임과 결과 표시 105개 항목을 다시 검증한다. 최신 근거는 `output/verification/female_mannequin_v2/final/`에 둔다.')
plan.write_text(text,encoding='utf-8')
print('Updated fixed documents, generation prompts, template lineage and hashes.')
