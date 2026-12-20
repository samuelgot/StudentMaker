import zipfile,xml.etree.ElementTree as E,json
from pathlib import Path
from PIL import Image,ImageOps,ImageDraw
root=Path(__file__).parent
z=zipfile.ZipFile('C:/[C]GitHub/StudentMaker_Expo_v2.pptx')
ns={'a':'http://schemas.openxmlformats.org/drawingml/2006/main','p':'http://schemas.openxmlformats.org/presentationml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
items=[]
for i in range(1,9):
 s=E.fromstring(z.read(f'ppt/slides/slide{i}.xml'))
 rels={r.attrib['Id']:r.attrib['Target'] for r in E.fromstring(z.read(f'ppt/slides/_rels/slide{i}.xml.rels'))}
 for j,pic in enumerate(s.findall('.//p:pic',ns)):
  blip=pic.find('.//a:blip',ns);target=rels[blip.attrib['{'+ns['r']+'}embed']];path='ppt/'+target.removeprefix('../');name=f'source_slide_{i}_{j}'+Path(path).suffix
  (root/name).write_bytes(z.read(path));items.append({'slide':i,'file':name,'size':Image.open(root/name).size})
print(json.dumps(items,ensure_ascii=False))
thumbs=[]
for v in items:
 im=Image.open(root/v['file']).convert('RGB');im.thumbnail((640,360));canvas=Image.new('RGB',(660,395),'#d8dfe6');canvas.paste(im,((660-im.width)//2,25));ImageDraw.Draw(canvas).text((10,5),str(v['slide']),fill='black');thumbs.append(canvas)
mont=Image.new('RGB',(1320,395*((len(thumbs)+1)//2)),'white')
for n,im in enumerate(thumbs):mont.paste(im,((n%2)*660,(n//2)*395))
mont.save(root/'source_montage.jpg')
