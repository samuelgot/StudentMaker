from pathlib import Path
from PIL import Image
import json, shutil
root=Path(__file__).parent
frames=root/'play_frames'
out=root.parent/'output';out.mkdir(exist_ok=True)
rows=[(int(a),b) for a,b in (line.split('\t',1) for line in (frames/'markers.txt').read_text(encoding='utf-8-sig').splitlines())]
end=int((frames/'complete.txt').read_text())
def find(text,last=False):
 hits=[i for i,(_,s) in enumerate(rows) if text in s]
 assert hits,text
 return hits[-1] if last else hits[0]
def shot(key,text,last=False):
 i=find(text,last);start=rows[i][0];stop=rows[i+1][0] if i+1<len(rows) else end
 frame=min(stop-1,start+max(1,(stop-start)//2))
 target=root/f'{key}.png';shutil.copy2(frames/f'f_{frame:05}.png',target)
 return str(target)
spec=[
 ('title','타이틀 ·'),('study_select','2/16주 · 공부 선택'),('study_result','2주차 결과'),
 ('work_result','3주차 결과'),('rest_result','4주차 결과'),('schedule','일정 관리'),
 ('quests','공모전 · 팀 참가 등록'),('work24','학생지원 활동 · 평생월급프로젝트'),
 ('career','진로 특강 참여'),('semester','최종 정산'),('portfolio','포트폴리오 · 학업'),('save_quit','학기 정산 저장 후 종료')]
assets={k:shot(k,t) for k,t in spec}
assets['work24_verify']=shot('work24_verify','고용24 출처와 시연용 기한 검증')
for key in ['study','work','rest','career','idle_backpack']:
 p=Path('C:/[C]GitHub/StudentMaker/Assets/StudentMaker/UIPrototype/Resources/ActivitySheets')/(key+'.png')
 im=Image.open(p).convert('RGBA');im=im.crop((0,0,im.width//2,im.height//2));bbox=im.getbbox()
 if bbox: im=im.crop(bbox)
 im.save(root/f'sprite_{key}.png');assets['sprite_'+key]=str(root/f'sprite_{key}.png')
(root/'assets.json').write_text(json.dumps(assets,ensure_ascii=False,indent=2),encoding='utf8')
clips=[]
def clip(text,duration,caption,last=False,to_text=None):
 i=find(text,last);a=rows[i][0];b=rows[i+1][0] if i+1<len(rows) else end
 if to_text:b=rows[find(to_text)][0]
 clips.append({'start':a,'end':b,'duration':duration,'caption':caption})
clip('타이틀 ·',2,'대학생 키우기 | 매주 선택하며 한 학기를 보냅니다')
clip('기본 이름 대학생',2,'게임 시작 | 기본 이름 대학생으로 바로 입학')
clip('첫 주 안내',1,'첫 주 안내 | 활동과 능력치 관리 방법 확인')
clip('환경 설정',1,'환경 설정 | 글자 크기와 화면 설정')
clip('일정 관리',2.5,'일정 관리 | 요일별 계획을 바꾸고 저장합니다',to_text='TXT 공지 파일')
clip('TXT 공지 파일',1,'공지 가져오기 | TXT 파일을 읽고 검토')
clip('XLSX 공지 파일',1,'공지 가져오기 | XLSX 파일도 같은 방식으로 검토')
clip('고용24 프로그램 10건 읽기',1,'고용24 연동 | 복사본으로 만든 시연용 프로그램 10건')
clip('고용24 가상 자료 검토',1,'공지 검토 | 대상과 운영기간 확인')
clip('고용24 출처와 시연용 기한 검증',1,'출처 확인 | 운영 종료일을 시연용 기한으로 사용')
clip('고용24 가상 자료 승인',.5,'게임 반영 승인 | 가상 자료로 목록에 등록')
clip('학생지원 활동 · 평생월급프로젝트',1.5,'연동 퀘스트 | 출처와 활동 목표를 확인')
clip('학생지원 활동 · 성적 우수',1,'장학금 | 공부 목표를 수락')
clip('학생지원 활동 · 캠퍼스 창업',1,'공모전 | 팀 참가를 등록')
clip('학사 연동 퀘스트 수락',.5,'학생지원 활동 | 학사 일정 퀘스트도 수락')
clip('학생지원 활동 · 게임 기획 직무',1.5,'진로 특강 | 참여할 활동을 선택')
clip('진로 특강 참여',1.5,'특강 결과 | 진로역량이 1 증가합니다')
clip('2/16주 · 공부 선택',3.5,'공부 | 확정 전에 예상 능력치 변화를 확인')
clip('2주차 결과',3.5,'공부 결과 | 학점 +0.2, 체력 -10, 스트레스 +10')
clip('3/16주 · 아르바이트 선택',2.5,'아르바이트 | 생활비를 벌 활동을 선택')
clip('3주차 결과',2.5,'아르바이트 결과 | 자금 +40,000원, 체력 -8, 스트레스 +5')
clip('4/16주 · 휴식 선택',2.5,'휴식 | 몸과 마음을 회복할 시간을 선택')
clip('4주차 결과',2.5,'휴식 결과 | 체력 +15, 스트레스 -12')
clip('선택 이력 ·',1,'기록 | 활동 결과와 퀘스트 보상을 다시 확인')
clip('내 정보 ·',1,'내 정보 | 현재 능력치와 진행 상태 확인')
clip('5/16주 · 공부 선택',2,'5~16주 반복 진행만 빠르게 | 기본 모드 16주 전체 플레이',to_text='16주 완료')
clip('1학년 1학기 종료',5,'1학기 정산 | 평균 3.6, 체력 100, 스트레스 0, 자금 460,000원, 진로 1')
clip('포트폴리오 · 학업',3,'포트폴리오 | 활동 16회, 완료 퀘스트 7건, 성과 기록 17건')
clip('포트폴리오 분류 · 학업',1,'포트폴리오 분류 | 학업, 비교과, 프로젝트, 진로, 창업',to_text='포트폴리오 이력 상세')
clip('포트폴리오 이력 상세',1,'이력 상세 | 기록을 선택해 전후 수치 확인')
clip('저장된 학기 정산 다시 이어하기',1.5,'저장과 이어하기 | 정산 상태를 다시 불러옵니다')
remaining=58-sum(c['duration'] for c in clips)
assert remaining>=2,remaining
clip('학기 정산 저장 후 종료',remaining,'저장 후 종료 | 학기 정산과 포트폴리오를 저장합니다')
assert abs(sum(c['duration'] for c in clips)-58)<.001
(root/'edit_plan.json').write_text(json.dumps(clips,ensure_ascii=False,indent=2),encoding='utf8')
def timestamp(seconds):
 msec=round(seconds*1000);return f'{msec//3600000:02}:{msec//60000%60:02}:{msec//1000%60:02},{msec%1000:03}'
subs=[];cursor=0
for i,c in enumerate(clips):
 subs += [str(i+1),timestamp(cursor)+' --> '+timestamp(cursor+c['duration']),c['caption'],''];cursor+=c['duration']
(out/'StudentMaker_feature_demo_58s.srt').write_text('\n'.join(subs),encoding='utf8')
filter_rows=[]
for i,c in enumerate(clips):
 source_duration=(c['end']-c['start'])/10
 stop=c['end']/10
 # Cut spare waiting time rather than speeding up distinct features.
 # Only the repeated week-5-to-16 section plays faster than recorded.
 if source_duration>c['duration'] and '5~16주 반복' not in c['caption']:
  stop=c['start']/10+c['duration'];source_duration=c['duration']
 filter_rows.append(f"[0:v]trim=start={c['start']/10}:end={stop},setpts=(PTS-STARTPTS)*{c['duration']/source_duration:.10f},fps=30,tpad=stop_mode=clone:stop_duration=0.1,trim=duration={c['duration']}[v{i}]")
filter_rows.append(''.join(f'[v{i}]' for i in range(len(clips)))+f'concat=n={len(clips)}:v=1:a=0,scale=1806:1016,pad=1920:1080:57:0:color=0x173342,subtitles=docs/presentation_refresh/output/StudentMaker_feature_demo_58s.srt:force_style=\'FontName=Malgun Gothic,FontSize=15,PrimaryColour=&H00FFFFFF,OutlineColour=&H00423317,BorderStyle=1,Outline=1,Alignment=2,MarginV=10\'[out]')
(root/'video_filter.txt').write_text(';\n'.join(filter_rows),encoding='utf8')
print(f'Prepared {len(assets)} actual assets; video {cursor}s, {len(clips)} clips; final hold {remaining}s')
