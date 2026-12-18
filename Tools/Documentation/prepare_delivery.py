"""Prepare the director review package, preserving every Unity Assets file."""
from pathlib import Path
import base64, csv, hashlib, html, io, json, shutil, zipfile
from html.parser import HTMLParser
from PIL import Image

ROOT=Path(__file__).resolve().parents[2]
REVIEW=ROOT/'output/release_review'
DEST=ROOT/'Deliverables/StudentMaker_전달자료_20261216'
def sha(p):
    h=hashlib.sha256()
    with p.open('rb') as f:
        for b in iter(lambda:f.read(1024*1024),b''): h.update(b)
    return h.hexdigest()

def update_docs():
    section='''## 2026-12-16 전달본 검증 및 실행 자료

최신 Windows 64비트 전달 빌드는 `Builds/Windows_Delivery_20261216/StudentMaker.exe`다. 일반 실행은 게임 플레이용이며, 전달 압축 안의 `관리자_시연.cmd`는 데이터 관리 화면을 함께 확인하는 실행 방법이다.

|자료·검증|이번 전달본의 확인 결과|
|---|---|
|핵심 플레이 영상|52초. 여자 대학생의 1학년 1학기 16주 선택과 결과·학기 결산을 실제 UI로 진행했다.|
|전체 기능 영상|3분 9초. 남녀 선택, 안내, 설정, 일정, 퀘스트, 데이터 관리, 저장 실패 복구, 학기 결과, 기록, 졸업, 회차 비교와 이어하기를 수록했다.|
|일반 모드 학기 검증|77개 항목 통과. 공부 6회·근로 4회·휴식 5회·진로 1회, 종료 학점 4.2·체력 78·스트레스 20·자금 460,000원.|
|전체 기능 검증|52개 항목 통과, 설정 모달을 포함한 화면 ID 24개 확인.|
|가로 화면 회귀 검증|844×390, 1280×720, 1920×900에서 총 163개 항목 통과. 실제 모바일 기기 시험과는 구분한다.|
|근로 에셋 회귀 검증|남녀 고정 포즈·가구와 독립 효과의 44개 항목 통과.|
|영상 파일 검증|1920×1080 H.264, 한국어 설명 자막 내장, 무음. 전체 프레임 디코딩 확인.|
|저장 데이터 보호|Editor 전용 저장 경로 분리로 시험했고 기존 플레이어 저장·설정 파일이 바뀌지 않았음을 확인했다.|

영상은 Unity Editor에서 실제 UI 동작과 저장 흐름을 녹화했다. Windows 실행 파일은 별도 빌드·기동 검증 대상으로 관리한다. 전체 기능 영상의 졸업은 전시 모드 단축 회차를 사용하며, 일반 모드 16주 학기 검증과 혼동하지 않는다. 엔딩 조건 함수는 6종을 확인했지만 6종 모두를 일반 플레이로 완주한 것은 아니다. 기본 진로 콘텐츠가 1개여서 진로 실적 2회를 요구하는 엔딩은 현재 기본 구성에서 도달할 수 없다. 모바일 OS 배포와 오디오는 후속 개발 범위다.

전달 자료에는 이미지·GIF가 파일 안에 들어 있는 HTML 문서 2개, 영상 2개, Windows 실행 압축, Unity 프로젝트 원본 압축을 포함한다. 원본 압축에는 `Assets` 폴더 전체와 모든 `.meta` 파일, `Packages`, `ProjectSettings`, `Tools`, 편집용 Markdown 및 문서 미디어를 포함한다. `Library`, `Temp`, 개인 저장 파일과 Git 기록은 배포 대상에서 제외한다. 에셋 목록의 SHA-256과 원본 압축의 실제 파일을 대조한다.

'''
    for name in ('에셋_리소스_관리','대학생키우기_기획서'):
        p=ROOT/'docs'/f'{name}.md'; t=p.read_text(encoding='utf-8')
        marker='## 2026-12-16 전달본 검증 및 실행 자료'
        if marker in t:
            start=t.index(marker); end=t.find('\n## ',start+len(marker))
            t=t[:start]+(t[end+1:] if end>=0 else '')
        pos=t.find('\n## ')
        t=t[:pos]+'\n'+section+t[pos:] if pos>=0 else t+'\n'+section
        t=t.replace('문서 버전: 2.1','문서 버전: 2.2')
        p.write_text(t,encoding='utf-8')

