"""Build offline HTML reading copies with actual embedded PNG/WebP and animated GIF data."""
from pathlib import Path
from PIL import Image
from io import BytesIO
import base64, html, json, re

ROOT=Path(__file__).resolve().parents[2]
DOCS=ROOT/'docs'
NAMES=['에셋_리소스_관리','대학생키우기_기획서']
CACHE={}

def media_uri(path):
    path=path.resolve()
    assert path.is_relative_to(ROOT) and path.is_file(),path
    if path not in CACHE:
        if path.suffix.lower()=='.gif':
            mime='image/gif';data=path.read_bytes()
        else:
            # Lossless document packaging, at original resolution; source assets are untouched.
            im=Image.open(path).convert('RGBA');buffer=BytesIO()
            im.save(buffer,format='WEBP',lossless=True,method=4,exact=True)
            mime='image/webp';data=buffer.getvalue()
        CACHE[path]='data:'+mime+';base64,'+base64.b64encode(data).decode('ascii')
    return CACHE[path]

class Renderer:
    def __init__(self,source):self.source=source;self.headings=[];self.images=[];self.ids={}
    def inline(self,text):
        tokens=[]
        def token(value):tokens.append(value);return '\x00'+str(len(tokens)-1)+'\x00'
        text=re.sub(r'`([^`]+)`',lambda m:token('<code>'+html.escape(m[1])+'</code>'),text)
        def image(m):
            label,target=m.groups();uri=media_uri(self.source.parent/target)
            self.images.append((target,uri.split(';')[0]))
            kind='GIF · 반복 재생' if target.lower().endswith('.gif') else '실제 이미지'
            return token('<span class="media"><img src="'+uri+'" alt="'+html.escape(label,quote=True)+'" loading="lazy" decoding="async" tabindex="0"><span class="caption">'+html.escape(label)+' · '+kind+' · 누르면 크게 보기</span></span>')
        text=re.sub(r'!\[([^\]]*)\]\(([^)]+)\)',image,text)
        def link(m):
            label,target=m.groups();local=self.source.parent/target
            if local.suffix.lower() in ['.png','.gif','.jpg','.jpeg'] and local.is_file():
                uri=media_uri(local)
                return token('<a href="#" class="image-link" data-media="'+uri+'">'+html.escape(label)+'</a>')
            if local.suffix=='.md' and local.stem in NAMES:target=local.with_suffix('.html').name
            return token('<a href="'+html.escape(target,quote=True)+'">'+html.escape(label)+'</a>')
        text=re.sub(r'\[([^\]]+)\]\(([^)]+)\)',link,text)
        text=html.escape(text)
        text=re.sub(r'\*\*(.+?)\*\*',r'<strong>\1</strong>',text)
        text=re.sub(r'(?<!\*)\*([^*]+)\*(?!\*)',r'<em>\1</em>',text)
        for n,value in enumerate(tokens):text=text.replace('\x00'+str(n)+'\x00',value)
        return text
    def render(self,text):
        lines=text.splitlines();out=[];i=0
        while i<len(lines):
            line=lines[i].strip()
            if not line:i+=1;continue
            if line.startswith('> **이미지·GIF 열람본**'):i+=1;continue
            if line.startswith('```'):
                language=line[3:];i+=1;content=[]
                while i<len(lines) and not lines[i].strip().startswith('```'):content.append(lines[i]);i+=1
                if language=='mermaid':out.append('<div class="diagram-note">흐름도 명세 · Mermaid 원문</div>')
                out.append('<pre><code>'+html.escape('\n'.join(content))+'</code></pre>');i+=1;continue
            heading=re.match(r'^(#{1,6})\s+(.+)$',line)
            if heading:
                level=len(heading[1]);title=heading[2];slug='section-'+str(len(self.headings)+1)
                self.headings.append((level,title,slug))
                out.append(f'<h{level} id="{slug}">'+self.inline(title)+f'</h{level}>');i+=1;continue
            if line=='<details>':out.append('<details open>');i+=1;continue
            if line=='</details>':out.append(line);i+=1;continue
            if line.startswith('<summary>'):
                out.append('<summary>'+html.escape(re.sub(r'</?summary>','',line))+'</summary>');i+=1;continue
            if line.startswith('|') and i+1<len(lines) and re.fullmatch(r'\s*\|[\s|:\-]+\|\s*',lines[i+1]):
                rows=[line];i+=2
                while i<len(lines) and lines[i].strip().startswith('|'):rows.append(lines[i].strip());i+=1
                is_images=any('![' in r for r in rows)
                out.append('<div class="table-wrap"><table'+(' class="image-table"' if is_images else '')+'>')
                for n,row in enumerate(rows):
                    cells=[c.strip() for c in row.strip('|').split('|')];tag='th' if n==0 else 'td'
                    out.append('<tr>'+''.join('<'+tag+'>'+self.inline(c)+'</'+tag+'>' for c in cells)+'</tr>')
                out.append('</table></div>');continue
            if re.match(r'^(- |\d+\. )',line):
                ordered=bool(re.match(r'^\d+\. ',line));tag='ol' if ordered else 'ul';out.append('<'+tag+'>')
                while i<len(lines) and re.match(r'^(\d+\. |\- )',lines[i].strip()):
                    out.append('<li>'+self.inline(re.sub(r'^(\d+\. |\- )','',lines[i].strip()))+'</li>');i+=1
                out.append('</'+tag+'>');continue
            if line.startswith('> '):out.append('<blockquote>'+self.inline(line[2:])+'</blockquote>');i+=1;continue
            paragraph=[line];i+=1
            while i<len(lines) and lines[i].strip() and not re.match(r'^(#|\||```|<details|</details|<summary|\- |\d+\. |>)',lines[i].strip()):paragraph.append(lines[i].strip());i+=1
            out.append('<p>'+self.inline(' '.join(paragraph))+'</p>')
        return '\n'.join(out)

