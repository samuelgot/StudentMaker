from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageOps
import json, shutil

root=Path(__file__).resolve().parents[2]
source=root/'output/documentation_capture/current'
dest=root/'docs/media'
dest.mkdir(parents=True,exist_ok=True)
assert (source/'complete.txt').read_text().strip()=='60'
assert 'True' in (source/'save_restore.txt').read_text()
font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',21)
bold=ImageFont.truetype('C:/Windows/Fonts/malgunbd.ttf',23)
navy=(25,48,55);cream=(250,247,235)
records=[]

def labeled(im,caption,width=960):
    height=round(im.height*width/im.width)
    view=im.convert('RGB').resize((width,height),Image.Resampling.NEAREST)
    result=Image.new('RGB',(width,height+48),navy)
    result.paste(view,(0,0))
    ImageDraw.Draw(result).text((18,height+9),caption,font=font,fill='white')
    return result

def gif(name,frames,durations,sources,description):
    # Share one palette across frames so fixed UI and furniture colors do not shimmer.
    swatches=[f.resize((160,round(f.height*160/f.width)),Image.Resampling.NEAREST) for f in frames]
    palette_board=Image.new('RGB',(160,sum(f.height for f in swatches)))
    top=0
    for f in swatches:palette_board.paste(f,(0,top));top+=f.height
    palette=palette_board.quantize(colors=256,method=Image.Quantize.MEDIANCUT)
    indexed=[f.quantize(palette=palette,dither=Image.Dither.NONE) for f in frames]
    output=dest/name
    indexed[0].save(output,save_all=True,append_images=indexed[1:],duration=durations,loop=0,disposal=1,optimize=False)
    with Image.open(output) as check:
        total=0
        for n in range(check.n_frames):check.seek(n);check.load();total+=check.info.get('duration',0)
        assert check.n_frames>1 and check.info.get('loop',0)==0
        records.append(dict(file=name,frames=check.n_frames,width=check.width,height=check.height,durationMs=total,bytes=output.stat().st_size,sources=sources,description=description))

frames=[];durations=[];sources=[]
labels={'Study':'공부','Work':'아르바이트','Rest':'휴식'}
for key in ['Study','Work','Rest']:
    p=source/f'Female_{key}_choice.png';sources.append(str(p.relative_to(root)))
    frames.append(labeled(Image.open(p),f'{labels[key]} 선택: 예상 효과와 정지 자세 확인'))
    durations.append(1400)
    for n in range(8):
        p=source/f'Female_{key}_result_{n}.png';sources.append(str(p.relative_to(root)))
        frames.append(labeled(Image.open(p),f'{labels[key]} 결과: 중앙 배경·수치·행동 표시'))
        durations.append(250)
    p=source/f'Female_{key}_restored.png';sources.append(str(p.relative_to(root)))
    frames.append(labeled(Image.open(p),'다음 선택: 중앙 흰 패널 복원, 애니메이션 정지'))
    durations.append(1000)
gif('play_flow.gif',frames,durations,sources,'Current Unity UI, memory-only demonstration run: choice, result, restored selection. Three activities; not a full semester recording.')

crop=tuple(map(int,(source/'portrait_crop.txt').read_text().split(',')))
def pair(key_left,key_right,headings,footer,name):
    frames=[];sources=[]
    for n in range(8):
        paths=[source/f'{key_left}_result_{n}.png',source/f'{key_right}_result_{n}.png']
        views=[Image.open(p).convert('RGB').crop(crop) for p in paths]
        w,h=views[0].size
        board=Image.new('RGB',(w*2+36,h+100),cream)
        draw=ImageDraw.Draw(board)
        for i,(v,title) in enumerate(zip(views,headings)):
            x=12+i*(w+12);draw.text((x+10,8),title,font=bold,fill=navy);board.paste(v,(x,44))
        draw.text((16,h+58),footer,font=font,fill=navy)
        frames.append(board)
        sources.extend(str(p.relative_to(root)) for p in paths)
    gif(name,frames,[250]*8,sources,'Side-by-side crops from actual Unity result captures; shared palette, 250 ms per capture.')
pair('Male_Work','Female_Work',['남자 · 근로','여자 · 근로'],'카운터·몸 고정 / 추출·수증기만 재생','work_comparison.gif')
pair('Female_Study','Female_Rest',['공부 · 필기','휴식 · 눈 깜빡임'],'일반 행동 4프레임 / 실제 결과 화면 확대','study_rest.gif')

for src,target in [('Female_Study_choice.png','play_selection.png'),('Female_Study_result_2.png','play_study_result.png'),('Female_Work_result_2.png','play_work_result.png'),('Female_Rest_result_2.png','play_rest_result.png'),('Female_Study_restored.png','play_restored.png')]:
    shutil.copy2(source/src,dest/target)

# Explain the production chain without altering any source asset.
rig=root/'Assets/StudentMaker/UIPrototype/Art/CharacterTemplates/WorkStations/female.png'
finished=root/'Assets/StudentMaker/UIPrototype/Resources/ActivitySheets/WorkStations/female.png'
applied=Image.open(source/'Female_Work_result_2.png').convert('RGB').crop(crop)
board=Image.new('RGB',(900,408),cream);draw=ImageDraw.Draw(board)
for i,(path,title) in enumerate([(rig,'1. 근로 기본틀'),(finished,'2. 완성 캐릭터'),(None,'3. 게임 적용')]):
    draw.text((i*300+22,14),title,font=bold,fill=navy)
    im=Image.open(path).convert('RGBA') if path else applied.convert('RGBA')
    fit=ImageOps.contain(im,(276,330),Image.Resampling.NEAREST)
    board.paste(fit,(i*300+(300-fit.width)//2,60+(330-fit.height)//2),fit)
board.save(dest/'work_asset_pipeline.png')
metadata=dict(updated='2026-12-16',capture='1280x720 Unity UI, memory-only demonstration run. Save/settings files verified unchanged.',palette='shared per GIF, 256 colors, dithering disabled',animations=records,staticImages=['play_selection.png','play_study_result.png','play_work_result.png','play_rest_result.png','play_restored.png','work_asset_pipeline.png'])
(dest/'media_manifest.json').write_text(json.dumps(metadata,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
for r in records:print(r['file'],r['frames'],r['durationMs'],'ms',round(r['bytes']/1024),'KiB')
