from pathlib import Path
from io import BytesIO
import textwrap
from reportlab.pdfgen import canvas
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.utils import ImageReader
from pypdf import PdfReader,PdfWriter
from PIL import Image
ROOT=Path('C:/[C]GitHub/StudentMaker')
SOURCE=Path('C:/Users/USER/Downloads/[붙임5] 블랜디드매시업프로젝트 과제 지원 활동보고서(양식).pdf')
OUT=ROOT/'output/pdf/CampusForge_과제지원_활동보고서_작성본.pdf'
pdfmetrics.registerFont(TTFont('Malgun','C:/Windows/Fonts/malgun.ttf'))
buf=BytesIO();c=canvas.Canvas(buf,pagesize=(595,841))
def lines(text,width,size):
 result=[]
 for paragraph in text.split('\n'):
  line=''
  for char in paragraph:
   if pdfmetrics.stringWidth(line+char,'Malgun',size)>width and line:
    result.append(line);line=char
   else:line+=char
  result.append(line)
 return result
def box(text,x,top,w,h,size=10,center=False,leading=None):
 leading=leading or size*1.35
 rows=lines(text,w-8,size)
 while len(rows)*leading>h-4 and size>6:
  size-=.3;leading=size*1.3;rows=lines(text,w-8,size)
 assert len(rows)*leading<=h, (text,size,h)
 y=841-top-((h-len(rows)*leading)/2 if center else 4)-size
 c.setFillColorRGB(0,0,0);c.setFont('Malgun',size)
 for row in rows:
  if center:c.drawCentredString(x+w/2,y,row)
  else:c.drawString(x+4,y,row)
  y-=leading
def white(x,top,w,h):
 c.setFillColorRGB(1,1,1);c.rect(x,841-top-h,w,h,fill=1,stroke=0)
# Page 1: preserve all original rules, labels and signature spaces.
c.setStrokeColorRGB(0,0,0);c.setLineWidth(.8)
c.line(140.5,841-193,146.5,841-199)
c.line(140.5,841-199,146.5,841-193)
white(135,229,401,18)
box('2026. 09. 10. ~ 2026. 12. 10.',134,229,403,18,10,True)
box('대학생 키우기 Ver.DCU (AI·빅데이터 기반 대학생활 성장 시뮬레이션)',134,250,403,19,9,True)
box('CampusForge',134,271,403,19,10,True)
people=[['게임공학전공','22115141','이성재','010-7540-5199'],['AI빅데이터공학과','20118701','신재윤','010-5721-7930']]
xs=[133.368,268.296,335.819,403.223,538.151]
for i,row in enumerate(people):
 for j,value in enumerate(row):box(value,xs[j],339.948+24.093*i,xs[j+1]-xs[j],24.093,9,True)
for i in [2,3]:
 for j in range(4):box('해당 없음' if j==0 else '-',xs[j],339.948+24.093*i,xs[j+1]-xs[j],24.093,8,True)
