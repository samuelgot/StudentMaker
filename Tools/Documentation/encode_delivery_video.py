"""Encode actual Unity captures with a separate Korean caption strip and validate the MP4."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
import argparse,json,subprocess

ROOT=Path(__file__).resolve().parents[2]
FFMPEG=Path('C:/Users/USER/scoop/apps/ffmpeg/current/bin/ffmpeg.exe')
FFPROBE=FFMPEG.with_name('ffprobe.exe')

def timestamp(seconds):
    ms=round(seconds*1000)
    return f'{ms//3600000:02}:{ms//60000%60:02}:{ms//1000%60:02},{ms%1000:03}'

def encode(source,output):
    count=int((source/'complete.txt').read_text())
    assert count>0 and all((source/f'f_{i:05}.png').is_file() for i in range(count))
    markers=[]
    for line in (source/'markers.txt').read_text(encoding='utf-8-sig').splitlines():
        frame,text=line.split('\t',1);markers.append((int(frame)/12,text))
    captions=[]
    for i,(start,text) in enumerate(markers):
        end=markers[i+1][0] if i+1<len(markers) else count/12
        captions.append(f'{i+1}\n{timestamp(start)} --> {timestamp(end)}\n{text}\n')
    (source/'delivery.srt').write_text('\n'.join(captions),encoding='utf-8-sig')
    def ass_time(t):
        cs=round(t*100)
        return f'{cs//360000}:{cs//6000%60:02}:{cs//100%60:02}.{cs%100:02}'
    measure=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',38)
    ass=['[Script Info]','ScriptType: v4.00+','PlayResX: 1920','PlayResY: 1080','WrapStyle: 2','',
         '[V4+ Styles]','Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding',
         'Style: Caption,Malgun Gothic,38,&H00FFFFFF,&H00FFFFFF,&H00142D35,&H00142D35,0,0,0,0,100,100,0,0,1,1,0,2,80,80,18,1','',
         '[Events]','Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text']
    for i,(start,text) in enumerate(markers):
        end=markers[i+1][0] if i+1<len(markers) else count/12
        size=min(38,int(38*1740/max(1,measure.getlength(text))))
        ass.append('Dialogue: 0,'+ass_time(start)+','+ass_time(end)+',Caption,,0,0,0,,{\\fs'+str(size)+'}'+text)
    (source/'delivery.ass').write_text('\n'.join(ass)+'\n',encoding='utf-8-sig')
    output.parent.mkdir(parents=True,exist_ok=True)
    log=output.with_suffix('.encode.log')
    filtergraph="scale=1760:990:flags=neighbor,pad=1920:1080:80:0:color=0x142d35,subtitles=delivery.ass,fps=24"
    with log.open('w',encoding='utf-8') as stderr:
        subprocess.run([str(FFMPEG),'-hide_banner','-y','-framerate','12','-i','f_%05d.png','-vf',filtergraph,'-c:v','libx264','-preset','medium','-crf','19','-pix_fmt','yuv420p','-movflags','+faststart','-an',str(output.resolve())],cwd=source,stderr=stderr,stdout=subprocess.DEVNULL,check=True)
    info=json.loads(subprocess.check_output([str(FFPROBE),'-v','error','-show_format','-show_streams','-of','json',str(output)],encoding='utf-8'))
    video=next(s for s in info['streams'] if s['codec_type']=='video')
    assert video['width']==1920 and video['height']==1080 and video['codec_name']=='h264'
    assert abs(float(info['format']['duration'])-count/12)<.1
    # Decode the entire output, not just its opening frame.
    decode=subprocess.run([str(FFMPEG),'-v','error','-i',str(output),'-f','null','-'],capture_output=True,text=True,encoding='utf-8')
    assert decode.returncode==0 and not decode.stderr.strip(),decode.stderr
    info['capture']={'fps':12,'frames':count,'captionCount':len(markers),'silent':True,'fullDecodePassed':True,'source':str(source.relative_to(ROOT))}
    output.with_suffix('.metadata.json').write_text(json.dumps(info,ensure_ascii=False,indent=2),encoding='utf-8')
    chapters=['# 영상 장면 안내','',f'재생 시간: {count/12:.2f}초 · 1920×1080 · H.264 · 무음/한글 자막','']
    for t,label in markers:chapters.append(f'- {int(t)//60:02}:{int(t)%60:02} — {label}')
    output.with_suffix('.chapters.md').write_text('\n'.join(chapters)+'\n',encoding='utf-8')
    samples=sorted(set(min(count/12-.2,max(.1,t+.4)) for t,_ in markers))
    review=output.parent/(output.stem+'_review');review.mkdir(exist_ok=True)
    for i,t in enumerate(samples):
        subprocess.run([str(FFMPEG),'-v','error','-y','-ss',f'{t:.3f}','-i',str(output),'-frames:v','1',str(review/f'{i:02}.png')],capture_output=True,check=True)
    thumbs=[];font=ImageFont.truetype('C:/Windows/Fonts/malgun.ttf',17)
    for i,p in enumerate(sorted(review.glob('*.png'))):
        im=Image.open(p).convert('RGB').resize((384,216),Image.Resampling.LANCZOS)
        card=Image.new('RGB',(384,244),'#142d35');card.paste(im,(0,0))
        ImageDraw.Draw(card).text((9,219),f'{int(samples[i])//60:02}:{int(samples[i])%60:02}',font=font,fill='white');thumbs.append(card)
    columns=4;rows=(len(thumbs)+columns-1)//columns
    board=Image.new('RGB',(columns*384,rows*244),'#142d35')
    for i,im in enumerate(thumbs):board.paste(im,((i%columns)*384,(i//columns)*244))
    board.save(output.with_suffix('.review.jpg'),quality=88)
    print(json.dumps({'output':str(output),'seconds':count/12,'captureFrames':count,'chapters':len(markers),'bytes':output.stat().st_size,'fullDecodePassed':True},ensure_ascii=False))

if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('source');parser.add_argument('output');args=parser.parse_args()
    encode(Path(args.source).resolve(),Path(args.output).resolve())
