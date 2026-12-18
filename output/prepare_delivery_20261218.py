from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
from html.parser import HTMLParser
import base64,csv,hashlib,html,io,json,re,shutil,sys,zipfile
r=Path.cwd()
d=r/'docs'
m=d/'media'/'play_20261218'
m.mkdir(exist_ok=True)
a=r/'Assets'
p=a/'StudentMaker/UIPrototype'
review=r/'output/release_review'
rec=review/'features_take2'
old=r/'Deliverables/StudentMaker_전달자료_20261216'
new=r/'Deliverables/StudentMaker_전달자료_20261218'
sys.path.insert(0,str(r/'Tools/Documentation'))
import build_embedded_html as builder
from prepare_delivery import sha
groups=[
 ('시작과 입학',[(0,'시작 화면'),(36,'환경 설정'),(72,'남자 캐릭터 선택'),(96,'여자 캐릭터 선택'),(168,'튜토리얼'),(2220,'이어하기')]),
 ('주간 선택과 결과',[(264,'주간 메인'),(420,'내 정보'),(336,'일정표'),(456,'글자 크기 115%'),(900,'공부 결과'),(1416,'휴식 결과'),(1260,'진로 특강'),(1296,'진로 특강 결과'),('Female','여자 근로 결과'),('Male','남자 근로 결과')]),
 ('퀘스트와 데이터 관리',[(480,'퀘스트 목록'),(516,'장학 퀘스트'),(552,'공모전 퀘스트'),(588,'연계 퀘스트 상세'),(660,'공지 가져오기'),(696,'데이터 검토'),(732,'출처·기한 검증'),(792,'승인된 연계 퀘스트')]),
 ('학기와 졸업 기록',[(1104,'학기 결산'),(1188,'학기 결과 목록'),(1536,'포트폴리오'),(1596,'활동 기록 상세'),(1632,'졸업 엔딩'),(1692,'최종 능력치'),(1764,'완료 회차 기록'),(1800,'엔딩 도감'),(1848,'완료 회차 선택'),(2124,'회차 비교')])]
labels={}
captures=[]
for _,items in groups:
 for key,label in items:
    src=rec/f'f_{key+6:05}.png' if isinstance(key,int) else review/'work_station_final'/f'{key}_work_3.png'
    dst=m/f'{key}.png'
    shutil.copy2(src,dst)
    with Image.open(dst) as im:
        im.load()
        captures.append(dict(label=label,path=dst.relative_to(d).as_posix(),source=src.relative_to(r).as_posix(),width=im.width,height=im.height,sha256=sha(dst)))
    labels[key]=label