def package():
    assert 'Result: Succeeded' in (REVIEW/'build_result.txt').read_text()
    for d in ['01_게임','02_문서/media','03_영상','04_프로젝트_에셋원본','05_검증']: (DEST/d).mkdir(parents=True,exist_ok=True)
    shutil.copy2(ROOT/'AGENTS.md',DEST/'AGENTS.md')
    class Images(HTMLParser):
        def __init__(self):super().__init__();self.count=0;self.gif=0
        def handle_starttag(self,tag,attrs):
            a=dict(attrs)
            if tag=='img' and a.get('src'):
                uri=a['src']; assert uri.startswith('data:image/'),uri
                im=Image.open(io.BytesIO(base64.b64decode(uri.split(',',1)[1]))); im.load()
                self.count+=1; self.gif+=im.format=='GIF'
    reports=[]
    for n in ['에셋_리소스_관리','대학생키우기_기획서']:
        p=ROOT/'docs'/f'{n}.html'; parser=Images();parser.feed(p.read_text(encoding='utf-8'))
        reports.append({'file':p.name,'decodedEmbeddedImages':parser.count,'gifs':parser.gif})
        shutil.copy2(p,DEST/'02_문서'/p.name)
    for n in ['asset_generation_prompts.json']: shutil.copy2(ROOT/'docs'/n,DEST/'02_문서'/n)
    for n in ['media_manifest.json','embedded_html_manifest.json']:shutil.copy2(ROOT/'docs/media'/n,DEST/'02_문서/media'/n)
    for p in (REVIEW/'videos').iterdir():
        if p.suffix=='.mp4' or p.name.endswith(('.metadata.json','.chapters.md')):shutil.copy2(p,DEST/'03_영상'/p.name)
    fixtures=REVIEW/'features_take2/fixtures'
    gamezip=DEST/'01_게임/StudentMaker_Windows_20261216.zip'
    with zipfile.ZipFile(gamezip,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for p in sorted((ROOT/'Builds/Windows_Delivery_20261216').rglob('*')):
            if p.is_file() and not any('BackUpThisFolder' in part for part in p.parts):z.write(p,'StudentMaker_Windows/'+p.relative_to(ROOT/'Builds/Windows_Delivery_20261216').as_posix())
        z.writestr('StudentMaker_Windows/관리자_시연.cmd',b'@echo off\r\ncd /d "%~dp0"\r\nstart "" "%~dp0StudentMaker.exe" -admin\r\n')
        z.writestr('StudentMaker_Windows/실행안내.txt','전체 압축을 푼 뒤 StudentMaker.exe 실행. Windows 64비트용. 관리자 기능은 관리자_시연.cmd 실행. Data 폴더와 DLL을 함께 보관하세요. 기존 플레이 기록은 자동으로 이어질 수 있습니다. 새 게임은 시작 화면에서 선택하세요.\n')
        for p in fixtures.rglob('*'):
            if p.is_file():z.write(p,'StudentMaker_Windows/시연샘플/'+p.relative_to(fixtures).as_posix())
    assets=sorted(p for p in (ROOT/'Assets').rglob('*') if p.is_file())
    assetrows=[{'path':p.relative_to(ROOT).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)} for p in assets]
    inventory=DEST/'04_프로젝트_에셋원본/에셋_전체목록.csv'
    with inventory.open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.DictWriter(f,fieldnames=['path','bytes','sha256']);w.writeheader();w.writerows(assetrows)
    sourcezip=DEST/'04_프로젝트_에셋원본/StudentMaker_UnityProject_20261216.zip'
    with zipfile.ZipFile(sourcezip,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for folder in ['Assets','Packages','ProjectSettings','Tools','docs']:
            for p in sorted((ROOT/folder).rglob('*')):
                if p.is_file() and '__pycache__' not in p.parts:z.write(p,'StudentMaker_UnityProject/'+p.relative_to(ROOT).as_posix())
        z.write(ROOT/'AGENTS.md','StudentMaker_UnityProject/AGENTS.md')
        z.writestr('StudentMaker_UnityProject/프로젝트열기.txt','Unity Hub에서 이 폴더를 프로젝트로 추가하세요. Unity 6000.6.0f1. Assets 전체 및 .meta, Packages, ProjectSettings를 포함합니다. Library는 Unity가 다시 생성합니다. 문서는 docs/*.html을 브라우저로 열면 됩니다.\n')
    with zipfile.ZipFile(sourcezip) as z:
        assert z.testzip() is None
        names=set(z.namelist())
        for row in assetrows:
            n='StudentMaker_UnityProject/'+row['path'];assert n in names
            assert hashlib.sha256(z.read(n)).hexdigest()==row['sha256'],n
    with zipfile.ZipFile(gamezip) as z:
        assert z.testzip() is None
        for n in ['StudentMaker.exe','UnityPlayer.dll','StudentMaker_Data/globalgamemanagers']:assert 'StudentMaker_Windows/'+n in z.namelist(),n
    evidence={'학기_77항목.txt':'semester/frames/checks.txt','전체기능_52항목.txt':'features_take2/checks.txt','화면24개.json':'features_take2/screen_coverage.json','모바일_163항목.txt':'mobile/checks.txt','근로_44항목.txt':'work_station_final/checks.txt','빌드결과.txt':'build_result.txt','Windows_실행확인.txt':'windows_smoke.txt','기존저장보존.txt':'features_take2/player_save_unchanged.txt'}
    for dst,src in evidence.items():
        p=REVIEW/src
        assert p.is_file(),p
        shutil.copy2(p,DEST/'05_검증'/dst)
    verification={'assetsFiles':len(assets),'assetsBytes':sum(x['bytes'] for x in assetrows),'everyAssetHashMatchesSourceZip':True,'sourceZipCRC':True,'gameZipCRC':True,'embeddedDocuments':reports}
    (DEST/'05_검증/패키지검증.json').write_text(json.dumps(verification,ensure_ascii=False,indent=2),encoding='utf-8')
    readme='''대학생 키우기 · 전달 자료 · 2026-12-16

1. 03_영상/01_핵심플레이_52초.mp4: 1학년 1학기 실제 플레이 요약 (52초)
2. 03_영상/02_전체기능_시연.mp4: 전체 기능 시연 (3분 9초)
   두 영상 모두 Full HD, 한국어 설명 자막 포함, 무음입니다.
3. 02_문서: HTML 두 문서를 브라우저로 여세요. 이미지와 움직이는 GIF가 파일 안에 들어 있습니다.
4. 01_게임: ZIP 전체를 압축 해제하고 StudentMaker.exe 실행. Windows 64비트용.
   데이터 관리 화면 시연은 함께 들어 있는 관리자_시연.cmd를 실행하세요.
5. 04_프로젝트_에셋원본: Unity 프로젝트 원본 ZIP. Assets 전체와 모든 .meta 포함.
   Unity 6000.6.0f1로 열 수 있습니다. 에셋_전체목록.csv에 경로·크기·SHA-256 기록.
6. 05_검증: 일반 모드 16주 77항목, 전체 기능 52항목/24화면, 가로 UI 163항목, 근로 44항목 검증과 빌드·실행 결과.

영상은 Unity Editor에서 실제 UI 동작을 녹화했습니다. 실행 파일은 별도 기동 확인했습니다.
졸업·회차 비교는 전시 모드 단축 회차이며, 일반 모드 첫 학기 16주도 별도로 검증했습니다.
모바일 OS 실기기와 오디오는 후속 개발 범위입니다. 기본 진로 콘텐츠 수의 제한으로 일부 엔딩 조건은 함수 시험으로만 확인했습니다.
이 자료는 전달 준비본이며 외부로 전송하지 않았습니다.
'''
    (DEST/'00_먼저읽기.txt').write_text(readme,encoding='utf-8-sig')
    links=''.join('<li><a href="'+html.escape(p.relative_to(DEST).as_posix(),quote=True)+'">'+html.escape(p.name)+'</a></li>' for p in sorted(DEST.rglob('*')) if p.is_file() and p.suffix in ['.mp4','.html','.zip'])
    (DEST/'00_먼저읽기.html').write_text('<!doctype html><html lang="ko"><meta charset="utf-8"><title>대학생 키우기 전달 자료</title><style>body{max-width:1000px;margin:40px auto;padding:24px;font:18px/1.8 sans-serif;background:#f6f8f7}pre{white-space:pre-wrap}a{color:#16665a}</style><h1>대학생 키우기 전달 자료</h1><ul>'+links+'</ul><pre>'+html.escape(readme)+'</pre></html>',encoding='utf-8')
    files=sorted(p for p in DEST.rglob('*') if p.is_file() and p.name!='SHA256SUMS.txt')
    (DEST/'SHA256SUMS.txt').write_text('\n'.join(sha(p)+'  '+p.relative_to(DEST).as_posix() for p in files)+'\n',encoding='utf-8')
    outer=DEST.with_suffix('.zip')
    with zipfile.ZipFile(outer,'w',zipfile.ZIP_DEFLATED,compresslevel=1) as z:
        for p in sorted(DEST.rglob('*')):
            if p.is_file():z.write(p,DEST.name+'/'+p.relative_to(DEST).as_posix())
    with zipfile.ZipFile(outer) as z:assert z.testzip() is None
    outer.with_suffix('.zip.sha256.txt').write_text(sha(outer)+'  '+outer.name+'\n',encoding='utf-8')
    print(json.dumps({'delivery':str(outer),'bytes':outer.stat().st_size,**verification},ensure_ascii=False))

if __name__=='__main__':
    import sys
    update_docs() if '--docs' in sys.argv else package()