CSS='''
:root{color-scheme:light;--ink:#203a40;--muted:#607079;--line:#d8e1df;--accent:#216b61}
*{box-sizing:border-box}html{scroll-behavior:smooth}body{margin:0;background:#f4f6f4;color:var(--ink);font:17px/1.8 "Malgun Gothic","Apple SD Gothic Neo",sans-serif}
header{padding:26px 36px;background:#193d42;color:white}header strong{display:block;font-size:25px}header p{margin:5px 0;color:#d9e9e4;font-size:15px}
.layout{max-width:1540px;margin:auto;display:grid;grid-template-columns:265px minmax(0,1fr);gap:30px;padding:28px}
nav{position:sticky;top:16px;align-self:start;max-height:95vh;overflow:auto;padding:18px;background:white;border:1px solid var(--line);border-radius:12px;font-size:14px}
nav a{display:block;margin:7px 0;color:var(--ink);text-decoration:none}nav a:hover{color:var(--accent);text-decoration:underline}
main{background:white;padding:30px 42px;border:1px solid var(--line);border-radius:14px;min-width:0}h1{font-size:32px;line-height:1.45;margin:0 0 28px}h2{font-size:26px;margin:55px 0 20px;border-bottom:2px solid #b6cfc7;padding-bottom:12px}h3{font-size:21px;margin:32px 0 15px}h4{font-size:18px;margin:24px 0 14px}h1,h2,h3,h4{scroll-margin-top:24px}
p{margin:15px 0}a{color:#186d68;text-underline-offset:3px}strong{font-weight:700}code{background:#eef3f2;padding:2px 5px;border-radius:4px;font-size:.88em;overflow-wrap:anywhere}pre{white-space:pre-wrap;background:#edf2f3;padding:20px;border:1px solid var(--line);border-radius:8px;font-size:14px;line-height:1.65}pre code{padding:0;background:none}
.table-wrap{overflow:auto;margin:20px 0}table{border-collapse:collapse;width:100%;font-size:15px}th,td{border:1px solid var(--line);padding:11px 14px;vertical-align:top;min-width:85px}th{background:#eaf1ed;text-align:left}tr:nth-child(even){background:#fafbf9}.image-table{table-layout:fixed}.image-table th,.image-table td{min-width:0}.image-table td:first-child:not(:has(img)){width:110px}
.media{display:block;margin:18px 0}.media img{display:block;max-width:100%;width:auto;height:auto;max-height:800px;margin:auto;object-fit:contain;border:1px solid #cbd7d1;border-radius:6px;background:repeating-conic-gradient(#e8ece8 0% 25%,#fff 0% 50%) 0/20px 20px;cursor:zoom-in}.caption{display:block;text-align:center;font-size:13px;color:var(--muted);margin:8px 0;line-height:1.6}.image-table .media img{max-height:470px}
details{border:1px solid var(--line);border-radius:10px;padding:16px 20px;margin:20px 0}summary{font-size:17px;font-weight:bold;cursor:pointer;color:var(--accent)}blockquote,.notice{margin:18px 0;border-left:4px solid #368176;background:#edf6f1;padding:13px 18px}.notice{font-size:15px}.diagram-note{color:var(--muted);font-size:13px}button{cursor:pointer;padding:8px 16px;border:1px solid #aabeb7;background:white;border-radius:6px;color:var(--ink);font:inherit}
dialog{border:0;border-radius:10px;padding:15px;background:#f8faf8;max-width:97vw;max-height:97vh}dialog::backdrop{background:#10262bd9}dialog img{display:block;max-width:92vw;max-height:84vh;object-fit:contain;background:repeating-conic-gradient(#dde3dd 0% 25%,#fff 0% 50%) 0/20px 20px}dialog button{display:block;margin:0 0 10px auto}
@media(max-width:1050px){.layout{display:block;padding:15px}nav{position:static;max-height:260px;margin-bottom:20px}main{padding:25px}header{padding:22px}}
@media print{body,main{background:white}header,nav,.notice,dialog{display:none}.layout{display:block;padding:0}main{border:0;padding:0}h2{break-after:avoid}.media img{max-height:22cm}tr{break-inside:avoid}details{border:0;padding:0}summary{display:none}}
'''
JS='''
const modal=document.querySelector('dialog'),preview=document.getElementById('large-image');
function openImage(src){preview.src=src;if(modal.showModal)modal.showModal();}
document.querySelectorAll('main img').forEach(img=>{img.addEventListener('click',()=>openImage(img.src));img.addEventListener('keydown',e=>{if(e.key==='Enter')openImage(img.src);});});
document.querySelectorAll('[data-media]').forEach(a=>a.addEventListener('click',e=>{e.preventDefault();openImage(a.dataset.media);}));
document.getElementById('close-image').addEventListener('click',()=>modal.close());
modal.addEventListener('click',e=>{if(e.target===modal)modal.close();});
'''