board=Image.new('RGB',(1150,280),'#f2f6f5')
draw=ImageDraw.Draw(board)
for i,(file,title,sample) in enumerate([
 ('Galmuri11.ttf','Galmuri11 Regular','대학생 키우기   학점 4.2   체력 78   460,000원'),
 ('Galmuri11-Bold.ttf','Galmuri11 Bold','공부   아르바이트   휴식   진로 특강')]):
 y=14+i*130
 draw.rounded_rectangle((16,y,1134,y+116),radius=12,fill='white',outline='#b5c9c5',width=2)
 draw.text((32,y+10),title,font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',22),fill='#354b51')
 draw.text((32,y+52),sample,font=ImageFont.truetype(str(p/'Fonts/Galmuri'/file),42),fill='#172f35')
board.save(m/'galmuri.png')

def picture(key):
 return f'![{labels[key]}](media/play_20261218/{key}.png)'
def pair(left,right):
 return f'|{labels[left]}|{labels[right]}|\n|---|---|\n|{picture(left)}|{picture(right)}|\n\n'

asset_extra='''## 플레이 화면에서 확인하는 시각 리소스

12월 16일 Windows 전달 빌드와 같은 시기의 실제 Unity 플레이 캡처를 수록했다. 근로 결과 두 장은 고정 카운터 최종 검증에서 가져왔다.

### 시작 화면과 입학

'''+pair(0,168)+pair(72,96)+'''### UI 틀·상태 아이콘·글자 크기

주간 메인에서 상단 능력치 아이콘, 흰 배경의 활동 패널과 버튼, 하단 메뉴를 확인할 수 있다. 글자 크기 옵션은 진행 화면에 적용된다.

'''+pair(264,36)+pair(456,336)+'''### 남녀 근로의 게임 적용

'''+pair('Male','Female')+'''### Galmuri11 글꼴 견본

![Galmuri11 Regular와 Bold 원본 글꼴 견본](media/play_20261218/galmuri.png)

프로젝트의 TTF 파일로 출력한 견본이다. 게임은 Galmuri11을 참조하는 동적 TextMesh Pro 글꼴 CampusPixelKorean을 기본으로 사용하고, CampusPixelKoreanBold를 굵은 글꼴로 연결한다. TTF 원본과 OFL은 Assets/StudentMaker/UIPrototype/Fonts/Galmuri/에 함께 있다. 화면에서의 표시 크기와 배치는 위 실제 플레이 캡처를 기준으로 확인한다.

### 보관 이미지

아래 이미지는 교체 이력과 제작 참고용으로 보관한다. 현재 근로에는 고정 포즈와 분리 효과가 적용되고, 여자 일반 행동에는 개별 행동 시트가 적용된다.

|파일|미리보기|
|---|---|
'''
design_extra='''### 9.1 실제 플레이 화면

12월 16일 Windows 전달 빌드와 같은 시기의 Unity 시연 원본을 화면별로 수록했다. 학기 결산, 졸업, 회차 비교는 전시 모드 시연에서 가져왔다.

'''
for heading,items in groups:
 design_extra += f'#### {heading}\n\n'
 keys=[k for k,_ in items]
 design_extra += ''.join(pair(l,rr) for l,rr in zip(keys[::2],keys[1::2]))

for i,name in enumerate(builder.NAMES):
 f=d/(name+'.md')
 s=f.read_text(encoding='utf-8').replace('갱신: 2026-12-16','갱신: 2026-12-18').replace('문서 버전: 2.2','문서 버전: 2.3')
 s=s.replace('](media/play_work_result.png)','](media/play_20261218/Female.png)')
 if i==0:
    visual=sorted(p.rglob('*.png'))
    missing=[x for x in visual if f'](../{x.relative_to(r).as_posix()})' not in s]
    archive_labels={
      'Art/CharacterTemplates/FemaleActions/work.png':'여자 이전 근로 행동 기본틀',
      'Art/CharacterTemplates/female_mannequin_legacy.png':'여자 이전 인형폼',
      'Resources/ActivitySheets/FemaleActivities/work.png':'여자 이전 근로 시트',
      'Resources/ActivitySheets/female_atlas.png':'여자 초기 아틀라스',
      'Resources/ActivitySheets/female_atlas_stable.png':'여자 보정 아틀라스',
      'Resources/ActivitySheets/work.png':'남자 이전 근로 시트'}
    for x in missing:
        label=archive_labels[x.relative_to(p).as_posix()]
        asset_extra+=f'|{label}|![{label}](../{x.relative_to(r).as_posix()})|\n'
    pos=s.index('## 실제 적용을 먼저 보기')
    s=s[:pos]+asset_extra+'\n'+s[pos:]
    assert all(f'](../{x.relative_to(r).as_posix()})' in s for x in visual)
 else:
    pos=s.index('## 10. 모바일 UI')
    s=s[:pos]+design_extra+s[pos:]
    s=s.replace('|선택·결과·다음 선택의 전체 흐름|','|시작부터 졸업까지 화면별 캡처|9.1절|실제 플레이 PNG|\n|선택·결과·다음 선택의 전체 흐름|')
 f.write_text(s,encoding='utf-8')

metadata=dict(documentUpdate='2026-12-18',captureDate='2026-12-16',build='Windows_Delivery_20261216',captures=captures)
(d/'media/play_20261218_manifest.json').write_text(json.dumps(metadata,ensure_ascii=False,indent=2),encoding='utf-8')
builder.build()
for name in builder.NAMES:
 f=d/(name+'.html')
 f.write_text(f.read_text(encoding='utf-8').replace('StudentMaker · 2026-12-16 · 이미지','StudentMaker · 2026-12-18 · 이미지'),encoding='utf-8')

for sub in ('01_게임','03_영상','05_검증'):
 shutil.copytree(old/sub,new/sub,dirs_exist_ok=True)
doc=new/'02_문서'
doc.mkdir(exist_ok=True)
for name in builder.NAMES:
 shutil.copy2(d/(name+'.html'),doc)
shutil.copy2(d/'asset_generation_prompts.json',doc)
shutil.copytree(d/'media',doc/'media',dirs_exist_ok=True)
shutil.copy2(r/'AGENTS.md',new)
project=new/'04_프로젝트_에셋원본'
copy=project/'에셋_복사본'
shutil.copytree(a,copy/'Assets',dirs_exist_ok=True)
rows=[dict(path=x.relative_to(r).as_posix(),bytes=x.stat().st_size,sha256=sha(x)) for x in sorted(a.rglob('*')) if x.is_file()]
with (project/'에셋_전체목록.csv').open('w',encoding='utf-8-sig',newline='') as f:
 writer=csv.DictWriter(f,fieldnames=['path','bytes','sha256'])
 writer.writeheader()
 writer.writerows(rows)
prefix='StudentMaker_UnityProject/'
source=project/'StudentMaker_UnityProject_20261218.zip'
with zipfile.ZipFile(source,'w',zipfile.ZIP_DEFLATED,compresslevel=4) as z:
 for folder in ('Assets','Packages','ProjectSettings','Tools','docs'):
    for f in sorted((r/folder).rglob('*')):
        if f.is_file() and '__pycache__' not in f.parts:
            z.write(f,prefix+f.relative_to(r).as_posix())
 z.write(r/'AGENTS.md',prefix+'AGENTS.md')
 z.writestr(prefix+'프로젝트열기.txt','Unity Hub에서 이 폴더를 추가하세요. Unity 6000.6.0f1. docs의 HTML은 브라우저 열람본이고 Markdown은 편집 원본입니다.\n')
with zipfile.ZipFile(source) as z:
 assert z.testzip() is None
 assert {f.relative_to(copy).as_posix() for f in copy.rglob('*') if f.is_file()}=={row['path'] for row in rows}
 for row in rows:
    assert sha(copy/row['path'])==row['sha256']==hashlib.sha256(z.read(prefix+row['path'])).hexdigest()

class Images(HTMLParser):
 def __init__(self):
    super().__init__()
    self.count=0
    self.gifs=0
 def handle_starttag(self,tag,attrs):
    a=dict(attrs)
    src=a.get('src') if tag=='img' else a.get('data-media')
    if src:
        assert src.startswith('data:image/')
        with Image.open(io.BytesIO(base64.b64decode(src.split(',',1)[1],validate=True))) as im:
            for frame in range(im.n_frames):
                im.seek(frame)
                im.load()
            if tag=='img':
                self.count+=1
                self.gifs+=im.format=='GIF'

reports=[]
for name in builder.NAMES:
 f=doc/(name+'.html')
 check=Images()
 check.feed(f.read_text(encoding='utf-8'))
 reports.append(dict(file=f.name,embeddedImages=check.count,gifs=check.gifs))
with zipfile.ZipFile(next((new/'01_게임').glob('*.zip'))) as z:
 assert z.testzip() is None
 for e in z.infolist():
    parts=Path(e.filename).parts
    if e.is_dir() or '시연샘플' in parts or parts[-1] in ('실행안내.txt','관리자_시연.cmd'):
        continue
    assert sha(r/'Builds/Windows_Delivery_20261216'/Path(*parts[1:]))==hashlib.sha256(z.read(e)).hexdigest(),e.filename
verification=dict(assetFiles=len(rows),assetBytes=sum(row['bytes'] for row in rows),prototypePNGPreviews=len(visual),playCaptures=len(captures),assetHashesMatchCopyAndProject=True,sourceZIPVerified=True,gameZIPMatchesDeliveryBuild=True,documents=reports)
(new/'05_검증/패키지검증.json').write_text(json.dumps(verification,ensure_ascii=False,indent=2),encoding='utf-8')
intro='''대학생 키우기 전달 자료
웨이브온소프트 이정훈 이사님 검토용 · 2026년 12월 18일

02_문서
기획서에서 입학, 주차별 활동, 학기 결산, 졸업과 회차 비교를 실제 화면으로 확인할 수 있습니다. 에셋 문서는 남녀 캐릭터, 배경, 아이콘, UI 틀, 글꼴 견본과 게임 적용 예시를 담았습니다. HTML 두 파일에 이미지와 GIF가 포함되어 있습니다.

01_게임
Windows 64비트 실행 압축을 모두 푼 뒤 StudentMaker.exe를 실행하세요. 12월 16일 전달 빌드입니다. 관리자 기능 시연에는 관리자_시연.cmd를 사용하세요.

03_영상
일반 모드 첫 학기 핵심 플레이(52초)와 전체 기능 시연(3분 9초)입니다. 기존 12월 16일 영상으로, 설명 자막이 포함되어 있습니다.

04_프로젝트_에셋원본
에셋_복사본/Assets에서 Unity 에셋과 .meta 파일을 바로 열람할 수 있습니다. 에셋_전체목록.csv에는 경로·용량·SHA-256을 기록했습니다. Unity 6000.6.0f1용 프로젝트 압축에는 Assets, Packages, ProjectSettings, Tools와 문서 편집 원본이 포함됩니다.

05_검증
12월 16일 게임 검증 기록과 12월 18일 문서·패키지 검증 결과입니다. 문서 캡처는 전달 빌드와 같은 시기의 Unity 플레이 원본입니다. 졸업과 회차 비교는 전시 모드로 시연했습니다.
'''
(new/'00_먼저읽기.txt').write_text(intro,encoding='utf-8-sig')
links=[]
for folder in ('02_문서','01_게임','03_영상','04_프로젝트_에셋원본'):
 links.extend(x for x in sorted((new/folder).iterdir()) if x.suffix in ('.html','.zip','.mp4','.csv'))
links.append(copy/'Assets')
listing=''.join(f'<li><a href="{html.escape(x.relative_to(new).as_posix(),quote=True)}">{html.escape(x.name if x.is_file() else "에셋 복사 폴더")}</a></li>' for x in links)
(new/'00_먼저읽기.html').write_text('<!doctype html><html lang="ko"><meta charset="utf-8"><title>대학생 키우기 전달 자료</title><style>body{max-width:900px;margin:40px auto;padding:24px;font:18px/1.8 sans-serif;color:#172f35;background:#f6f8f7}pre{white-space:pre-wrap;font:inherit}a{color:#16665a}</style><h1>대학생 키우기 전달 자료</h1><p>웨이브온소프트 이정훈 이사님 검토용 · 2026년 12월 18일</p><ul>'+listing+'</ul><pre>'+html.escape(intro.split('\n\n',1)[1])+'</pre></html>',encoding='utf-8')
files=[x for x in sorted(new.rglob('*')) if x.is_file() and x.name!='SHA256SUMS.txt']
checksum=new/'SHA256SUMS.txt'
checksum.write_text(''.join(f'{sha(x)}  {x.relative_to(new).as_posix()}\n' for x in files),encoding='utf-8')
outer=new.with_suffix('.zip')
with zipfile.ZipFile(outer,'w',zipfile.ZIP_DEFLATED,compresslevel=1) as z:
 for x in files+[checksum]:
    z.write(x,new.name+'/'+x.relative_to(new).as_posix(),compress_type=zipfile.ZIP_STORED if x.suffix in ('.zip','.mp4','.png','.gif') else zipfile.ZIP_DEFLATED)
with zipfile.ZipFile(outer) as z:
 assert z.testzip() is None and len(z.infolist())==len(files)+1
outer.with_suffix('.zip.sha256.txt').write_text(sha(outer)+'  '+outer.name+'\n',encoding='utf-8')
print(json.dumps(dict(zip=str(outer),bytes=outer.stat().st_size,**verification),ensure_ascii=False))
