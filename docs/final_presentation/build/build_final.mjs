import fs from 'node:fs/promises';
import {createRequire} from 'node:module';
import {pathToFileURL} from 'node:url';
const runtime='C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1209-891-0_26.1209.891.0_x64__3k8sg7r9htsxt/dependencies';
const require=createRequire(runtime+'/node/runtime-entry.cjs');
const {PresentationFile,FileBlob}=await import(pathToFileURL(require.resolve('@oai/artifact-tool')).href);
const skill='C:/Users/USER/.codex/plugins/cache/openai-primary-runtime/presentations/26.1209.11451/skills/presentations';
const {defineLayoutSlot,fillLayoutSlot,addSlideNumber}=await import(pathToFileURL(skill+'/container_tools/native_layout_slots.mjs').href);
const {makeSpeakerNotesParagraphs,finalizePresentation}=await import(pathToFileURL(skill+'/container_tools/artifact_tool_utils.mjs').href);
const nativeLink=fs.link;fs.link=async(s,t)=>{try{return await nativeLink(s,t);}catch(e){if(e.code!=='EPERM')throw e;return fs.copyFile(s,t,1);}};
const workspaceDir='C:/GitHub/StudentMaker/docs/final_presentation';
const build=workspaceDir+'/build',out=workspaceDir+'/output';
const previous='C:/GitHub/StudentMaker/docs/presentation_refresh/build';
const assets=JSON.parse(await fs.readFile(previous+'/assets.json','utf8'));
const media=JSON.parse(await fs.readFile(build+'/media_manifest.json','utf8'));
const p=await PresentationFile.importPptx(await FileBlob.load('C:/GitHub/StudentMaker/docs/presentation_refresh/output/StudentMaker_Expo_v3.pptx'));
p.slides.keep([]);
const font='Malgun Gothic',ink='#173342',teal='#117D73',cream='#F8F5EF',muted='#647B85';
const master=p.masters.add('CampusForge final presentation');master.background.fill=cream;
function text(scope,name,value,x,y,w,h,size=18,color=ink,bold=false){const s=scope.shapes.add({name,geometry:'textbox',position:{left:x,top:y,width:w,height:h},fill:'none',line:{style:'solid',fill:'none',width:0}});s.text=value;s.text.style={typeface:font,fontSize:`${size}pt`,color,bold,insets:0,verticalAlignment:'top',wrap:'square',autoFit:'none'};return s;}
text(master,'Brand','CampusForge   /   캡스톤디자인 최종발표',54,25,1080,25,11,teal,true);
text(master,'Footer','대학생 키우기   /   컴퓨터소프트웨어학부',54,692,1100,20,9,muted);
addSlideNumber(master,{position:{left:1192,top:691,width:42,height:22},style:{typeface:font,fontSize:'11pt',bold:true,color:ink,alignment:'right',insets:0}});
const layout=p.layouts.add('Final section and actual gameplay');layout.setParentLayoutId(master.id);
const title=defineLayoutSlot(layout,{name:'Title',type:'title',index:0,position:{left:54,top:83,width:1174,height:55},style:{typeface:font,fontSize:'29pt',bold:true,color:ink,insets:0,wrap:'none'}});
const subtitle=defineLayoutSlot(layout,{name:'Subtitle',type:'subtitle',index:1,position:{left:55,top:146,width:1172,height:38},style:{typeface:font,fontSize:'16pt',color:ink,insets:0,wrap:'none'}});
async function image(slide,file,name,frame){const b=await fs.readFile(file);const ext=file.toLowerCase().endsWith('.gif')?'image/gif':'image/png';return slide.images.add({blob:b.buffer.slice(b.byteOffset,b.byteOffset+b.byteLength),contentType:ext,alt:name,fit:'contain',position:frame});}
const sourcePlan='CampusForge.zip 内 제출 과제계획서, 팀원별 역할 분담';
const startupUrl='https://startup.cu.ac.kr/sub06/sub01.htm?class_cd=10&com_id=ds0001&find=&item=&menuPage=&menu_cd=10&mode=Read&order_no=&pic_gubun=&product_no=&product_page=&serial_no=202609100001&start=0';
const pages=[
 {section:'',title:'대학생 키우기',sub:'블랜디드매시업프로젝트(캡스톤디자인) 최종발표',kind:'cover',sec:10,script:'안녕하세요. CampusForge의 이성재, 신재윤입니다. 대학생활의 선택을 게임으로 경험하고 학생지원 정보를 퀘스트로 연결하는 대학생 키우기를 소개하겠습니다.'},
 {section:'팀 소개',title:'게임 개발과 데이터 수집을 나누어 진행했습니다',sub:'CampusForge   이성재, 신재윤',kind:'team',sec:15,script:'저는 팀장 이성재로 게임 기획과 Unity 개발을 맡았습니다. 팀원 신재윤은 크롤링 프로그램 개발을 담당했습니다. 게임은 공통 데이터 형식을 기준으로 연결하고, 실제 데이터가 준비되기 전에는 샘플로 독립적으로 테스트했습니다.'},
 {section:'01 게임 개요',title:'대학 정보를 대학생활의 선택으로 경험합니다',sub:'대학생 키우기 Ver.DCU   대학생활 성장 시뮬레이션',kind:'overview',sec:20,script:'대학의 장학금, 비교과, 진로 지원 정보는 여러 사이트에 흩어져 있습니다. 저희는 이를 단순 목록으로 보여주는 대신 대학생활 시뮬레이션의 목표와 퀘스트로 바꾸고자 했습니다. 현재는 게임의 기본 흐름과 외부 파일을 검토해 반영하는 연결 구조를 구현했습니다.'},
 {section:'02 게임 시스템',title:'한 주에 하나의 활동을 선택합니다',sub:'공부, 아르바이트, 휴식 중 선택하고 예상 변화를 확인합니다',kind:'screen',img:'study_select',label:'선택과 성장',points:['공부: 학점 향상','아르바이트: 생활비 확보','휴식: 체력과 스트레스 회복'],bottom:'기본 모드: 한 학기 16주, 총 8학기',sec:20,script:'기본 플레이는 주 단위로 진행합니다. 공부는 학점을 높이고, 아르바이트는 생활비를 벌며, 휴식은 체력과 스트레스를 회복합니다. 선택 전 예상 변화를 보고 확정하면 한 주가 진행됩니다. 기본 모드는 한 학기 16주이며, 이번 발표에서는 첫 학기를 끝까지 시연했습니다.'},
 {section:'02 게임 시스템',title:'일정과 퀘스트로 대학생활을 계획합니다',sub:'주간 계획을 저장하고 관심 있는 학생지원 활동을 수락합니다',kind:'dual',imgs:['schedule','quests'],sec:20,script:'일정표는 요일별 계획을 저장하는 기능으로, 계획 저장만으로 능력치나 주차가 변하지는 않습니다. 실제 변화는 주간 활동을 확정할 때 적용합니다. 퀘스트에서는 장학금이나 공모전을 수락하고, 해당 활동을 수행하면서 목표를 쌓습니다.'},
 {section:'02 게임 시스템',title:'한 학기의 선택을 정산과 포트폴리오로 남깁니다',sub:'1학년 1학기 16주 전체 진행 결과',kind:'screen',img:'semester',label:'이번 시연의 결과',points:['평균 학점 3.6 / 4.5','체력 100, 스트레스 0','자금 460,000원, 진로 1'],bottom:'활동 16회 / 퀘스트 완료 7건 / 포트폴리오 17건',sec:20,script:'16주를 마치면 학기 평균과 종료 상태를 정산합니다. 이번 시연에서는 평균 3.6, 체력 100, 스트레스 0, 자금 46만 원과 진로역량 1을 기록했습니다. 활동 16회와 퀘스트 완료 7건이 남았고, 휴식을 제외한 성과 기록은 포트폴리오 17건으로 정리됩니다.'},
 {section:'03 구현 및 시연',title:'공부의 이득과 부담을 함께 계산합니다',sub:'4.8초 반복 시연   활동 선택과 결과 확인',kind:'gif',gif:'study',label:'활동 규칙 계산',points:['Rules.Apply','학점 +0.2','체력 -10, 스트레스 +10'],bottom:'RunStore.CommitActivity에서 활동과 결과를 저장',sec:20,script:'공부는 활동 종류를 열거형으로 관리하고 Rules에서 변화량을 계산합니다. 실행 시에는 활동과 결과를 한 번에 저장해, 같은 주에 중복 확정되지 않도록 했습니다. 화면에서는 공부로 오른 학점과 줄어든 체력, 증가한 스트레스를 전후 수치로 확인할 수 있습니다.'},
 {section:'03 구현 및 시연',title:'아르바이트는 생활비와 컨디션에 반영합니다',sub:'4.8초 반복 시연   아르바이트 선택과 결과',kind:'gif',gif:'work',label:'공통 활동 처리',points:['자금 +40,000원','체력 -8','스트레스 +5'],bottom:'같은 규칙 처리 구조에 활동별 변화량을 적용',sec:15,script:'아르바이트도 같은 활동 처리 구조를 사용하고 변화량만 다르게 적용합니다. 한 번의 근로로 4만 원을 벌지만 체력이 줄고 스트레스가 오릅니다. 이처럼 학점과 생활비, 컨디션 사이에서 선택하도록 구성했습니다.'},
 {section:'03 구현 및 시연',title:'휴식으로 다음 활동을 준비합니다',sub:'4.8초 반복 시연   휴식 선택과 상태 회복',kind:'gif',gif:'rest',label:'회복과 범위 제한',points:['체력 +15','스트레스 -12','수치는 허용 범위로 제한'],bottom:'Rules.Clamp로 체력과 스트레스 등의 범위를 유지',sec:15,script:'휴식은 체력을 15 회복하고 스트레스를 12 낮춥니다. 상태 값은 규칙에 따라 허용 범위를 넘지 않도록 제한합니다. 공부나 근로를 계속 누르는 대신 중간에 회복을 선택할 이유를 만들었습니다.'},
 {section:'03 구현 및 시연',title:'일정 수정은 저장 전까지 초안으로 관리합니다',sub:'4.8초 반복 시연   요일별 계획 변경과 저장',kind:'gif',gif:'schedule',label:'초안과 확정 구분',points:['ScheduleView: 초안 수정','SavePlan: 확정 저장','미저장 변경 시 폐기 확인'],bottom:'설정에서는 글자 크기와 화면 옵션을 별도 저장',sec:20,script:'일정표는 현재 계획을 바로 덮어쓰지 않고 초안으로 편집합니다. 일정 확정을 누를 때만 저장하고, 수정한 채 나가면 변경을 버릴지 확인합니다. 글자 크기와 화면 옵션은 회차와 별도 설정으로 저장해 플레이 데이터와 분리했습니다.'},
 {section:'03 구현 및 시연',title:'외부 공지는 읽기, 검토, 승인 후 반영합니다',sub:'8.8초 반복 시연   고용24 프로그램 10건 가져오기',kind:'gif',gif:'data_import',label:'파일 연동과 검증',points:['XlsxReader: 첫 시트 읽기','QuestCatalog: 필수값 검증','RunStore.Approve: 승인 저장'],bottom:'현재 검증 범위: 사용자 복사본 기반 엑셀 연동. 실시간 자동 크롤링은 추후 통합',sec:30,script:'정보 수집과 게임은 엑셀, CSV, JSON 등의 공통 형식으로 연결하도록 설계했습니다. 게임에서는 파일을 읽은 뒤 필수값, 중복 ID, 날짜와 주소를 검사하고, 사람이 검토해 승인한 자료만 목록에 반영합니다. 이번에는 고용24 목록 복사본으로 만든 10건을 검증했습니다. 실제 웹 자동 수집을 완료했다는 의미는 아니며, 신청 마감일이 없는 항목은 운영 종료일을 시연용 임시값으로 썼습니다.'},
 {section:'03 구현 및 시연',title:'활동 목표를 완료하면 이력으로 누적합니다',sub:'각 4.8초 반복 시연   퀘스트 수락과 진로 특강',kind:'gif',gif:'quests',extraGif:'career',extraLabel:'진로 특강 참여',label:'퀘스트 상태 관리',points:['수락 후 목표 횟수 누적','달성 보상을 한 번 기록'],bottom:'장학금, 공모전, 학사 일정, 진로 특강을 첫 학기에서 검증',sec:20,script:'퀘스트는 수락, 진행, 완료 상태를 관리합니다. 목표 활동을 할 때 진행 횟수가 올라가고, 목표를 채우면 보상을 한 번 기록합니다. 첫 학기에서는 장학금과 공모전, 학사 일정, 진로 특강을 포함해 7건의 완료 흐름을 확인했습니다.'},
 {section:'03 구현 및 시연',title:'정산을 저장하고 같은 상태로 이어갑니다',sub:'5.8초 저장과 복원 / 4.8초 포트폴리오 반복 시연',kind:'gif',gif:'save_resume',extraGif:'portfolio',extraLabel:'포트폴리오 분류',label:'저장 실패도 처리',points:['JSON 저장과 이전본 백업','실패 시 복원하고 재시도'],bottom:'저장 성공 후에만 종료. 다시 게임 시작을 누르면 저장한 학기 정산으로 복귀',sec:20,script:'저장은 JSON 파일과 이전 정상본 백업으로 처리합니다. 저장 실패 시에는 변경을 되돌리고 재시도 창을 띄우며, 성공했을 때만 종료합니다. 다시 실행하면 저장된 진행 단계에 따라 학기 정산 화면으로 돌아오므로, 다음 학기로 바로 넘어가지 않고 결과를 다시 확인할 수 있습니다.'},
 {section:'04 기대효과',title:'지원 정보를 일찍 접하고 자신의 선택을 돌아봅니다',sub:'학습 효과와 참여 효과는 후속 사용자 테스트에서 확인할 계획입니다',kind:'effects',sec:15,script:'기대효과는 필요한 정보를 일찍 접하고 대학생활 계획을 생각해 보게 하는 것입니다. 활동 결과와 포트폴리오를 통해 자신의 선택을 돌아볼 수 있습니다. 다만 실제 정보 인지도나 참여율 개선 효과는 재학생 테스트로 확인해야 합니다.'},
 {section:'05 추후계획',title:'DCU 모두의 창업 멘토링을 바탕으로 구체화합니다',sub:'창업 준비와 게임 완성도 개선을 함께 진행합니다',kind:'roadmap',sec:30,script:'현재 모두의 창업에 선정되어 멘토링을 진행하고 있습니다. 이를 바탕으로 먼저 게임의 재미와 UI를 다듬고, 캐릭터 리소스와 사용권을 정리하겠습니다. 다음으로 실제 수집 프로그램을 연결하고, DCU 재학생에게 테스트해 정보와 게임의 활용성을 검증할 계획입니다. 게임 중심 사업화와 정보 서비스 확장 방향을 비교한 뒤 사업모델, 출시 범위와 창업 절차를 구체화하겠습니다.'},
 {section:'마무리',title:'정보를 읽는 데서 대학생활을 경험하는 게임으로',sub:'CampusForge   이성재, 신재윤',kind:'closing',sec:10,script:'대학생 키우기는 대학 정보를 주간 선택과 성장 경험으로 연결하는 프로젝트입니다. 검증한 첫 학기 흐름을 바탕으로 완성도와 데이터 연동을 높이겠습니다. 감사합니다.'}
];
function panel(slide,heading,lines,bottom){text(slide,'Panel heading',heading,944,219,285,42,17,teal,true);lines.forEach((line,i)=>text(slide,'Implementation detail '+i,line,944,285+i*57,285,49,14,ink,false));if(bottom)text(slide,'Scope note',bottom,56,659,1173,28,10.5,muted);}
let cursor=0;const scriptLines=['CampusForge 캡스톤디자인 최종발표 대본','블랜디드매시업프로젝트 / 발표자: 이성재, 신재윤','총 16페이지 / 목표 5분 (300초)','GIF는 PowerPoint 슬라이드 쇼에서 자동 반복 재생됩니다. 설명 중에는 다음 페이지로 넘기면 됩니다.',''];
const fmt=s=>`${String(Math.floor(s/60)).padStart(2,'0')}:${String(s%60).padStart(2,'0')}`;
for(let i=0;i<pages.length;i++){
 const c=pages[i],s=p.slides.add({layoutId:layout.id});
 if(c.kind!=='cover'){fillLayoutSlot(s,title,c.title);fillLayoutSlot(s,subtitle,c.sub);text(s,'Section',c.section,55,59,1170,22,11.5,teal,true);}
 if(c.kind==='cover'){
  text(s,'Title',c.title,55,115,560,95,42,ink,true);text(s,'Subtitle',c.sub,57,227,550,72,20);
  text(s,'Presenters','CampusForge\n팀장 이성재  /  팀원 신재윤',58,329,480,95,18);
  await image(s,assets.title,'실제 게임 타이틀 화면',{left:622,top:160,width:603,height:340});
  text(s,'Section overview','01 게임 개요     02 게임 시스템     03 구현 및 시연\n04 기대효과     05 추후계획',58,571,1150,80,17,teal,true);
 }
 else if(c.kind==='team'){
  text(s,'Leader name','팀장  이성재',65,239,540,58,29,ink,true);text(s,'Leader role','게임개발',66,309,520,47,23,teal,true);text(s,'Leader scope','프로젝트 총괄과 게임 기획\nUnity 시스템, UI, 퀘스트와 저장\n외부 데이터의 게임 반영',66,381,520,140,18);
  text(s,'Member name','팀원  신재윤',684,239,540,58,29,ink,true);text(s,'Member role','크롤링프로그램개발',685,309,535,47,23,teal,true);text(s,'Member scope','대학과 공공기관 정보 수집\nAI 기반 분류, 요약과 정제\n게임용 데이터 구조화',685,381,535,140,18);
  text(s,'Team interface','공통 데이터 형식으로 게임과 정보 수집 프로그램을 연결',66,601,1150,40,19,teal,true);
 }
 else if(c.kind==='overview'){
  text(s,'Panel heading','정보는 흩어져 있고\n준비할 것은 많습니다',56,225,495,100,25,ink,true);
  text(s,'Problem detail','장학금과 비교과, 진로 지원을\n대학생활의 목표로 구성',57,355,495,95,20);
  text(s,'Current scope','현재: 첫 학기 게임 흐름과 파일 연동\n다음: 실제 수집 프로그램 통합',57,510,495,90,17,teal);
  await image(s,assets.quests,'실제 학생지원 활동 화면',{left:586,top:238,width:642,height:361});
 }
 else if(c.kind==='screen'){
  await image(s,assets[c.img],'실제 Unity 화면 '+c.img,{left:55,top:200,width:824,height:463.5});panel(s,c.label,c.points,null);
  if(c.bottom)text(s,'Result summary',c.bottom,56,669,1168,20,10,muted);
 }
 else if(c.kind==='dual'){
  text(s,'Panel heading','요일별 일정 계획',56,221,560,38,19,teal,true);text(s,'Panel heading','학생지원 퀘스트',663,221,560,38,19,teal,true);
  await image(s,assets.schedule,'실제 일정표 화면',{left:55,top:278,width:563,height:317});await image(s,assets.quests,'실제 퀘스트 목록',{left:662,top:278,width:563,height:317});
  text(s,'Schedule distinction','계획 저장은 능력치와 주차를 바꾸지 않음',56,618,565,42,13);text(s,'Quest distinction','수락한 목표를 활동으로 진행',663,618,565,42,13);
 }
 else if(c.kind==='gif'){
  const m=media.find(x=>x.name===c.gif);
  await image(s,m.path,'반복 시연 GIF: '+c.gif,{left:55,top:200,width:824,height:463.5});panel(s,c.label,c.points,null);
  if(c.extraGif){text(s,'Secondary demo label',c.extraLabel+' (4.8초)',944,431,282,26,11,teal,true);await image(s,media.find(x=>x.name===c.extraGif).path,'반복 시연 GIF: '+c.extraGif,{left:944,top:468,width:280,height:157.5});}
  text(s,'Implementation scope',c.bottom,56,669,1168,20,10,muted);
 }
 else if(c.kind==='effects'){
  const cols=[['학생','지원 정보의 조기 발견','학년별 준비사항과\n활동 선택을 미리 경험'],['게임','선택에 대한 피드백','능력치 변화와 기록으로\n활동 결과를 돌아봄'],['확장','기관별 데이터 교체','공통 데이터 형식으로\n대학별 콘텐츠 확장 검토']];
  cols.forEach((v,j)=>{const x=57+j*399;text(s,'Audience '+j,v[0],x,233,360,40,17,teal,true);text(s,'Panel heading',v[1],x,299,360,62,21,ink,true);text(s,'Benefit '+j,v[2],x,393,360,110,18);});
  text(s,'Validation plan','검증할 항목: 정보 이해도, 플레이 지속 의향, 실제 프로그램 탐색 의향',58,597,1160,58,17,teal);
 }
 else if(c.kind==='roadmap'){
  text(s,'Current status','현재 진행',56,219,250,38,16,teal,true);text(s,'Current status detail','모두의 창업 선정과 멘토링\n이성재 1인 창업 준비',56,275,340,110,20,ink,true);
  const steps=[['1  게임 완성도','주간 선택의 재미와 UI 개선\n캐릭터 리소스와 사용권 정리'],['2  DCU 사용자 검증','실제 수집 프로그램 연결\n재학생 테스트와 피드백 반영'],['3  사업화 방향 구체화','게임과 정보 서비스 확장 비교\n출시 범위와 창업 절차 준비']];
  steps.forEach((v,j)=>{const y=218+j*139;text(s,'Panel heading',v[0],464,y,752,42,20,teal,true);text(s,'Plan detail '+j,v[1],465,y+51,752,72,17);});
  text(s,'Startup source','진행 상태: 제공된 12월 멘토링 전사본 기준 / DCU 모두의창업 공고: 창업교육센터',56,656,1170,28,9.5,muted);
 }
 else if(c.kind==='closing'){
  await image(s,assets.portfolio,'실제 첫 학기 포트폴리오',{left:55,top:212,width:856,height:481.5});
  text(s,'Panel heading','대학생 키우기',944,244,280,50,22,teal,true);text(s,'Closing detail','선택하고\n경험하고\n기록합니다',944,321,280,170,23);text(s,'Thanks','감사합니다',944,554,280,57,25,ink,true);
 }
 const timing=`${fmt(cursor)}–${fmt(cursor+c.sec)} / ${c.sec}초`;
 const sources=[`게임 캡처와 GIF: 실제 Unity 플레이, 2026-12-10; ${previous}/play_frames/markers.txt`,i===1?sourcePlan:'구현 근거: StudentMaker UIPrototype Scripts/Core 및 Scripts/UI'];
 if(i===14)sources.push('팀 진행 상태: 전체 전사본(외부 사용용)3.txt 및 5.txt, 12월 멘토링 전사본. 자동 전사 문장은 확정 증빙과 구분.',startupUrl);
 s.speakerNotes.text=makeSpeakerNotesParagraphs({cues:[timing,c.script],sources});
 scriptLines.push(`${String(i+1).padStart(2,'0')}페이지 | ${c.section||'타이틀'} | ${c.title}`,timing,c.script,'');cursor+=c.sec;
 const png=await s.export({format:'png',scale:1.25});await fs.writeFile(`${build}/slide_${String(i+1).padStart(2,'0')}.png`,new Uint8Array(await png.arrayBuffer()));
}
if(cursor!==300)throw new Error('Timing must total 300 seconds');
await fs.writeFile(out+'/CampusForge_최종발표_페이지별대본.txt','\uFEFF'+scriptLines.join('\r\n'),'utf8');
await fs.writeFile(build+'/pages.json',JSON.stringify(pages,null,2));
const candidate=build+'/candidate.pptx';await(await PresentationFile.exportPptx(p)).save(candidate);
const result=await finalizePresentation({workspaceDir,candidatePath:candidate,finalPath:out+'/CampusForge_캡스톤디자인_최종발표_완성본.pptx',pythonExecutable:runtime+'/python/python.exe',integrityValidatorPath:skill+'/container_tools/inspect_presentation_package_integrity.py',layoutValidatorPath:skill+'/container_tools/inspect_presentation_layout_geometry.py',layoutArgs:['--expected-slide-size-emu','12192000,6858000','--cover-role','preserve'],sourcePresentationPath:'C:/GitHub/StudentMaker/docs/presentation_refresh/output/StudentMaker_Expo_v3.pptx',fontPolicy:{basis:'design',families:[font]},requestedSlideCount:16,verifyArtifactToolImport:true,receiptPath:build+'/validation_final.json'});
console.log(JSON.stringify({final:result.finalPath,slideCount:16,seconds:cursor,byteCount:result.byteCount,layout:result.presentationLayout.findingCount}));