mx=[133.368,248.506,318.789,428.53,538.151]
for j,value in enumerate(['기제출 자문서 참조','확인 필요','기제출 자문서 참조','기제출 자문서 참조']):box(value,mx[j],460.536,mx[j+1]-mx[j],24.094,7.2,True)
for j,value in enumerate(['컴퓨터소프트웨어학부','전수빈','기제출 신청서 참조','marsberry@cu.ac.kr']):box(value,mx[j],508.724,mx[j+1]-mx[j],24.093,8,True)
white(240,598,121,14);box('2026년  12월  10일',236,597,131,18,10,True)
box('이성재',408,646,77,18,10,True);box('전수빈',408,665,77,18,10,True)
c.showPage()
# Page 2: project purpose, implementation and verified outcomes.
purpose='대학의 장학금, 비교과, 진로·취업 및 창업 지원 정보는 여러 사이트에 분산되어 있어 학생이 필요한 시기에 확인하기 어렵다.\n\n본 과제는 대학·공공기관 정보를 구조화하여 Unity 기반 2D 대학생활 성장 시뮬레이션 게임 「대학생 키우기 Ver.DCU」의 퀘스트와 이벤트로 연결하는 것을 목적으로 한다. 주간 활동의 선택과 결과를 통해 대학생활 계획을 미리 경험하고, 활동 이력을 돌아볼 수 있는 구조를 구현하고자 하였다.'
content='1. Unity 기반 주간 활동 시스템: 공부·아르바이트·휴식·진로 특강을 선택하고 학점, 체력, 스트레스, 자금, 진로역량의 변화를 계산하도록 구현하였다.\n2. 일정·퀘스트 관리: 요일별 계획 저장, 장학금·공모전·학사 일정 등의 수락·진행·완료와 포트폴리오 기록을 연결하였다.\n3. 외부 정보 연동: TXT·CSV·JSON·XLSX 입력과 필수값·중복 ID·날짜·주소 검증, 검토 후 승인 절차를 구현하였다. 고용24 목록 복사본 10건을 시연용 엑셀로 정리하여 적용하였다.\n4. 저장·배포: JSON 저장과 이전본 백업, 저장 실패 시 재시도, 학기 정산 후 저장·종료 및 이어하기, Windows EXE 빌드를 수행하였다.'
results='- 기본 모드의 1학년 1학기 16주 전체 진행을 테스트하였다. 공부 5회, 아르바이트 4회, 휴식 6회, 진로 특강 1회를 수행하고 퀘스트 7건 완료와 포트폴리오 17건을 확인하였다.\n- 시연 결과는 평균 학점 3.6/4.5, 종료 체력 100, 스트레스 0, 자금 460,000원, 진로역량 1이며, 이력 기반 재계산 결과와 일치하였다.\n- 고용24 시연 자료 10건의 읽기·승인·저장 재로딩 및 중복 등록 방지를 검증하였다. 이는 사용자 제공 복사본 기반 연동 검증이며 실시간 자동 크롤링의 완료를 의미하지 않는다.\n- Windows 64비트 실행 파일과 배포 ZIP, 실제 게임 캡처 중심 최종발표 PPT, 기능별 반복 GIF 및 발표대본을 제작하였다.'
box(purpose,60,199,477,164,10.5,leading=15)
box(content,60,386,477,171,10.1,leading=14.4)
box(results,60,579,477,170,9.7,leading=13.5)
c.showPage()
# Page 3 activity log: dates drawn from submitted planning and mentoring records.
activities=[
 ['2026.09.10','주제 확정 및 기획','Unity 대학생활 성장 게임과 외부 정보 연동 방향 설정'],
 ['2026.09.17~23','계획서 작성·역할 분담','게임 개발 / 크롤링 프로그램 개발 역할 및 공통 데이터 구조 정리'],
 ['2026.12.01~08','중간 시연 및 기업 멘토링','전시 피드백, 도트 리소스·UI 보완 및 창업 방향 검토'],
 ['2026.12.10','통합 테스트·최종 산출물 제작','16주·퀘스트 7건 검증, 고용24 10건 연동, EXE·발표자료 제작']]
ax=[58.049,147.041,284.727,536.152];ys=[120.780,140.846,160.984,181.002,201.020]
for i,row in enumerate(activities):
 for j,v in enumerate(row):box(v,ax[j],ys[i],ax[j+1]-ax[j],ys[i+1]-ys[i],7.3,True)
roles=[['이성재','팀장 / 게임개발','기획·Unity 시스템·UI·퀘스트·저장·연동 및 빌드'],['신재윤','팀원 / 크롤링프로그램개발','정보 수집 구조 설계, AI 분류·정제 및 게임용 데이터 구조화'],['해당 없음','-','-'],['해당 없음','-','-']]
ry=[289.196,309.262,329.4,349.418,369.436]
for i,row in enumerate(roles):
 for j,v in enumerate(row):box(v,ax[j],ry[i],ax[j+1]-ax[j],ry[i+1]-ry[i],7.5,True)
images=[('title','타이틀 및 게임 시작'),('study_result','공부 활동 결과'),('schedule','주간 일정 관리'),('work24','고용24 시연 데이터 연동'),('semester','1학년 1학기 정산'),('portfolio','활동 포트폴리오')]
iy=[438.906,546.482,654.005,761.527];ix=[58.049,297.2,536.152]
for i,(key,caption) in enumerate(images):
 col=i%2;row=i//2;x=ix[col];top=iy[row];w=ix[col+1]-x;h=iy[row+1]-top
 file=ROOT/'docs/presentation_refresh/build'/f'{key}.png'
 im=Image.open(file);maxw=w-10;maxh=h-19;scale=min(maxw/im.width,maxh/im.height);dw=im.width*scale;dh=im.height*scale
 c.drawImage(ImageReader(im),x+(w-dw)/2,841-top-4-dh,width=dw,height=dh)
 box(caption,x,top+h-15,w,14,7.5,True)
c.showPage();c.save()
reader=PdfReader(SOURCE);overlay=PdfReader(buf);writer=PdfWriter()
for page,extra in zip(reader.pages,overlay.pages):page.merge_page(extra);writer.add_page(page)
with OUT.open('wb') as f:writer.write(f)
check=PdfReader(OUT);assert len(check.pages)==3
alltext=''.join(p.extract_text() for p in check.pages)
for expected in ['CampusForge','이성재','신재윤','16주','460,000','전수빈']:assert expected in alltext,expected
print(OUT)
