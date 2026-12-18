"""Encode captured Unity frames and their exact in-game action markers."""
from pathlib import Path
import json
import subprocess

root = Path(__file__).resolve().parent
frames = root / 'frames'
count = int((frames / 'complete.txt').read_text())
assert count < 720
markers = []
for line in (frames / 'markers.txt').read_text(encoding='utf-8-sig').splitlines():
    frame, caption = line.split('\t', 1)
    markers.append((int(frame) / 12, caption))

def timestamp(seconds):
    ms = round(seconds * 1000)
    return f'{ms//3600000:02}:{ms//60000%60:02}:{ms//1000%60:02},{ms%1000:03}'

subtitles = []
for i, (start, caption) in enumerate(markers):
    end = markers[i+1][0] if i+1 < len(markers) else count/12
    subtitles.append(f'{i+1}\n{timestamp(start)} --> {timestamp(end)}\n{caption}\n')
(root / 'demo.srt').write_text('\n'.join(subtitles), encoding='utf-8-sig')
output = root / '대학생키우기_1학년1학기_데모.mp4'
subprocess.run([
    'ffmpeg', '-hide_banner', '-y', '-framerate', '12',
    '-i', 'frames/f_%05d.png', '-vf',
    "scale=1760:990,pad=1920:1080:80:0:color=0x101d2b,subtitles=demo.srt:force_style='FontName=Malgun Gothic,FontSize=21,PrimaryColour=&H00FFFFFF,Outline=0,Shadow=0,Alignment=2,MarginV=10',fps=24",
    '-c:v', 'libx264', '-preset', 'medium', '-crf', '19', '-pix_fmt', 'yuv420p',
    '-movflags', '+faststart', '-an', str(output)
], cwd=root, check=True)
info = json.loads(subprocess.check_output([
    'ffprobe', '-v', 'error', '-show_format', '-show_streams', '-of', 'json', str(output)
], text=True, encoding='utf-8'))
(root / 'video_metadata.json').write_text(json.dumps(info, ensure_ascii=False, indent=2), encoding='utf-8')
assert float(info['format']['duration']) < 60
assert info['streams'][0]['width'] == 1920 and info['streams'][0]['height'] == 1080
print('VIDEO_OK', info['format']['duration'], output)
