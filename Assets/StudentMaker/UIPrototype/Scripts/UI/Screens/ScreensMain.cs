using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    // ───────────── 01 Title ─────────────
    public class TitleView : ScreenView
    {
        public override string Heading => "타이틀";
        public override string NavLockReason => "타이틀에서는 진행 메뉴가 잠겨 있습니다.";
        public override bool HideStats => true;

        public override void BuildBody()
        {
            Para("대학생 키우기", 56, UIKit.TitleC, true);
            Para("한 주의 선택이 4년의 대학생활을 만든다.", UIKit.BodySize, UIKit.Muted);
            Gap(16);
            var col = UIKit.Rect("Menu", body);
            UIKit.VStack(col, 12);
            var c = col.GetComponent<VerticalLayoutGroup>(); c.childForceExpandWidth = false; c.childControlWidth = true;
            Btn(col, "새 게임", () => Flow.Show(ScreenId.Admission));
            var cont = Btn(col, "이어하기", () => Flow.ResumeRun());
            cont.interactable = Store.HasRun;
            if (!Store.HasRun) UIKit.Text(col, Store.Root.completed.Count > 0 ? "진행 중인 회차가 없습니다. 완료한 회차는 엔딩 도감에서 볼 수 있습니다." : "저장된 진행이 없어 이어하기를 사용할 수 없습니다.", UIKit.SubSize, UIKit.Muted);
            Btn(col, "엔딩 도감", () => Flow.Show(ScreenId.Collection));
            Btn(col, "설정", () => Flow.OpenSettings(UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject?.GetComponent<Selectable>()));
            Btn(col, "종료", () => Flow.modal.Confirm("게임 종료", "게임을 종료할까요? 진행 상황은 마지막 저장 시점까지 보관됩니다.", "종료", "취소", Quit));
        }

        Button Btn(Transform p, string label, UnityEngine.Events.UnityAction a)
        {
            var b = UIKit.ActionButton(p, label, () => Flow.Guard(a), label == "새 게임" || (label == "이어하기" && Store.HasRun));
            UIKit.LE(b, 64, 64, 420, 420);
            return b;
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public override void BuildContext()
        {
            CtxHeading("게임 소개");
            CtxLine("매주 공부·아르바이트·휴식 중 하나를 골라 학점, 체력, 스트레스, 돈을 관리합니다. 학생지원 활동(퀘스트)을 수행하고 졸업 엔딩을 모아 보세요.");
            CtxGap();
            CtxHeading("저장된 회차");
            var r = Store.Run;
            if (r != null)
            {
                CtxLine($"{r.name} · {r.major} · {Rules.ModeName(r.mode)}");
                CtxLine($"{Rules.TermLabel(r.term)} {r.week}주차 · 목표 {Rules.GoalName(r.goal)}");
                CtxMuted(StatsLine(r.stats));
            }
            else CtxMuted("진행 중인 회차 없음");
            CtxLine($"완료한 회차 {Store.Root.completed.Count}개 · 해금 엔딩 {Store.UnlockedEndings().Count}/6");
        }

        public override bool OnBack() => true;
    }

    // ───────────── 02 Admission ─────────────
    public class AdmissionView : ScreenView
    {
        public override string Heading => "입학 준비";
        public override string NavLockReason => "입학 준비 중에는 진행 메뉴가 잠겨 있습니다.";
        public override bool HideStats => true;

        string nameValue = "", majorValue = Rules.GameMajor, nameError;
        Goal goal = Goal.Balance;
        GameMode mode = GameMode.Standard;
        TMP_InputField nameField;
        TMP_Text errorText;

        public override void OnShown() { if (nameField) { nameField.Select(); } }

        public override void BuildBody()
        {
            UIKit.Label(body, "이름 (1~12자)");
            nameField = UIKit.Input(body, "NameField", nameValue, "이름을 입력하세요", 12);
            nameField.onValueChanged.AddListener(v => { nameValue = v; if (nameError != null) { nameError = null; errorText.text = ""; } });
            errorText = UIKit.Text(body, nameError ?? "", UIKit.SubSize, UIKit.Bad, false, TextAlignmentOptions.TopLeft, "NameError");
            UIKit.Label(body, "전공");
            var major = UIKit.Input(body, "MajorField", majorValue, "전공 (기본 게임공학)", 20);
            major.onValueChanged.AddListener(v => { majorValue = v; RefreshSide(); });
            UIKit.Label(body, "학년");
            Para("신입생 (1학년 1학기, 고정)", UIKit.BodySize, UIKit.TitleC);

            UIKit.Label(body, "목표");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = false;
            foreach (Goal gv in Enum.GetValues(typeof(Goal)))
            {
                var cap = gv;
                UIKit.ChoiceRow(body, g, "goal_" + gv, Rules.GoalName(gv), "학기 결과 안내 기준: " + Rules.GoalRule(gv), goal == gv, on => { if (on) { goal = cap; RefreshSide(); } });
            }
            UIKit.Label(body, "모드");
            var mg = UIKit.Rect("ModeGroup", body); UIKit.VStack(mg, UIKit.RowGap);
            var mtg = mg.gameObject.AddComponent<ToggleGroup>(); mtg.allowSwitchOff = false;
            foreach (GameMode m in Enum.GetValues(typeof(GameMode)))
            {
                var cap = m;
                UIKit.ChoiceRow(mg, mtg, "mode_" + m, Rules.ModeName(m), Rules.ModeLength(m), mode == m, on => { if (on) { mode = cap; RefreshSide(); } });
            }
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("타이틀로", () => Flow.Show(ScreenId.Title, null, false), false);
            FooterButton("입학하기", Submit);
        }

        void Submit()
        {
            var n = (nameValue ?? "").Trim();
            if (n.Length < 1 || n.Length > 12)
            {
                nameError = n.Length == 0 ? "이름을 입력하세요. 공백만으로는 만들 수 없습니다." : "이름은 12자 이하로 입력하세요.";
                errorText.text = nameError;
                nameField.Select();
                return;
            }
            void Create()
            {
                Flow.Handle(Store.NewRun(n, majorValue, goal, mode), Create, () =>
                {
                    nameValue = ""; majorValue = Rules.GameMajor; nameError = null;
                    Flow.ClearBack();
                    Flow.Show(ScreenId.Tutorial, null, false);
                });
            }
            if (Store.HasRun)
                Flow.modal.Confirm("진행 교체", $"진행 중인 회차({Store.Run.name}, {Rules.TermLabel(Store.Run.term)})를 새 회차로 교체할까요?\n완료한 회차와 엔딩 도감은 유지됩니다.", "교체", "취소", Create);
            else Create();
        }

        public override void BuildContext()
        {
            CtxHeading("입학 조건");
            CtxLine($"초기 자금 {Rules.Won(Rules.StartMoney)}");
            CtxLine($"체력 {Rules.StartHp} · 스트레스 {Rules.StartStress} · 학점 {Rules.Gpa(Rules.StartGpa10)}");
            CtxGap();
            CtxHeading("선택한 모드");
            CtxLine($"{Rules.ModeName(mode)}: {Rules.ModeLength(mode)}");
            CtxMuted("회차 비교는 같은 모드끼리만 가능합니다.");
            CtxGap();
            CtxHeading("목표");
            CtxLine($"{Rules.GoalName(goal)}: {Rules.GoalRule(goal)}");
        }

        public override bool OnBack() { Flow.Show(ScreenId.Title, null, false); return true; }
    }

    // ───────────── 03 Tutorial ─────────────
    public class TutorialView : ScreenView
    {
        public override string Heading => "첫 주 안내";
        public override string NavLockReason => "튜토리얼을 마치면 진행 메뉴가 열립니다.";

        static readonly (string title, string text)[] Cards =
        {
            ("활동 선택", "매주 메인 화면에서 공부·아르바이트·휴식 중 하나를 고르고 ‘선택하기’로 확정합니다. 확정 전에는 오른쪽에 예상 변화만 표시됩니다."),
            ("수치 변화", "학점·체력·스트레스·돈이 변합니다. 스트레스 상승은 불리한 변화입니다. 체력이 부족하면 일부 활동을 할 수 없습니다."),
            ("퀘스트", "퀘스트 메뉴의 학생지원 활동을 수락하면, 목표 활동을 할 때마다 진행이 쌓입니다. 완료하면 포트폴리오 기록이 남습니다."),
            ("학기 결과", "학기 마지막 주가 끝나면 학기 결과가 표시되고, 마지막 학기 뒤에는 졸업 엔딩을 확인합니다."),
        };

        int Step => Run != null ? Mathf.Clamp(Run.tutorialStep, 0, Cards.Length - 1) : 0;

        public override void BuildBody()
        {
            var c = Cards[Step];
            var card = UIKit.Card(body, "Card", 32, 16);
            UIKit.Text(card, $"{Step + 1} / {Cards.Length}", UIKit.SubSize, UIKit.Selected, true);
            UIKit.Text(card, c.title, 36, UIKit.TitleC, true);
            UIKit.Text(card, c.text, UIKit.BodySize, UIKit.BodyC);
            var dots = UIKit.Row(body, "Dots", 8);
            for (int i = 0; i < Cards.Length; i++) UIKit.Text(dots, i == Step ? "●" : "○", UIKit.BodySize, i == Step ? UIKit.Selected : UIKit.Muted);
            Sub("튜토리얼은 시간(주차)을 소비하지 않습니다.");
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("건너뛰기", Finish, false);
            FooterButton("이전", () => Go(-1), false, Step > 0);
            if (Step < Cards.Length - 1) FooterButton("다음", () => Go(1));
            else FooterButton("시작하기", Finish);
        }

        void Go(int d)
        {
            int s = Mathf.Clamp(Step + d, 0, Cards.Length - 1);
            Flow.Handle(Store.SetTutorialStep(s), () => Go(d), Rebuild);
        }

        void Finish() => Flow.Handle(Store.FinishTutorial(), Finish, () => { Flow.ClearBack(); Flow.Show(ScreenId.Week, null, false); });

        public override void BuildContext()
        {
            CtxHeading($"현재 단계 {Step + 1}/{Cards.Length}");
            CtxLine(Cards[Step].title);
            if (Run != null) CtxMuted($"{Rules.TermLabel(Run.term)} {Run.week}주차 시작 전");
        }

        public override bool OnBack() { if (Step > 0) Go(-1); return true; }
    }

    // ───────────── 04 Week ─────────────
    public class WeekView : ScreenView
    {
        public override string Heading => "주간 메인";
        Activity? selected;
        int selTerm = -1, selWeek = -1;

        public override void OnShown()
        {
            if (Run != null && (Run.term != selTerm || Run.week != selWeek)) { selected = null; selTerm = Run.term; selWeek = Run.week; }
        }

        public override void BuildBody()
        {
            var r = Run;
            if (r == null) { UIKit.EmptyState(body, "진행 중인 회차가 없습니다.", "타이틀로", () => Flow.Show(ScreenId.Title)); return; }
            if (r.week != selWeek || r.term != selTerm) { selected = null; selTerm = r.term; selWeek = r.week; }
            Para(Rules.SituationTitle(r.term, r.week), 34, UIKit.TitleC, true);
            Para(Rules.SituationBody(r.term, r.week));
            Gap(8);
            UIKit.Label(body, "이번 주 활동 (하나 선택)");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            var opts = new[] { ('A', Activity.Study), ('B', Activity.Work), ('C', Activity.Rest) };
            foreach (var (key, act) in opts)
            {
                var d = Rules.Delta(act);
                string desc = act switch
                {
                    Activity.Study => "도서관에서 과제와 복습을 한다.",
                    Activity.Work => "카페 아르바이트로 생활비를 번다.",
                    _ => "기숙사에서 푹 쉬며 컨디션을 회복한다."
                };
                var cap = act;
                UIKit.ChoiceRow(body, g, "act_" + act, $"{key}  {Rules.ActivityName(act)}", desc, selected == act, on =>
                {
                    if (on) selected = cap; else if (selected == cap) selected = null;
                    RefreshSide();
                }, Store.CommitBlockReason() == null);
            }
        }

        public override void BuildFooter()
        {
            var block = Store.CommitBlockReason();
            string reason = block ?? (selected == null ? "활동을 하나 선택하면 확정할 수 있습니다." : "");
            FooterReason(reason);
            FooterButton("일정표", () => Flow.Show(ScreenId.Schedule), false);
            FooterButton("선택하기", Commit, true, block == null && selected != null);
        }

        void Commit()
        {
            if (selected == null) return;
            var act = selected.Value;
            Flow.Handle(Store.CommitActivity(act), Commit, () => { selected = null; Flow.Show(ScreenId.Outcome, null, false); });
        }

        public override void BuildContext()
        {
            var r = Run; if (r == null) return;
            CtxHeading("이번 주 일정");
            var plan = r.weeklyPlan.Count == 5 ? r.weeklyPlan : Rules.DefaultPlan();
            CtxLine(string.Join("  ", Enumerable.Range(0, 5).Select(i => $"{Rules.Weekdays[i]} {Rules.ScheduleOptions[plan[i]]}")));
            CtxMuted("일정표는 예상 일정입니다. 실제 변화는 ‘선택하기’에서만 적용됩니다.");
            CtxGap();
            CtxHeading("선택의 예상 변화");
            if (selected == null) CtxMuted("활동을 선택하면 표시됩니다.");
            else
            {
                var after = Rules.Apply(r.stats, selected.Value);
                var d = Rules.Diff(r.stats, after);
                CtxLine($"학점 {Rules.Gpa(r.stats.gpa10)} → {Rules.Gpa(after.gpa10)} ({Rules.SignedGpa(d.gpa10)})");
                CtxLine($"체력 {r.stats.hp} → {after.hp} ({Colored(d.hp, true)})");
                CtxLine($"스트레스 {r.stats.stress} → {after.stress} ({Colored(d.stress, false)})");
                CtxLine($"돈 {Rules.Won(r.stats.money)} → {Rules.Won(after.money)} ({Rules.SignedWon(d.money)})");
                var qs = r.quests.Where(q => q.status == QuestStatus.Active && q.goalActivity == selected.Value).ToList();
                foreach (var q in qs) CtxMuted($"퀘스트 진행 +1: {Store.Catalog.Find(q.id)?.title} ({q.count + 1}/{q.goalCount})");
            }
            CtxGap();
            CtxHeading("수락한 퀘스트");
            var act = r.quests.Where(q => q.status == QuestStatus.Active).ToList();
            if (act.Count == 0) CtxMuted("진행 중인 퀘스트가 없습니다.");
            foreach (var q in act)
                CtxLine($"· {Store.Catalog.Find(q.id)?.title ?? q.id}  {Rules.ActivityName(q.goalActivity)} {q.count}/{q.goalCount}");
        }

        static string Colored(int v, bool upGood)
        {
            var s = Rules.Signed(v);
            if (v == 0) return s;
            return UIKit.ColorTag(s, (v > 0) == upGood ? UIKit.Good : UIKit.Bad);
        }

        public override bool OnBack() => true;
    }

    // ───────────── 05 Schedule ─────────────
    public class ScheduleView : ScreenView
    {
        public override string Heading => "주간 일정표";
        List<int> draft;

        public override void OnShown() { draft = Run != null ? new List<int>(Run.weeklyPlan.Count == 5 ? Run.weeklyPlan : Rules.DefaultPlan()) : Rules.DefaultPlan(); Rebuild(); }

        bool Dirty => Run != null && draft != null && !draft.SequenceEqual(Run.weeklyPlan.Count == 5 ? Run.weeklyPlan : Rules.DefaultPlan());

        public override void BuildBody()
        {
            if (Run == null) { UIKit.EmptyState(body, "진행 중인 회차가 없습니다.", "타이틀로", () => Flow.Show(ScreenId.Title)); return; }
            draft ??= new List<int>(Run.weeklyPlan);
            Sub("요일별 예정 활동을 고릅니다. 일정표는 계획 저장만 하며 능력치와 주차는 메인의 ‘선택하기’에서만 변합니다.");
            for (int i = 0; i < 5; i++)
            {
                int day = i;
                var row = UIKit.Framed(body, "Day_" + i, UIKit.Panel, UIKit.BorderC, out _, out _);
                var h = UIKit.HStack(row, 16, 0, TextAnchor.MiddleLeft); h.padding = new RectOffset(20, 20, 8, 8);
                UIKit.LE(row, UIKit.RowH, UIKit.RowH);
                var t = UIKit.Text(row, Rules.Weekdays[i] + "요일", UIKit.BodySize, UIKit.TitleC, true, TextAlignmentOptions.MidlineLeft);
                UIKit.LE(t, -1, -1, 140, 140, 0);
                var dd = UIKit.Dropdown(row, "Plan_" + i, Rules.ScheduleOptions, draft[i], v => { draft[day] = v; RefreshSide(); });
                UIKit.LE(dd, 56, 56, 260, 320, 1);
            }
        }

        public override void BuildFooter()
        {
            FooterReason(Dirty ? "저장하지 않은 변경이 있습니다." : "");
            FooterButton("뒤로", () => TryLeave(), false);
            FooterButton("일정 확정", Save, true, Run != null);
        }

        void Save() => Flow.Handle(Store.SavePlan(draft), Save, () => { Flow.ShowToast("주간 일정을 저장했습니다."); Flow.Show(ScreenId.Week, null, false); });

        bool TryLeave()
        {
            if (Dirty)
                Flow.modal.Confirm("변경 폐기", "저장하지 않은 일정 변경을 버리고 나갈까요?", "버리기", "계속 수정", () => { draft = null; Flow.GoBack(ScreenId.Week); });
            else Flow.GoBack(ScreenId.Week);
            return true;
        }

        public override void BuildContext()
        {
            if (Run == null) return;
            CtxHeading("주간 목표");
            CtxLine($"{Rules.GoalName(Run.goal)}: {Rules.GoalRule(Run.goal)}");
            CtxGap();
            CtxHeading("선택한 일정 요약");
            if (draft != null)
            {
                for (int i = 0; i < 5; i++) CtxLine($"{Rules.Weekdays[i]}  {Rules.ScheduleOptions[draft[i]]}");
                var counts = draft.GroupBy(x => x).Select(gp => $"{Rules.ScheduleOptions[gp.Key]} {gp.Count()}").ToArray();
                CtxMuted(string.Join(" · ", counts));
            }
        }

        public override bool OnBack() => TryLeave();
    }

    // ───────────── 06 Outcome ─────────────
    public class OutcomeView : ScreenView
    {
        public override string Heading => "선택 결과";
        public override string NavLockReason => "결과를 확인하고 다음 주로 진행하세요.";

        public override void BuildBody()
        {
            var r = Run;
            if (r == null || !r.hasPending) { UIKit.EmptyState(body, "표시할 결과가 없습니다.", "메인으로", () => Flow.ResumeRun()); return; }
            var p = r.pending;
            Para($"{Rules.TermLabel(p.term)} {p.week}주차 · {p.label}", UIKit.SubSize, UIKit.Selected, true);
            Para(p.resultText, 34, UIKit.TitleC, true);
            Gap(8);
            StatTable(body, p.before, p.after, p.after.career != p.before.career);
            if (p.completedQuestTitles.Count > 0)
            {
                Gap(8);
                foreach (var t in p.completedQuestTitles) Para("퀘스트 완료: " + t, UIKit.BodySize, UIKit.Good, true);
            }
        }

        public override void BuildFooter()
        {
            if (Run == null || !Run.hasPending) return;
            FooterReason("");
            bool last = Store.IsLastWeek;
            FooterButton(last ? "학기 결과 보기" : "다음 주 진행", Next);
        }

        void Next() => Flow.Handle(Store.NextWeek(), Next, () =>
        {
            Flow.ClearBack();
            Flow.Show(Run != null && Run.phase == RunPhase.TermResult ? ScreenId.Semester : ScreenId.Week, null, false);
        });

        public override void BuildContext()
        {
            var r = Run; if (r == null || !r.hasPending) return;
            CtxHeading("추가된 활동");
            foreach (var seq in r.pending.entrySeqs)
            {
                var h = r.history.FirstOrDefault(x => x.seq == seq);
                if (h != null) CtxLine($"· {h.label}" + (h.kind == EntryKind.QuestReward ? $" — {h.questTitle} [{h.tag}]" : ""));
            }
            CtxGap();
            CtxHeading("퀘스트 완료 내역");
            if (r.pending.completedQuestTitles.Count == 0) CtxMuted("이번 주 완료한 퀘스트 없음");
            foreach (var t in r.pending.completedQuestTitles) CtxLine("· " + t);
            CtxGap();
            CtxMuted("이 결과는 저장되었습니다. 종료 후 이어해도 보상은 다시 적용되지 않습니다.");
        }

        public override bool OnBack() => true;
    }

    // ───────────── 22 Profile ─────────────
    public class ProfileView : ScreenView
    {
        public override string Heading => "내 정보";

        public override void BuildBody()
        {
            var r = Run;
            if (r == null) { UIKit.EmptyState(body, "진행 중인 회차가 없습니다.", "타이틀로", () => Flow.Show(ScreenId.Title)); return; }
            var w = new float[] { 240, -1 };
            StaticRow(body, "name", new[] { "이름", r.name }, w);
            StaticRow(body, "major", new[] { "전공", r.major }, w);
            StaticRow(body, "term", new[] { "학년·학기", $"{Rules.TermLabel(r.term)} {r.week}주차 ({Rules.ModeName(r.mode)})" }, w);
            StaticRow(body, "goal", new[] { "목표", $"{Rules.GoalName(r.goal)} — {Rules.GoalRule(r.goal)}" }, w);
            Gap(8);
            UIKit.Label(body, "네 능력치");
            var w2 = new float[] { -1, -1, -1, -1 };
            UIKit.DataRow(body, "hdr", new[] { "학점", "체력", "스트레스", "돈" }, w2, null, false, true);
            StaticRow(body, "stats", new[] { Rules.Gpa(r.stats.gpa10), r.stats.hp.ToString(), r.stats.stress.ToString(), Rules.Won(r.stats.money) }, w2);
            Sub("읽기 전용입니다. 현재 회차와 같은 상태를 표시합니다.");
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("메인으로", () => Flow.ResumeRun(), true, Run != null);
        }

        public override void BuildContext()
        {
            var r = Run; if (r == null) return;
            CtxHeading("진로역량");
            CtxLine(r.stats.career.ToString());
            CtxGap();
            CtxHeading("진행 중 퀘스트");
            CtxLine($"{r.quests.Count(q => q.status == QuestStatus.Active)}건 (완료 {r.quests.Count(q => q.status == QuestStatus.Completed)}건)");
        }
    }

    // ───────────── 23 ResultsIndex ─────────────
    public class ResultsIndexView : ScreenView
    {
        public override string Heading => "결과 목록";
        int selectedTerm = -1;

        public override void BuildBody()
        {
            var r = Run;
            var reports = r?.termReports ?? new List<TermReport>();
            if (reports.Count == 0) { UIKit.EmptyState(body, "첫 학기가 끝나면 결과가 표시됩니다."); return; }
            var w = new float[] { -1, -1, -1, -1.2f };
            UIKit.DataRow(body, "hdr", new[] { "학년", "학기", "평균 학점", "목표" }, w, null, false, true);
            foreach (var t in reports.OrderBy(x => x.term))
            {
                var cap = t.term;
                UIKit.DataRow(body, "term" + t.term, new[] { $"{t.year}학년", $"{t.semester}학기", Rules.Gpa(t.avgGpa), t.goalMet ? "달성" : "미달성" }, w,
                    () => { selectedTerm = cap; Rebuild(); }, selectedTerm == t.term);
            }
        }

        public override void BuildFooter()
        {
            var t = Run?.termReports.FirstOrDefault(x => x.term == selectedTerm);
            FooterReason(t == null && (Run?.termReports.Count ?? 0) > 0 ? "학기를 선택하면 결과를 볼 수 있습니다." : "");
            FooterButton("포트폴리오", () => Flow.Show(ScreenId.Portfolio, null), false, Run != null);
            FooterButton("학기 결과 보기", () => Flow.Show(ScreenId.Semester, new SemesterView.ReadOnly { report = t }), true, t != null);
        }

        public override void BuildContext()
        {
            var t = Run?.termReports.OrderBy(x => x.term).LastOrDefault();
            CtxHeading("최근 완료 학기");
            if (t == null) { CtxMuted("없음"); return; }
            CtxLine($"{t.year}학년 {t.semester}학기 · 평균 {Rules.Gpa(t.avgGpa)}");
            CtxLine($"목표 {Rules.GoalName(t.goal)}: {(t.goalMet ? "달성" : "미달성")}");
            CtxMuted(t.goalBasis);
        }
    }
}
