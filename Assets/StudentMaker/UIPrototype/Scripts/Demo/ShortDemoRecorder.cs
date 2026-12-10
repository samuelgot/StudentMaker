#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    // Editor-only recording helper; never included in player builds.
    public class ShortDemoRecorder : MonoBehaviour
    {
        public string outputDir;
        public int frames;
        public string status = "ready";
        public bool fastTest;
        public bool presentationDemo;
        readonly Dictionary<string, byte[]> backup = new Dictionary<string, byte[]>();
        bool restored;
        int previousCaptureRate;
        readonly List<string> markers = new List<string>();
        GameFlow Flow => GameFlow.Instance;

        void ClickName(string name)
        {
            var b = FindObjectsByType<Button>().First(x => x.isActiveAndEnabled && x.interactable && x.name == name);
            b.onClick.Invoke();
        }

        void Input(string name, string value) => FindObjectsByType<TMP_InputField>().First(x => x.isActiveAndEnabled && x.name == name).text = value;

        IEnumerator OpenQuest(string id, float seconds)
        {
            Click("퀘스트");
            ClickName("Row_q_" + id);
            Click("상세 보기");
            yield return Hold(seconds, "학생지원 활동 · " + Flow.Store.Catalog.Find(id).title);
        }

        IEnumerator Import(string extension)
        {
            Click("데이터 관리"); Select("Choice_m1");
            Input("PathField", Path.Combine(Application.dataPath, "../docs/demo/data/StudentMaker_Mock_Crawl." + extension));
            yield return Hold(.6f, extension.ToUpperInvariant() + " 공지 파일 가져오기");
            Click("읽기"); yield return Hold(.5f, "파일 읽기 · 형식 및 중복 검사");
            foreach (var row in Flow.Staging.rows) row.def.sample = true;
            Click("검토"); yield return Hold(.6f, "공지 검토 · 중복 ID 확인");
            var pending = Flow.Staging.rows.Where(r => r.Valid && !r.approved).ToList();
            if (extension == "txt") pending = pending.Take(1).ToList();
            foreach (var row in pending)
            {
                ClickName("Row_r" + row.rowNumber); Click("검증하기");
                yield return Hold(.5f, "가상 시연 공지 · 출처와 기한 검증");
                Select("Choice_check"); Click("게임 반영 승인");
                yield return Hold(.3f, "공지 승인 · 플레이어 퀘스트에 반영");
            }
        }

        IEnumerator ActivityWeek(string activity, float preview, float outcome)
        {
            int week = Flow.Store.Run.week;
            if (presentationDemo && week <= 4) { preview = 3; outcome = 3; }
            Click("메인"); Select("Choice_act_" + activity);
            yield return Hold(preview, $"1학년 1학기 {week}/16주 · {activity switch { "Study" => "공부", "Work" => "아르바이트", _ => "휴식" }} 선택");
            Click("선택하기"); yield return Hold(outcome, $"{week}주차 결과 · 능력치와 퀘스트 진행 반영");
            Click(week == 16 ? "학기 결과 보기" : "다음 주 진행");
            yield return Hold(.2f, week == 16 ? "16주 완료 · 1학년 1학기 정산" : $"{week + 1}주차 진행");
        }

        public void Begin()
        {
            DontDestroyOnLoad(gameObject);
            Directory.CreateDirectory(outputDir);
            foreach (var path in new[] { SaveService.SavePath, SaveService.SavePath + ".bak", SaveService.SavePath + ".tmp", SaveService.SettingsPath, SaveService.SettingsPath + ".bak", SaveService.SettingsPath + ".tmp" })
                backup[path] = File.Exists(path) ? File.ReadAllBytes(path) : null;
            previousCaptureRate = Time.captureFramerate;
            Time.captureFramerate = 10;
            StartCoroutine(Run());
        }

        void Click(string label)
        {
            var button = FindObjectsByType<Button>().FirstOrDefault(b => b.isActiveAndEnabled && b.interactable && b.GetComponentInChildren<TMP_Text>()?.text.Replace("● ", "").Trim() == label);
            if (!button) throw new InvalidOperationException("Missing button: " + label);
            button.onClick.Invoke();
        }

        void Select(string name)
        {
            var toggle = FindObjectsByType<Toggle>().First(t => t.isActiveAndEnabled && t.name == name);
            toggle.isOn = true;
        }

        IEnumerator Hold(float seconds, string caption)
        {
            status = caption;
            markers.Add(frames + "\t" + caption);
            if (fastTest)
            {
                yield return null;
                yield return null;
                yield break;
            }
            for (int i = 0; i < Mathf.RoundToInt(seconds * 10); i++)
            {
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(outputDir, $"f_{frames:D5}.png"));
                frames++;
            }
        }

        IEnumerator Run()
        {
            yield return Hold(2, "타이틀 · 대학생 키우기");
            // A demo always starts a new run; Begin backed up the original save.
            var demoRoot = SaveService.LoadRoot();
            demoRoot.hasCurrent = false;
            if (!SaveService.SaveData(demoRoot)) throw new IOException("Could not prepare demo save");
            Click("게임 시작");
            for (int i = 0; i < 10; i++) yield return null;
            if (!GameFlow.Instance || GameFlow.Instance.CurrentId != ScreenId.Admission) throw new InvalidOperationException("Admission screen did not open");
            GameFlow.Instance.Store.Root.hasCurrent = false;
            GameFlow.Instance.Store.Root.approvedCatalog.Clear();
            yield return Hold(2, "기본 이름 대학생 · 기본 모드 16주로 입학");
            Click("입학하기");
            yield return Hold(.8f, "첫 주 안내 · 활동 선택");
            Click("다음"); yield return Hold(.3f, "능력치 안내");
            Click("다음"); yield return Hold(.3f, "퀘스트 안내");
            Click("다음"); yield return Hold(.3f, "학기 안내");
            Click("시작하기"); yield return Hold(.5f, "주간 메인");
            Click("설정"); Select("Choice_font100"); yield return Hold(.8f, "환경 설정 · 글자 크기와 해상도");
            Click("적용"); yield return Hold(.3f, "설정 적용 및 저장");
            Click("일정표");
            var monday = FindObjectsByType<TMP_Dropdown>().First(d => d.name == "Plan_0");
            monday.value = 2;
            yield return Hold(1, "일정 관리 · 월요일을 공부로 변경");
            Click("일정 확정"); yield return Hold(.3f, "주간 일정 저장");
            yield return Import("txt"); yield return Import("xlsx");
            if (presentationDemo)
            {
                Click("데이터 관리"); Select("Choice_m1");
                Input("PathField", Path.Combine(Application.dataPath, "StudentMaker/CrawlingData/Work24/2026-12-10/고용24_취업지원프로그램_가상크롤링_20261210.xlsx"));
                yield return Hold(2, "고용24 엑셀 파일 선택");
                Click("읽기"); yield return Hold(2, "고용24 프로그램 10건 읽기");
                Click("검토"); yield return Hold(2, "고용24 가상 자료 검토");
                foreach (var row in Flow.Staging.rows.Where(r => r.Valid && !r.approved).ToList())
                {
                    ClickName("Row_r" + row.rowNumber); Click("검증하기");
                    yield return Hold(row == Flow.Staging.rows[0] ? 2 : .2f, "고용24 출처와 시연용 기한 검증");
                    Select("Choice_check"); Click("게임 반영 승인");
                    yield return Hold(.2f, "고용24 가상 자료 승인");
                }
                yield return OpenQuest("W24-20261210-001", 2);
                Click("목록으로");
            }
            yield return OpenQuest(QuestCatalog.SampleScholarshipId, .6f);
            Select("Choice_A"); Click("퀘스트 수락"); yield return Hold(.3f, "장학금 신청 준비 · 공부 목표 수락");
            yield return OpenQuest(QuestCatalog.SampleContestId, .6f);
            Select("Choice_opt0"); Click("도전하기"); yield return Hold(.3f, "공모전 · 팀 참가 등록");
            yield return OpenQuest(QuestCatalog.SampleLinkedId, .5f);
            Click("퀘스트 수락"); yield return Hold(.3f, "학사 연동 퀘스트 수락");
            foreach (string id in new[] { "SM-DEMO-001", "SM-DEMO-002", "SM-DEMO-003" })
            {
                yield return OpenQuest(id, .3f); Click("퀘스트 수락"); yield return Hold(.2f, "가져온 공지의 연동 퀘스트 수락");
            }
            yield return OpenQuest(QuestCatalog.SampleCareerId, .7f);
            Select("Choice_A"); Click("참여하기"); yield return Hold(1, "진로 특강 참여 · 진로역량 상승");
            Click("다음 주 진행"); yield return Hold(.3f, "2주차 시작");
            yield return ActivityWeek("Study", .8f, 1);
            yield return ActivityWeek("Work", .8f, 1);
            yield return ActivityWeek("Rest", .8f, 1);
            Click("기록"); yield return Hold(.8f, "선택 이력 · 활동 및 퀘스트 보상 기록");
            Click("내 정보"); yield return Hold(.8f, "내 정보 · 이름과 능력치 확인");
            string[] plan = { "Study", "Rest", "Work", "Study", "Rest", "Study", "Work", "Rest", "Study", "Rest", "Work", "Rest" };
            foreach (string act in plan) yield return ActivityWeek(act, .3f, .5f);
            var run = Flow.Store.Run;
            if (run.phase != RunPhase.TermResult || run.termReports.Count != 1 || run.termReports[0].weeks != 16)
                throw new InvalidOperationException("Full 16-week term did not finish");
            var weekly = run.history.Where(h => h.kind == EntryKind.Activity).ToList();
            if (weekly.Count != 16 || weekly.Select(h => h.activity).Distinct().Count() != 4 || run.weeklyPlan[0] != 2)
                throw new InvalidOperationException("Activity or schedule coverage incomplete");
            if (run.quests.Count(q => q.status == QuestStatus.Completed) != 7)
                throw new InvalidOperationException("Expected seven completed quests");
            File.WriteAllText(Path.Combine(outputDir, "semester_result.json"), JsonUtility.ToJson(run, true));
            yield return Hold(2, "1학년 1학기 종료 · 학점 및 네 가지 상태 정산");
            Click("포트폴리오"); yield return Hold(1.5f, "포트폴리오 · 학업·근로·진로·퀘스트 성과");
            foreach (string category in new[] { "학업", "비교과", "프로젝트", "수상", "진로", "창업", "전체" })
            {
                ClickName("Tab_" + category); yield return Hold(.3f, "포트폴리오 분류 · " + category);
            }
            ClickName("Row_e1"); Click("이력 상세 보기"); yield return Hold(.8f, "포트폴리오 이력 상세 · 근거 활동 확인");
            Click("결과"); yield return Hold(.8f, "완료한 학기 결과 목록");
            ClickName("Row_term1"); Click("학기 결과 보기"); yield return Hold(.8f, "1학년 1학기 결과 다시 보기");
            Click("닫기"); Click("포트폴리오"); Click("학기 결과");
            yield return Hold(presentationDemo ? 4 : Mathf.Max(7, 55 - frames / 10f), "최종 정산 · 학점·체력·스트레스·자금·진로·포트폴리오");
            if (presentationDemo)
            {
                if (Flow.Store.SaveCurrent() != OpResult.Ok) throw new IOException("Could not save settlement");
                Flow.Store.ReloadFromDisk(); Flow.ResumeRun();
                yield return Hold(3, "저장된 학기 정산 다시 이어하기");
                var quit = FindObjectsByType<Button>().First(b => b.isActiveAndEnabled && b.GetComponentInChildren<TMP_Text>()?.text == "저장 후 종료");
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(quit.gameObject);
                yield return Hold(3, "학기 정산 저장 후 종료");
            }
            File.WriteAllLines(Path.Combine(outputDir, "markers.txt"), markers);
            if (!fastTest && !presentationDemo) Restore();
            status = "complete";
            File.WriteAllText(Path.Combine(outputDir, "complete.txt"), frames.ToString());
            if (presentationDemo) Click("저장 후 종료");
        }

        void Restore()
        {
            if (restored) return;
            foreach (var pair in backup)
            {
                if (pair.Value != null) File.WriteAllBytes(pair.Key, pair.Value);
                else if (File.Exists(pair.Key)) File.Delete(pair.Key);
            }
            Time.captureFramerate = previousCaptureRate;
            restored = true;
        }
        void OnDestroy() => Restore();
    }
}
#endif
