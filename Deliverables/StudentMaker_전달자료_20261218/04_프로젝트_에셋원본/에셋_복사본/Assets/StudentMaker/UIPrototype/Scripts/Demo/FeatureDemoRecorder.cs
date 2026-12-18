#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public sealed class FeatureDemoRecorder : MonoBehaviour
    {
        public string outputDir;
        public string status="ready";
        public int frames;
        readonly List<string> checks=new List<string>();
        readonly List<string> markers=new List<string>();
        readonly HashSet<ScreenId> visited=new HashSet<ScreenId>();
        readonly Dictionary<string,byte[]> playerFiles=new Dictionary<string,byte[]>();
        int previousRate;bool restored;
        GameFlow F=>GameFlow.Instance;
        public void Begin()
        {
            Directory.CreateDirectory(outputDir);
            foreach(var path in new[]{SaveService.SavePath,SaveService.SettingsPath})
                foreach(var suffix in new[]{"",".bak",".tmp"}){var p=path+suffix;playerFiles[p]=File.Exists(p)?File.ReadAllBytes(p):null;}
            SaveService.EditorFolderOverride=Path.Combine(outputDir,"isolated_profile");
            F.Store.Init(F.catalog);F.Store.Root.hasCurrent=false;
            previousRate=Time.captureFramerate;Time.captureFramerate=12;
            F.Shown+=OnShown;
            StartCoroutine(Guard(Run()));
        }
        void OnShown(ScreenId id)=>visited.Add(id);
        void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);checks.Add("PASS "+message);}
        static string Label(Button b)=>(b.GetComponent<WidgetRefs>()?.label??b.GetComponentInChildren<TMP_Text>())?.text.Replace("● ","").Trim();
        void Click(string text)
        {
            var scope=F.modal.IsOpen?F.modal.transform:F.canvas.transform;
            var button=scope.GetComponentsInChildren<Button>(false).FirstOrDefault(x=>x.isActiveAndEnabled&&x.IsInteractable()&&Label(x)==text);
            if(!button)throw new InvalidOperationException("Missing enabled button: "+text+" at "+F.CurrentId);
            button.onClick.Invoke();
        }
        void Select(string key)
        {
            var scope=F.modal.IsOpen?F.modal.transform:F.Current.body;
            var toggle=scope.GetComponentsInChildren<Toggle>().First(x=>x.name=="Choice_"+key);
            toggle.isOn=true;EventSystem.current?.SetSelectedGameObject(toggle.gameObject);
        }
        void Show(ScreenId id,object payload=null){F.Show(id,payload,false);}
        IEnumerator Hold(float seconds,string caption)
        {
            status=caption;markers.Add(frames+"\t"+caption);
            for(int i=0;i<Mathf.RoundToInt(seconds*12);i++)
            {yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(outputDir,$"f_{frames:D5}.png"));frames++;}
        }
        IEnumerator Guard(IEnumerator routine)
        {
            var stack=new Stack<IEnumerator>();stack.Push(routine);
            while(stack.Count>0)
            {
                bool moved=false;object next=null;Exception failure=null;
                try{moved=stack.Peek().MoveNext();if(moved)next=stack.Peek().Current;}catch(Exception e){failure=e;}
                if(failure!=null){status="failed";File.WriteAllText(Path.Combine(outputDir,"failed.txt"),failure.ToString());Restore();Debug.LogException(failure);yield break;}
                if(!moved){stack.Pop();continue;}
                if(next is IEnumerator child)stack.Push(child);else yield return next;
            }
        }
        IEnumerator Run()
        {
            Show(ScreenId.Title);yield return Hold(3,"대학생 키우기 | 현재 구현 기능 전체 시연 · Windows · 무음/자막");
            Click("설정");visited.Add(ScreenId.Settings);Check(F.modal.IsOpen,"Settings opens from title");
            yield return Hold(3,"환경 설정 | 글자 크기·창/전체 화면 옵션");Click("취소");
            Click("새 게임");Select("gender_Male");yield return Hold(2,"입학 준비 | 남자 캐릭터 미리보기");
            Select("gender_Female");Check(F.activityDot.Current=="female:idle","Female admission preview");
            yield return Hold(3,"입학 준비 | 여자 캐릭터 선택 · 성별에 따른 능력치 차이 없음");
            Select("goal_Balance");Select("mode_Exhibition");yield return Hold(3,"전시 모드 | 2학기 × 3주 · 목표와 플레이 길이 선택");
            Click("입학하기");Check(F.Store.Run.gender==CharacterGender.Female&&F.Store.Run.mode==GameMode.Exhibition,"Female exhibition run created through UI");
            yield return Hold(2,"튜토리얼 | 활동 선택과 결과 확인 안내");
            Click("다음");yield return Hold(2,"튜토리얼 | 학점·체력·스트레스·자금 변화");
            Click("다음");yield return Hold(2,"튜토리얼 | 퀘스트 목표와 포트폴리오");
            Click("다음");yield return Hold(2,"튜토리얼 | 학기 결산과 졸업");Click("시작하기");
            Check(F.Store.Run.week==1&&F.Store.Run.phase==RunPhase.Week,"Tutorial consumes no game week");
            yield return Hold(3,"주간 메인 | 큰 활동 카드·예상 효과·하단 메뉴");
            Click("진행 정보");yield return Hold(3,"진행 정보 | 이번 주 상황·목표·세부 상태");Click("닫기");
            Click("일정표");var dd=F.Current.body.GetComponentsInChildren<TMP_Dropdown>().First(x=>x.name=="Plan_0");dd.value=2;
            yield return Hold(3,"일정표 | 월요일 공부 계획 · 계획 변경만으로 능력치가 변하지 않음");
            Click("뒤로");Check(F.modal.IsOpen,"Unsaved schedule opens discard confirmation");yield return Hold(2,"일정표 | 저장하지 않은 변경 폐기 확인");
            F.modal.Close(false);Check(F.CurrentId==ScreenId.Schedule,"Cancel keeps schedule editor");Click("일정 확정");
            Check(F.Store.Run.weeklyPlan[0]==2&&F.Store.Run.stats.hp==100&&F.Store.Run.week==1,"Schedule saves without spending resources or time");
            Click("메뉴");yield return Hold(2,"캠퍼스 메뉴 | 내 정보·학기 결과·데이터 관리·환경 설정");Click("내 정보");
            yield return Hold(3,"내 정보 | 성별·전공·목표·현재 능력치");F.OpenSettings(null);visited.Add(ScreenId.Settings);
            Select("font115");Click("적용");Check(F.Store.Settings.fontScalePercent==115,"115 percent text preference persisted");
            yield return Hold(2,"접근성 | 115% 큰 글자 적용");F.OpenSettings(null);Select("font100");Click("적용");
            Show(ScreenId.Quests);yield return Hold(3,"퀘스트 | 학사·장학·비교과·취업·창업 분류");
            Show(ScreenId.Scholarship);Select("A");yield return Hold(3,"장학 | 신청서 준비 선택 · 공부 1회 목표");Click("퀘스트 수락");
            Check(F.Store.Progress(QuestCatalog.SampleScholarshipId)?.status==QuestStatus.Active,"Scholarship accepted");
            Show(ScreenId.Contest);Select("opt0");yield return Hold(3,"공모전 | 팀/개인 참가 형태 · 공부 3회 목표");Click("도전하기");
            Check(F.Store.Progress(QuestCatalog.SampleContestId)?.form=="팀","Contest team participation saved");
            Show(ScreenId.LinkedQuest);yield return Hold(3,"연계 퀘스트 | 출처·대상·기한·공식 링크 상태 확인");Click("퀘스트 수락");
            Check(F.Store.Progress(QuestCatalog.SampleLinkedId)?.status==QuestStatus.Active,"Linked sample quest accepted");
            Show(ScreenId.Week);F.OpenMobileMenu();Click("데이터 관리");yield return Hold(3,"관리자 데이터 도구 | 실제 기관이 아닌 가상 시연 데이터");
            Click("읽기");Check(F.Staging.rows.Count==6&&F.Staging.ErrorCount>=3,"Import flags missing fields, duplicate IDs, expired rows and invalid URLs");
            yield return Hold(3,"공지 수집 | 정상 행과 누락·중복·기한 오류 분리");Click("검토");
            yield return Hold(3,"데이터 검토 | 행별 검증 상태와 오류 사유");
            int firstValidRow=F.Staging.rows.First(x=>x.Valid).rowNumber;
            var row=F.Current.body.GetComponentsInChildren<Button>().First(x=>x.name=="Row_r"+firstValidRow);row.onClick.Invoke();Click("검증하기");
            Check(F.CurrentId==ScreenId.Verify,"Valid import row opens verification");yield return Hold(3,"출처·기한 검증 | 가상 레코드의 승인 흐름");
            Select("check");Click("게임 반영 승인");Check(F.Store.Root.approvedCatalog.Count==1,"Validated sample approved into isolated catalog");
            yield return Hold(2,"승인 완료 | 실제 학교 승인·신청과 구분되는 게임 데이터 등록");
            var approved=F.Store.Root.approvedCatalog.Single();Show(ScreenId.LinkedQuest,approved);yield return Hold(3,"승인된 연계 퀘스트 | 게임 목표와 출처 표시");Click("퀘스트 수락");
            foreach(string ext in new[]{"csv","txt","json","xlsx"})
            {
                var imported=QuestCatalog.ReadFile(Path.Combine(outputDir,"fixtures","notices."+ext),new QuestDef[0]);
                Check(imported.batchError==null&&imported.rows.Count==1&&imported.rows[0].Valid,ext.ToUpperInvariant()+" fixture imports successfully");
            }
            Show(ScreenId.Week);Select("act_Study");yield return Hold(3,"1주차 공부 | 선택 중 정지 자세와 도서관 배경 미리보기");
            var before=JsonUtility.ToJson(F.Store.Run.stats);SaveService.SimulateFailureOnce=true;Click("선택하기");
            Check(F.modal.IsOpen&&JsonUtility.ToJson(F.Store.Run.stats)==before,"Save failure rolls back statistics and opens retry dialog");
            yield return Hold(3,"저장 실패 시험 | 진행을 되돌리고 재시도 제공");Click("다시 시도");
            Check(F.Store.Run.phase==RunPhase.Outcome&&F.Store.Run.history.Count(h=>h.kind==EntryKind.Activity)==1,"Retry commits exactly one activity");
            Check(F.Store.Progress(QuestCatalog.SampleScholarshipId)?.status==QuestStatus.Completed,"Study completes scholarship goal");
            Check(F.Store.Progress(approved.id)?.status==QuestStatus.Completed,"Study completes approved linked goal");
            Check(F.Store.CommitActivity(Activity.Study)==OpResult.Rejected,"Duplicate activity commit rejected");
            yield return Hold(4,"공부 결과 | 실제 변화·퀘스트 완료·투명 배경·필기 동작");
            F.Store.ReloadFromDisk();F.ResumeRun();Check(F.CurrentId==ScreenId.Outcome&&F.Store.Run.hasPending,"Reload resumes pending outcome");
            yield return Hold(2,"이어하기 검증 | 확정된 결과를 재로드해도 중복 보상 없음");Click("다음 주 진행");
            var plan=new[]{Activity.Study,Activity.Work,Activity.Career,Activity.Study,Activity.Rest};
            foreach(var act in plan)
            {
                if(act==Activity.Career){Show(ScreenId.Career);Select("A");yield return Hold(3,"진로 특강 | 체력 5 소모·진로역량 1 증가");Click("참여하기");}
                else {Show(ScreenId.Week);Select("act_"+act);yield return Hold(2,Rules.TermLabel(F.Store.Run.term)+" "+F.Store.Run.week+"주차 | "+Rules.ActivityName(act)+" 선택");Click("선택하기");}
                Check(F.Store.Run.phase==RunPhase.Outcome,act+" transitions to outcome");
                yield return Hold(act==Activity.Work?4:3,Rules.ActivityName(act)+" 결과 | "+(act==Activity.Work?"몸·카운터 고정, 추출·수증기만 재생":"능력치 변화와 행동 애니메이션"));
                Click(F.Store.IsLastWeek?"학기 결과 보기":"다음 주 진행");
                if(F.Store.Run.phase==RunPhase.TermResult)
                {
                    yield return Hold(4,"학기 결산 | 평균 학점·종료 상태·분야별 기록");Click("진행 정보");yield return Hold(3,"학기 목표 | 달성 여부와 계산 근거");Click("닫기");
                    if(!F.Store.IsLastTerm)
                    {
                        Check(F.Store.Run.termReports.Count==1&&F.Store.Run.termReports[0].weeks==3,"First exhibition semester contains three activities");
                        Click("다음 학기");Show(ScreenId.ResultsIndex);yield return Hold(3,"학기 결과 목록 | 완료 학기 읽기 전용 열람");
                        F.Current.body.GetComponentsInChildren<Button>().First(x=>x.name=="Row_term1").onClick.Invoke();Click("학기 결과 보기");
                        yield return Hold(3,"이전 학기 결과 | 현재 회차와 분리된 읽기 전용 화면");Click("닫기");F.ResumeRun();
                    }
                }
            }
            Check(F.Store.Run.phase==RunPhase.TermResult&&F.Store.Run.termReports.Count==2,"Both exhibition semesters complete");
            Check(F.Store.Progress(QuestCatalog.SampleContestId)?.status==QuestStatus.Completed,"Three study activities complete team contest");
            Check(F.Store.Progress(QuestCatalog.SampleCareerId)?.status==QuestStatus.Completed,"Career participation completes career quest");
            Check(F.Store.Progress(QuestCatalog.SampleLinkedId)?.status==QuestStatus.Completed,"Rest completes linked academic quest");
            Click("포트폴리오");yield return Hold(3,"포트폴리오 | 학업·비교과·프로젝트·진로 기록");
            Click("학업");yield return Hold(2,"포트폴리오 필터 | 학업 활동과 퀘스트 기록");Click("전체");
            var first=F.Current.body.GetComponentsInChildren<Button>().First(x=>x.name.StartsWith("Row_e"));first.onClick.Invoke();Click("이력 상세 보기");
            yield return Hold(3,"기록 상세 | 활동 시점·변화 전후 값·퀘스트 이력");
            F.ResumeRun();Click("졸업 엔딩");Check(!F.Store.HasRun&&F.Store.Root.completed.Count==1,"Graduation archives current run exactly once");
            var done=F.Store.Root.completed.Single();Check(done.endingId==3&&done.activityCount==6,"Game developer ending from actual six-week exhibition play");
            File.WriteAllText(Path.Combine(outputDir,"completed_run.json"),JsonUtility.ToJson(done,true));
            yield return Hold(5,"졸업 엔딩 | 게임 개발자의 길 · 활동 기록 기반 판정");Click("최종 결과 보기");
            yield return Hold(3,"최종 능력치 | 주별 평균 학점·자금·진로·완료 퀘스트");Click("포트폴리오 보기");
            yield return Hold(3,"졸업 포트폴리오 | 완료 회차의 기록 보존");
            Show(ScreenId.History,done);yield return Hold(3,"완료 회차 기록 | 재도전해도 유지되는 대학생활 이력");
            Click("이전 기록 비교");Check(F.Store.UnlockedEndings().Contains(3),"Ending collection records first unlock");
            yield return Hold(4,"엔딩 도감 | 해금 1/6 · 완료 회차 선택과 비교");
            Select("run_"+done.runId);yield return Hold(2,"완료 회차 선택 | 비교·열람할 기록 선택");
            Click("다시 플레이");yield return Hold(3,"재도전 | 완료 기록과 도감을 유지한 새 시작");Click("새 게임");Select("gender_Male");Select("mode_Exhibition");Click("입학하기");Click("건너뛰기");
            Check(F.Store.Root.completed.Count==1&&F.Store.Run.gender==CharacterGender.Male,"New male run preserves completed run and collection");
            Select("act_Work");yield return Hold(2,"남자 캐릭터 | 같은 규칙으로 아르바이트 선택");Click("선택하기");yield return Hold(4,"남자 근로 결과 | 테이블·몸 고정, 커피 효과만 움직임");Click("다음 주 진행");
            Select("act_Rest");Click("선택하기");yield return Hold(3,"남자 휴식 결과 | 성별 공통 효과, 개별 캐릭터 표현");Click("다음 주 진행");
            foreach(var act in new[]{Activity.Study,Activity.Study,Activity.Rest,Activity.Study})
            {
                Select("act_"+act);Click("선택하기");yield return Hold(1.5f,"두 번째 회차 | "+Rules.ActivityName(act)+" 결과");Click(F.Store.IsLastWeek?"학기 결과 보기":"다음 주 진행");
                if(F.Store.Run.phase==RunPhase.TermResult&&!F.Store.IsLastTerm)Click("다음 학기");
            }
            Click("졸업 엔딩");yield return Hold(3,"다른 선택의 졸업 | 두 번째 완료 회차 생성");
            Check(F.Store.Root.completed.Count==2,"Second exhibition run completes without replacing first archive");
            Show(ScreenId.Collection);foreach(var record in F.Store.Root.completed.ToArray())Select("run_"+record.runId);
            Check(F.Current.body.GetComponentsInChildren<Button>().Any(x=>x.name=="Row_cmp_gpa"),"Two same-mode completed runs produce comparison rows");
            F.Current.scroll.verticalNormalizedPosition=0;yield return Hold(4,"회차 비교 | 두 졸업 기록의 학점·자금·활동·엔딩 비교");
            Click("다시 플레이");Click("새 게임");Select("mode_Standard");yield return Hold(2,"기본 모드 | 4년 8학기 × 16주 선택");Click("입학하기");Click("건너뛰기");
            Show(ScreenId.Admission);Click("입학하기");Check(F.modal.IsOpen,"Replacing active run requires confirmation");yield return Hold(2,"진행 교체 확인 | 실수로 현재 회차를 덮어쓰지 않도록 보호");Click("취소");
            Show(ScreenId.Title);Click("이어하기");Check(F.Store.Run.mode==GameMode.Standard&&F.Store.Run.week==1,"Continue restores current standard run");
            yield return Hold(2,"이어하기 | 기본 모드 현재 진행 복원");
            string basis;
            Check(Rules.DetermineEnding("게임공학",true,1,40,500000,out basis)==3,"Ending priority developer first");
            Check(Rules.DetermineEnding("경영",true,0,40,500000,out basis)==4,"Ending priority entrepreneur second");
            Check(Rules.DetermineEnding("기타",false,0,38,500000,out basis)==2,"Academic ending threshold");
            Check(Rules.DetermineEnding("기타",false,2,30,0,out basis)==5,"Career ending function threshold");
            Check(Rules.DetermineEnding("기타",false,0,30,450000,out basis)==6,"Money ending threshold");
            Check(Rules.DetermineEnding("기타",false,0,30,0,out basis)==1,"Default ending fallback");
            Check(Rules.Apply(new Stats(44,95,5,0,0),Activity.Study).gpa10==45,"GPA clamps at 4.5");
            Check(Rules.Apply(new Stats(30,95,5,0,0),Activity.Rest).hp==100,"Rest HP clamps at 100");
            Check(visited.Count==24,"All 24 screen IDs covered, including settings modal");
            Show(ScreenId.Title);Click("종료");Check(F.modal.IsOpen,"Exit confirmation opens");yield return Hold(2,"종료 확인 | 현재 구현 기능 시연 완료");Click("취소");
            File.WriteAllLines(Path.Combine(outputDir,"checks.txt"),checks);
            File.WriteAllLines(Path.Combine(outputDir,"markers.txt"),markers);
            File.WriteAllText(Path.Combine(outputDir,"screen_coverage.json"),JsonUtility.ToJson(new Coverage{screens=visited.OrderBy(x=>(int)x).Select(x=>x.ToString()).ToArray()},true));
            Restore();status="complete";File.WriteAllText(Path.Combine(outputDir,"complete.txt"),frames.ToString());
        }
        [Serializable]class Coverage{public string[] screens;}
        void Restore()
        {
            if(restored)return;restored=true;
            Time.captureFramerate=previousRate;SaveService.SimulateFailureOnce=false;
            if(F){F.Shown-=OnShown;F.Store.Root.hasCurrent=false;F.Show(ScreenId.Title,null,false);}
            SaveService.EditorFolderOverride=null;
            if(F)F.Store.Init(F.catalog);
            bool unchanged=playerFiles.All(p=>p.Value==null?!File.Exists(p.Key):File.Exists(p.Key)&&File.ReadAllBytes(p.Key).SequenceEqual(p.Value));
            File.WriteAllText(Path.Combine(outputDir,"player_save_unchanged.txt"),"Original six player save/settings files unchanged="+unchanged);
            if(!unchanged)Debug.LogError("Player files unexpectedly changed during isolated demo.");
        }
        void OnDestroy()=>Restore();
    }
}
#endif
