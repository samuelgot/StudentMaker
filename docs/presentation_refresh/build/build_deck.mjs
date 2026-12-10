import fs from 'node:fs/promises';
import path from 'node:path';
import {createRequire} from 'node:module';
import {pathToFileURL} from 'node:url';
const runtime='C:/Program Files/WindowsApps/OpenAI.CodexPrimaryRuntime.v26-1209-891-0_26.1209.891.0_x64__3k8sg7r9htsxt/dependencies';
// This Windows workspace disallows hard links. Preserve exclusive publication
// semantics with a normal copy when the finalizer's final hard link is blocked.
const nativeLink=fs.link;
fs.link=async (source,target)=>{try{return await nativeLink(source,target);}catch(error){if(error.code!=='EPERM')throw error;return fs.copyFile(source,target,1);}};
const require=createRequire(runtime+'/node/runtime-entry.cjs');
const {PresentationFile,FileBlob}=await import(pathToFileURL(require.resolve('@oai/artifact-tool')).href);
const skill='C:/Users/USER/.codex/plugins/cache/openai-primary-runtime/presentations/26.1209.11451/skills/presentations';
const {defineLayoutSlot,fillLayoutSlot,addSlideNumber}=await import(pathToFileURL(skill+'/container_tools/native_layout_slots.mjs').href);
const {makeSpeakerNotesParagraphs,finalizePresentation}=await import(pathToFileURL(skill+'/container_tools/artifact_tool_utils.mjs').href);
const workspaceDir='C:/GitHub/StudentMaker/docs/presentation_refresh';
const dir=workspaceDir+'/build';const output=workspaceDir+'/output';
const a=JSON.parse(await fs.readFile(dir+'/assets.json','utf8'));
async function imageBlob(file){const bytes=await fs.readFile(file);return bytes.buffer.slice(bytes.byteOffset,bytes.byteOffset+bytes.byteLength);}
const p=await PresentationFile.importPptx(await FileBlob.load('C:/GitHub/StudentMaker_Expo_v2.pptx'));
// Source slides consist of a single flattened mockup each. Rebuild editable type
// in the same visual language, replacing every mockup with a real game capture.
p.slides.keep([]);
const font='Malgun Gothic',ink='#173342',teal='#117D73',cream='#F8F5EF';
const master=p.masters.add('CampusForge actual-play master');master.background.fill=cream;
const layout=p.layouts.add('Actual game screen and character');layout.setParentLayoutId(master.id);
function box(scope,name,text,x,y,w,h,size,color=ink,bold=false){const s=scope.shapes.add({name,geometry:'textbox',position:{left:x,top:y,width:w,height:h},fill:'none',line:{style:'solid',fill:'none',width:0}});s.text=text;s.text.style={typeface:font,fontSize:`${size}pt`,color,bold,insets:0,verticalAlignment:'top',wrap:'none',autoFit:'none'};return s;}
box(master,'Brand','CampusForge   /   캡스톤디자인 전시',55,28,1000,27,11.5,teal,true);
box(master,'Source footer','대학생 키우기   /   실제 플레이 캡처',55,692,1030,20,9,'#6C7F88');
addSlideNumber(master,{position:{left:1195,top:691,width:45,height:22},style:{typeface:font,fontSize:'11pt',bold:true,color:ink,alignment:'right',insets:0}});
const title=defineLayoutSlot(layout,{name:'Title',type:'title',index:0,position:{left:55,top:72,width:1170,height:56},style:{typeface:font,fontSize:'30pt',bold:true,color:ink,insets:0,wrap:'none'}});
const subtitle=defineLayoutSlot(layout,{name:'Subtitle',type:'subtitle',index:1,position:{left:56,top:140,width:1168,height:40},style:{typeface:font,fontSize:'17pt',color:ink,insets:0,wrap:'none'}});
const slides=[
 {title:'대학생 키우기',sub:'이번 주, 무엇을 선택하시겠어요?',img:'title',sprite:'idle_backpack',label:'실제 플레이 시연',body:'기본 이름 대학생\n1학년 1학기 시작',cue:'타이틀의 게임 시작으로 입학합니다. 처음부터 공부, 아르바이트, 휴식의 균형을 선택하는 게임임을 소개합니다.'},
 {title:'이번 주, 무엇을 선택할까요?',sub:'확정하기 전에 학점, 체력, 스트레스와 자금의 변화를 확인합니다',img:'study_select',sprite:'study',label:'한 주에 하나의 선택',body:'공부\n아르바이트\n휴식',cue:'공부를 고른 상태에서 오른쪽 예상 변화를 먼저 짚습니다. 선택하기를 눌러야 실제 주간 활동이 확정됩니다.'},
 {title:'공부를 선택한 한 주',sub:'학점 +0.2   체력 -10   스트레스 +10',img:'study_result',sprite:'study',label:'학업과 컨디션의 균형',body:'공부 목표를 채우면\n장학금 퀘스트도 완료',cue:'공부의 대가로 체력과 스트레스가 바뀝니다. 활동 결과에 완료한 장학금 퀘스트가 함께 나타납니다.'},
 {title:'아르바이트로 생활비를 마련하다',sub:'자금 +40,000원   체력 -8   스트레스 +5',img:'work_result',sprite:'work',label:'생활비를 위한 선택',body:'이번 주의 수입과\n몸 상태를 함께 확인',cue:'학점만 높이는 대신 생활비를 확보하는 선택을 보여줍니다. 결과 화면에서 선택 전후 금액을 비교합니다.'},
 {title:'쉬어 가며 다음 주를 준비하다',sub:'체력 +15   스트레스 -12',img:'rest_result',sprite:'rest',label:'휴식도 전략',body:'회복한 상태로\n다음 활동을 준비',cue:'휴식은 주차를 소비하지만 체력과 스트레스를 회복합니다. 공부와 근로를 지속하기 위한 관리 수단입니다.'},
 {title:'일정을 바꾸고 한 주를 계획하다',sub:'요일별 예정 활동을 수정하고 일정 확정으로 저장합니다',img:'schedule',sprite:'idle_backpack',label:'계획과 실행',body:'일정표는 계획 저장\n실제 변화는 활동 확정',cue:'월요일 계획을 수업에서 공부로 바꾸는 실제 화면입니다. 일정 저장 자체는 주차와 능력치를 바꾸지 않습니다.'},
 {title:'대학생활의 기회를 발견하다',sub:'장학금과 공모전, 진로 특강을 골라 목표를 진행합니다',img:'quests',sprite:'career',label:'관심 있는 활동 수락',body:'장학금 신청 준비\n공모전 팀 참가\n학사 일정 확인',cue:'가상 학생지원 활동을 수락한 뒤 공부와 휴식 등의 행동으로 목표를 진행합니다. 공모전은 팀 참가 형태를 기록합니다.'},
 {title:'고용24 공지가 게임 속 퀘스트로',sub:'엑셀 10건을 읽고 검토한 뒤 가상 자료로 승인했습니다',img:'work24',sprite:'career',label:'출처와 대상 확인',body:'사용자 제공 복사본\n신청 마감일은 미제공\n운영 종료일을 임시 사용',cue:'실시간 크롤링이 아니라 사용자가 제공한 고용24 목록 10건을 엑셀로 정리했습니다. 실제 자격과 신청 여부는 고용24에서 별도로 확인하며, 게임에서는 시연용 가상 자료입니다.'},
 {title:'진로 특강으로 경험을 쌓다',sub:'특강 참여로 체력 -5, 진로역량 +1을 기록합니다',img:'career',sprite:'career',label:'선택을 경험으로',body:'특강 참여 이력이\n포트폴리오에 누적',cue:'한 주 활동으로 진로 특강을 진행하고 결과에 진로역량 상승과 관련 퀘스트 완료를 기록합니다.'},
 {title:'한 학기의 성과',sub:'1학년 1학기 16주를 마치고 학점과 생활 상태를 정산합니다',img:'semester',sprite:'study',label:'평균 학점 3.6 / 4.5',body:'체력 100\n스트레스 0\n자금 460,000원\n진로역량 1',cue:'학기 평균 3.6은 16주 평균이며 상단의 마지막 주 학점 4.0과 구분합니다. 공부 5회, 근로 4회, 휴식 6회, 진로 특강 1회를 실제 진행했습니다.'},
 {title:'내 선택이 남긴 대학생활',sub:'기록을 분야별로 펼쳐 보고 활동 당시의 전후 수치를 확인합니다',img:'portfolio',sprite:'idle_backpack',label:'포트폴리오 17건',body:'활동 16회\n퀘스트 완료 7건\n공부, 근로, 진로 성과',cue:'휴식 활동은 성과 목록에서 제외하므로 주간 활동 16회와 퀘스트 보상 7건 가운데 포트폴리오에는 17건이 남습니다. 프로젝트 태그는 분야와 중복 집계할 수 있습니다.'},
 {title:'정산을 저장하고 다시 이어가기',sub:'저장 후 종료를 누르면 진행을 보관하고 게임을 종료합니다',img:'save_quit',sprite:'idle_backpack',label:'다음에도 이어서',body:'다시 게임 시작\n저장한 정산 화면 복원\n원할 때 다음 학기로',cue:'저장 성공 후에만 종료합니다. 실패하면 재시도 창을 띄웁니다. 저장된 회차가 있으면 타이틀의 게임 시작으로 학기 정산 상태를 이어갑니다.'}
];
for(let i=0;i<slides.length;i++){
 const c=slides[i];const slide=p.slides.add({layoutId:layout.id});
 fillLayoutSlot(slide,title,c.title);fillLayoutSlot(slide,subtitle,c.sub);
 const screen=slide.images.add({blob:await imageBlob(a[c.img]),contentType:'image/png',alt:`실제 Unity 플레이 캡처: ${c.img}`,fit:'contain',position:{left:56,top:212,width:824,height:463.5}});
 screen.name='Actual gameplay screenshot';
 slide.images.add({blob:await imageBlob(a['sprite_'+c.sprite]),contentType:'image/png',alt:'게임에서 사용하는 캐릭터 스프라이트',fit:'contain',position:{left:962,top:397,width:240,height:267}});
 box(slide,'Panel heading',c.label,932,220,310,33,15,teal,true);
 box(slide,'Feature detail',c.body,933,270,307,130,14,ink,false);
 slide.speakerNotes.text=makeSpeakerNotesParagraphs({cues:[c.cue],sources:[`Unity 실제 플레이 캡처, 2026-12-10: ${a[c.img]}`, '스타일 기준: 2026-12-01 StudentMaker_Expo_v2.pptx']});
 const png=await slide.export({format:'png',scale:1.25});await fs.writeFile(`${dir}/slide_${String(i+1).padStart(2,'0')}.png`,new Uint8Array(await png.arrayBuffer()));
 const layoutBlob=await slide.export({format:'layout'});await fs.writeFile(`${dir}/slide_${String(i+1).padStart(2,'0')}.layout.json`,await layoutBlob.text());
}
await fs.writeFile(dir+'/deck_manifest.json',JSON.stringify(slides,null,2));
const draft=dir+'/candidate.pptx';await(await PresentationFile.exportPptx(p)).save(draft);
console.log('Exported 12-slide draft using actual gameplay captures.');
const result=await finalizePresentation({workspaceDir,candidatePath:draft,finalPath:output+'/StudentMaker_Expo_v3.pptx',pythonExecutable:runtime+'/python/python.exe',integrityValidatorPath:skill+'/container_tools/inspect_presentation_package_integrity.py',layoutValidatorPath:skill+'/container_tools/inspect_presentation_layout_geometry.py',layoutArgs:['--expected-slide-size-emu','12192000,6858000','--cover-role','preserve'],sourcePresentationPath:'C:/GitHub/StudentMaker_Expo_v2.pptx',fontPolicy:{basis:'design',families:[font]},requestedSlideCount:12,verifyArtifactToolImport:true,receiptPath:dir+'/final_validation_v3.json'});
console.log(JSON.stringify(result));
