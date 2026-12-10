from pathlib import Path
import subprocess,json
from PIL import Image
root=Path(__file__).parent
repo=root.parents[2]
source=repo/'docs/presentation_refresh/build/raw_play.mp4'
out=root.parent/'output/media';out.mkdir(parents=True,exist_ok=True)
specs=[('study',35.5,4.8,0),('work',41.7,4.8,0),('rest',47.9,4.8,0),('schedule',7.3,1.3,3.5),('data_import',14.4,8.8,0),('quests',28.2,3.9,.9),('career',32.3,1.7,3.1),('save_resume',78.5,5.8,0),('portfolio',68.8,4.8,0)]
manifest=[]
for name,start,duration,pad in specs:
 gif=out/(name+'.gif')
 vf=f'fps=10,scale=960:-1:flags=lanczos,tpad=stop_mode=clone:stop_duration={pad},split[a][b];[a]palettegen=max_colors=192[p];[b][p]paletteuse=dither=bayer:bayer_scale=3'
 subprocess.run(['ffmpeg','-hide_banner','-loglevel','error','-y','-ss',str(start),'-t',str(duration),'-i',str(source),'-filter_complex',vf,'-loop','0',str(gif)],check=True)
 im=Image.open(gif)
 total=0
 for i in range(im.n_frames):im.seek(i);total+=im.info.get('duration',0)
 assert im.info.get('loop',0)==0
 assert total<10000
 im.seek(0);im.convert('RGB').save(root/(name+'_poster.png'))
 manifest.append({'name':name,'path':str(gif),'duration_ms':total,'frames':im.n_frames,'loop':0,'source':str(source),'start':start})
(root/'media_manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf8')
print(json.dumps(manifest,ensure_ascii=False,indent=2))
