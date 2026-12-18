from pathlib import Path
from PIL import Image
import json
root=Path(__file__).resolve().parents[2]
folder=root/'Assets/StudentMaker/UIPrototype/Resources/ActivitySheets/FemaleActivities'
entries=[]
for path in sorted(folder.glob('*.png')):
    im=Image.open(path).convert('RGBA');w,h=im.width//2,im.height//2
    anchors=[]
    for x,y in [(0,0),(1,0),(0,1),(1,1)]:
        alpha=im.crop((x*w,y*h,(x+1)*w,(y+1)*h)).getchannel('A').point(lambda a:255 if a>200 else 0)
        bounds=alpha.getbbox()
        lower=alpha.crop((0,int(h*.75),w,h)).getbbox()
        assert bounds and lower
        anchors.append((lower[2],bounds[3]))
    offsets=[dict(x=x-anchors[0][0],y=anchors[0][1]-y) for x,y in anchors]
    # Offset the whole intact frame, never cut or deform body pixels.
    entries.append(dict(key=path.stem,width=im.width,height=im.height,anchors=anchors,offsets=offsets))
data=dict(method='opaque lower-quarter furniture/foot right edge and floor; whole-frame display translation only',entries=entries)
(folder/'registration.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
out=root/'output/verification/female_mannequin_v2';out.mkdir(parents=True,exist_ok=True)
(out/'registration.json').write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
for x in entries: print(x['key'], x['offsets'])
