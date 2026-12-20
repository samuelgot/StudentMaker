from pathlib import Path
from PIL import Image,ImageChops
import json,hashlib
root=Path('C:/[C]GitHub/StudentMaker');base=root/'Assets/StudentMaker/UIPrototype'
prompts=json.loads((root/'tmp/work_station_prompts.json').read_text(encoding='utf-8'))
path=root/'docs/asset_generation_prompts.json';data=json.loads(path.read_text(encoding='utf-8'))
entry={'tool':'built-in image_gen','transparent_background':True,'rendering':'immutable complete station pose plus independent steam/coffee effects; four effect steps, no pose frame switching','steam':{'asset':'Resources/ActivitySheets/WorkStations/steam.png','prompt':prompts['steamPrompt']},'characters':[]}
for x in prompts['genders']:
    g=x['gender'];template=f'Art/CharacterTemplates/WorkStations/{g}.png';art=f'Resources/ActivitySheets/WorkStations/{g}.png'
    entry['characters'].append({'gender':g,'template':template,'asset':art,'templatePrompt':x['templatePrompt'],'characterPrompt':x['characterPrompt'],'templateSha256':hashlib.sha256((base/template).read_bytes()).hexdigest(),'assetSha256':hashlib.sha256((base/art).read_bytes()).hexdigest()})
data['fixedWorkStations']=entry;path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
path=base/'Art/CharacterTemplates/character_template_catalog.json';catalog=json.loads(path.read_text(encoding='utf-8'))
catalog['workStations']={'contract':entry['rendering'],'templates':entry['characters'],'effects':entry['steam'],'supersedes':['Resources/ActivitySheets/work.png','Resources/ActivitySheets/FemaleActivities/work.png','Art/CharacterTemplates/FemaleActions/work.png']}
for x in catalog.get('femaleActionTemplates',[]):
    if x['key']=='work':x['status']='legacy; replaced by workStations'
catalog['actionContract']['workException']='One complete stationary pose; animate separate brewing effects only.'
path.write_text(json.dumps(catalog,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
asset=root/'docs/에셋_리소스_관리.md';s=asset.read_text(encoding='utf-8')
s=s.replace('여자는 아래 새 행동별 시트를 사용한다.','여자는 아래 새 행동별 시트를 사용한다. 근로는 남녀 모두 다음 고정 카운터 리소스를 우선 사용한다.')
section='''## 근로 고정 카운터

남녀 근로 시트는 카운터와 커피머신이 프레임마다 다르게 그려져, 위치를 맞춰도 폭과 높이가 변했다. 현재는 근로만 단일 고정 포즈와 별도 추출·수증기 효과로 바꿨다. 인물·발·카운터·커피머신은 같은 Sprite를 계속 표시하며 원화 교체나 크기 보간을 하지 않는다. 손과 몸은 정지 자세를 유지하고, 컵 위 커피 추출·수증기만 0.25초 간격의 4단계로 움직인다. 선택 중에는 효과도 멈춘다.

|리소스|용도|
|---|---|
|Art/CharacterTemplates/WorkStations/male.png|새 남자 근로 기본틀, 단일 자세|
|Art/CharacterTemplates/WorkStations/female.png|새 여자 근로 기본틀, 단일 자세|
|Resources/ActivitySheets/WorkStations/male.png|기본틀에서 만든 남자 근로 완성 포즈|
|Resources/ActivitySheets/WorkStations/female.png|기본틀에서 만든 여자 근로 완성 포즈|
|Resources/ActivitySheets/WorkStations/steam.png|별도 투명 수증기 이미지|

`ActivityDot`은 근로만 이 경로의 전체 이미지를 읽고, `WorkBrewingEffect`가 효과를 표시한다. 옛 `work.png`, `FemaleActivities/work.png`, `FemaleActions/work.png`는 비교·복구용이며 현재 근로 재생에는 사용하지 않는다. 공부·휴식 원본은 변경하지 않았다. 생성 도구는 내장 image_gen이며 기본틀 → 완성 포즈 순서와 프롬프트·해시는 고정 JSON에 기록했다.

검증 자료: `output/verification/work_station_fixed/`. 남녀 각각 8회 재생에서 오른쪽/중앙의 동일 Sprite, 동일 위치·크기, 효과 변화와 선택 화면 정지를 검사한다. 카운터 영역은 시간별 캡처의 픽셀을 비교한다.

'''
s=s.replace('## 활동 배경\n',section+'## 활동 배경\n')
s=s.replace('행동 키는 idle·study·work·rest·career·class·assignment다.','기존 여자 시트의 행동 키는 idle·study·work·rest·career·class·assignment다. 이 중 work는 위 고정 카운터 방식으로 대체했다.')
s=s.replace('4. 같은 크기의 4프레임으로 구성하고 필요한 손·눈·소품만 움직인다.','4. 일반 행동은 같은 크기의 4프레임으로 구성하고 필요한 손·눈·소품만 움직인다. 근로는 단일 고정 포즈와 별도 추출·수증기 효과를 사용한다.')
asset.write_text(s,encoding='utf-8')
plan=root/'docs/대학생키우기_기획서.md';s=plan.read_text(encoding='utf-8')
s=s.replace('## 퀘스트·엔딩·저장','근로는 카운터 크기 변화를 막기 위해 남녀 모두 단일 고정 포즈를 사용한다. 새 남녀 근로 기본틀을 먼저 만든 뒤 완성 원화를 제작했다. 인물·카운터·머신은 움직이지 않으며 컵 위 추출·수증기 효과만 별도로 재생한다. 선택 중에는 효과를 멈춘다. 공부와 휴식은 기존 에셋과 동작을 유지한다. 현재 근로 경로는 `Resources/ActivitySheets/WorkStations/`다.\n\n## 퀘스트·엔딩·저장')
plan.write_text(s,encoding='utf-8')
out=root/'output/verification/work_station_fixed';checks=[]
for g in ['Male','Female']:
    box=tuple(map(int,(out/f'{g}_counter_crop.txt').read_text().split(',')))
    im=Image.open(out/f'{g}_work_0.png').convert('RGB').crop(box)
    for n in range(1,8):
        other=Image.open(out/f'{g}_work_{n}.png').convert('RGB').crop(box)
        assert ImageChops.difference(im,other).getbbox() is None,(g,n)
        checks.append(f'PASS {g} counter sample {n}: exact pixel match')
for p,sha in json.loads((root/'tmp/work_fix_unchanged.json').read_text()).items():
    assert hashlib.sha256((root/p).read_bytes()).hexdigest()==sha
    checks.append('PASS unchanged study/rest asset: '+p)
(out/'pixel_checks.txt').write_text('\n'.join(checks)+'\n',encoding='utf-8')
print('Updated documents/catalog/prompts;',len(checks),'pixel and preservation checks passed.')