def build():
    reports=[]
    for name in NAMES:
        source=DOCS/(name+'.md');text=source.read_text(encoding='utf-8')
        notice=f'> **이미지·GIF 열람본**: [{name}.html]({name}.html) — 이 HTML 파일을 브라우저로 열면 이미지와 움직이는 GIF가 문서 안에 바로 표시됩니다. Markdown은 편집용 원본입니다.\n\n'
        if '> **이미지·GIF 열람본**' not in text:
            first,rest=text.split('\n',1);text=first+'\n\n'+notice+rest.lstrip('\n');source.write_text(text,encoding='utf-8')
        renderer=Renderer(source);body=renderer.render(text);title=renderer.headings[0][1]
        toc=''.join('<a href="#'+slug+'">'+html.escape(label)+'</a>' for level,label,slug in renderer.headings if level==2)
        banner='이미지와 GIF가 이 파일 안에 포함되어 있습니다. 인터넷 연결이나 별도 이미지 폴더 없이 표시됩니다. 이미지를 누르면 크게 볼 수 있습니다.'
        page='<!doctype html><html lang="ko"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>'+html.escape(title)+'</title><style>'+CSS+'</style></head><body><header><strong>'+html.escape(title)+'</strong><p>StudentMaker · 2026-12-16 · 이미지·GIF 내장 열람본</p></header><div class="layout"><nav><strong>목차</strong>'+toc+'</nav><main><div class="notice">'+banner+'</div>'+body+'</main></div><dialog><button id="close-image">닫기 · Esc</button><img id="large-image" alt="확대 이미지"></dialog><script>'+JS+'</script></body></html>'
        output=source.with_suffix('.html');output.write_text(page,encoding='utf-8')
        reports.append({'file':output.name,'embeddedImages':len(renderer.images),'animatedGifEmbeds':sum(mime=='data:image/gif' for _,mime in renderer.images),'bytes':output.stat().st_size,'externalImageSources':0})
        print(output.name.encode('unicode_escape').decode(),len(renderer.images),'embedded images,',round(output.stat().st_size/1024/1024,2),'MiB')
    (DOCS/'media/embedded_html_manifest.json').write_text(json.dumps({'format':'standalone offline HTML; original-resolution lossless still images and original animated GIF data','documents':reports},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

if __name__=='__main__':build()
