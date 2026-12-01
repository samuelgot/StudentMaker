using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public static class RunView
    {
        public static Stats FinalStats(CompletedRun c) => new Stats(c.finalGpa10, c.hp, c.stress, c.money, c.career);
        public static string Label(CompletedRun c) => $"{c.name} · {Rules.ModeName(c.mode)} · 엔딩 {c.endingId:00} {Rules.Ending(c.endingId).name}";
        public static string EntryTitle(HistoryEntry h) => h.kind == EntryKind.QuestReward
            ? $"퀘스트 완료: {h.questTitle}" + (string.IsNullOrEmpty(h.form) ? "" : $" ({h.form} 참가)")
            : h.label;
        public static string When(HistoryEntry h) => $"{Rules.TermLabel(h.term)} {h.week}주";
    }

    // ───────────── 15 Semester ─────────────
    public class SemesterView : ScreenView
    {
        public class ReadOnly { public TermReport report; public CompletedRun run; }
        ReadOnly RO => Payload as ReadOnly;
        bool Live => RO == null;
        TermReport Report => RO?.report ?? (Run != null ? Run.termReports.LastOrDefault(t => t.term == Run.term) : null);

        public override string Heading => "학기 결과";
        public override string NavLockReason => Live ? "학기 결산을 마치면 진행 메뉴가 열립니다." : null;
        public override Stats? HeaderOverride => RO?.run != null ? RunView.FinalStats(RO.run) : (Stats?)null;
        public override string TermOverride => Report != null && !Live ? $"{Report.year}학년 {Report.semester}학기 결과 (열람)" : null;

        public override void BuildBody()
        {
            var t = Report;
            if (t == null) { UIKit.EmptyState(body, "표시할 학기 결과가 없습니다.", "메인으로", () => Flow.ResumeRun()); return; }
            Para($"{t.year}학년 {t.semester}학기 결과", 34, UIKit.TitleC, true);
            if (!Live) Sub("읽기 전용 열람입니다.");
            var w = new float[] { -1, -1 };
            UIKit.DataRow(body, "hdr", new[] { "항목", "값" }, w, null, false, true);
            StaticRow(body, "gpa", new[] { "학기 평균 학점", Rules.Gpa(t.avgGpa) + $" ({t.weeks}주 평균)" }, w);
            StaticRow(body, "hp", new[] { "종료 체력", t.endHp.ToString() }, w);
            StaticRow(body, "st", new[] { "종료 스트레스", t.endStress.ToString() }, w);
            StaticRow(body, "money", new[] { "자금", Rules.Won(t.endMoney) }, w);
            Gap(8);
            UIKit.Label(body, "분야별 완료 건수");
            var cw = Enumerable.Repeat(-1f, t.categoryNames.Count).ToArray();
            UIKit.DataRow(body, "chdr", t.categoryNames.ToArray(), cw, null, false, true);
            StaticRow(body, "ccount", t.categoryCounts.Select(c => c + "건").ToArray(), cw);
        }

        public override void BuildFooter()
        {
            var t = Report; if (t == null) return;
            FooterReason("");
            if (!Live) { FooterButton("닫기", () => Flow.GoBack(ScreenId.ResultsIndex)); return; }
            if (Store.IsLastTerm) FooterButton("졸업 엔딩", Graduate);
            else FooterButton("다음 학기", NextTerm);
        }

        void NextTerm() => Flow.Handle(Store.NextTerm(), NextTerm, () => { Flow.ClearBack(); Flow.Show(ScreenId.Week, null, false); });

        void Graduate()
        {
            CompletedRun done = null;
            var res = Store.Graduate(out done);
            Flow.Handle(res, Graduate, () => { Flow.ClearBack(); Flow.Show(ScreenId.Ending, done, false); });
        }

        public override void BuildContext()
        {
            var t = Report; if (t == null) return;
            CtxHeading("목표 달성 여부");
            CtxLine($"{Rules.GoalName(t.goal)} 목표: {(t.goalMet ? UIKit.ColorTag("달성", UIKit.Good) : UIKit.ColorTag("미달성", UIKit.Bad))}");
            CtxGap();
            CtxHeading("근거 수치");
            CtxLine(t.goalBasis);
            CtxMuted("기준: " + Rules.GoalRule(t.goal));
            if (Live && Run != null)
            {
                CtxGap();
                CtxMuted(Store.IsLastTerm ? "마지막 학기입니다. 졸업 엔딩으로 진행합니다." : $"다음: {Rules.TermLabel(Run.term + 1)} 1주차");
            }
        }

        public override bool OnBack()
        {
            if (Live) return true;
            Flow.GoBack(ScreenId.ResultsIndex); return true;
        }
    }

    // ───────────── 16 Ending ─────────────
    public class EndingView : ScreenView
    {
        CompletedRun C => Payload as CompletedRun;
        public override string Heading => "졸업 엔딩";
        public override string NavLockReason => "엔딩을 확인하세요.";
        public override Stats? HeaderOverride => C != null ? RunView.FinalStats(C) : (Stats?)null;
        public override bool HideStats => C == null;
        public override string TermOverride => C != null ? $"{C.name} · 졸업 ({Rules.ModeName(C.mode)})" : null;

        public override void BuildBody()
        {
            var c = C;
            if (c == null) { UIKit.EmptyState(body, "표시할 엔딩이 없습니다.", "타이틀로", () => Flow.Show(ScreenId.Title)); return; }
            var e = Rules.Ending(c.endingId);
            Para($"엔딩 {e.id:00}", UIKit.BodySize, UIKit.Selected, true);
            Para(e.name, 52, UIKit.TitleC, true);
            Para($"{c.name} ({c.major})", UIKit.BodySize, UIKit.Muted);
            Gap(12);
            var card = UIKit.Card(body, "Story", 28);
            UIKit.Text(card, e.story, UIKit.BodySize + 2, UIKit.BodyC);
        }

        public override void BuildFooter()
        {
            if (C == null) return;
            FooterReason("");
            FooterButton("최종 결과 보기", () => Flow.Show(ScreenId.Final, C));
        }

        public override void BuildContext()
        {
            var c = C; if (c == null) return;
            var e = Rules.Ending(c.endingId);
            CtxHeading("충족 조건");
            CtxLine(e.condition);
            CtxGap();
            CtxHeading("달성 수치");
            CtxLine(Store.EndingBasis(c));
            CtxGap();
            CtxHeading("최초 해금 여부");
            CtxLine(c.firstUnlock ? UIKit.ColorTag("최초 해금!", UIKit.Good) : "이미 해금한 엔딩");
            CtxMuted("졸업 결과는 완료 기록으로 보관되었습니다.");
        }

        public override bool OnBack() => true;
    }

    // ───────────── 17 Final ─────────────
    public class FinalView : ScreenView
    {
        CompletedRun C => Payload as CompletedRun;
        public override string Heading => "최종 능력치";
        public override string NavLockReason => C != null ? "완료 기록 열람 중에는 진행 조작이 잠깁니다." : null;
        public override Stats? HeaderOverride => C != null ? RunView.FinalStats(C) : (Stats?)null;
        public override bool HideStats => C == null;
        public override string TermOverride => C != null ? $"{C.name} · 완료 기록 열람" : null;

        public override void BuildBody()
        {
            var c = C;
            if (c == null) { UIKit.EmptyState(body, "완료 기록이 없습니다.", "엔딩 도감", () => Flow.Show(ScreenId.Collection)); return; }
            var w = new float[] { -1, -1 };
            UIKit.DataRow(body, "hdr", new[] { "항목", "최종 값" }, w, null, false, true);
            StaticRow(body, "gpa", new[] { "최종 학점", Rules.Gpa(c.finalGpa10) + " (전체 주별 평균)" }, w);
            StaticRow(body, "hp", new[] { "체력", c.hp.ToString() }, w);
            StaticRow(body, "st", new[] { "스트레스", c.stress.ToString() }, w);
            StaticRow(body, "money", new[] { "자금", Rules.Won(c.money) }, w);
            StaticRow(body, "career", new[] { "진로역량", c.career.ToString() }, w);
            StaticRow(body, "quests", new[] { "완료 퀘스트", $"{c.questsCompleted} / {c.questsExposed} (노출된 고유 ID 기준)" }, w);
        }

        public override void BuildFooter()
        {
            if (C == null) return;
            FooterReason("");
            FooterButton("포트폴리오 보기", () => Flow.Show(ScreenId.Portfolio, C));
        }

        public override void BuildContext()
        {
            var c = C; if (c == null) return;
            CtxHeading("요약");
            CtxLine($"총 {c.termCount}학기 · 활동 {c.activityCount}회");
            CtxLine($"엔딩 {c.endingId:00} {Rules.Ending(c.endingId).name}");
            CtxMuted($"{Rules.ModeName(c.mode)} · 목표 {Rules.GoalName(c.goal)} · {c.completedAt}");
        }
    }

    // ───────────── 18 Portfolio ─────────────
    public class PortfolioView : ScreenView
    {
        CompletedRun C => Payload as CompletedRun;
        public override string Heading => "포트폴리오";
        public override string NavLockReason => C != null ? "완료 기록 열람 중에는 진행 조작이 잠깁니다." : null;
        public override Stats? HeaderOverride => C != null ? RunView.FinalStats(C) : (Stats?)null;
        public override string TermOverride => C != null ? $"{C.name} · 완료 기록 열람" : null;

        static readonly string[] Filters = { "전체", "학업", "비교과", "프로젝트", "수상", "진로", "창업" };
        string filter = "전체";
        int selectedSeq = -1;

        List<HistoryEntry> Source => C?.history ?? Run?.history ?? new List<HistoryEntry>();

        bool Match(HistoryEntry h)
        {
            if (h.kind == EntryKind.Activity && h.activity == Activity.Rest) return false;
            if (filter == "전체") return true;
            if (filter == "프로젝트") return h.tag == "프로젝트";
            return h.category == filter;
        }

        public override void OnShown() { selectedSeq = -1; filter = "전체"; Rebuild(); }

        public override void BuildBody()
        {
            var tabs = UIKit.Row(body, "Tabs", 8);
            foreach (var f in Filters)
            {
                var cap = f;
                var b = UIKit.ActionButton(tabs, f, () => { filter = cap; selectedSeq = -1; Rebuild(); }, filter == f, true, "Tab_" + f);
                UIKit.LE(b, 56, 56, 100, 100);
            }
            var list = Source.Where(Match).OrderBy(h => h.seq).ToList();
            if (list.Count == 0) { UIKit.EmptyState(body, filter == "전체" ? "아직 기록된 성과가 없습니다." : $"‘{filter}’ 분야의 기록이 없습니다.", filter == "전체" ? null : "필터 초기화", () => { filter = "전체"; Rebuild(); }); return; }
            var w = new float[] { 200, -2f, 130, 120 };
            foreach (var year in list.GroupBy(h => Rules.YearOf(h.term)))
            {
                var all = year.ToList();
                UIKit.DataRow(body, "y" + year.Key, new[] { $"{year.Key}학년", $"공부 {all.Count(h => h.kind == EntryKind.Activity && h.activity == Activity.Study)} · 근로 {all.Count(h => h.activity == Activity.Work && h.kind == EntryKind.Activity)} · 특강 {all.Count(h => h.activity == Activity.Career && h.kind == EntryKind.Activity)} · 퀘스트 {all.Count(h => h.kind == EntryKind.QuestReward)}", "분야", "태그" }, w, null, false, true);
                foreach (var h in all)
                {
                    var cap = h.seq;
                    UIKit.DataRow(body, "e" + h.seq, new[] { RunView.When(h), RunView.EntryTitle(h), h.category, string.IsNullOrEmpty(h.tag) ? "-" : h.tag }, w,
                        () => { selectedSeq = cap; RefreshSide(); MarkSelection(); }, selectedSeq == h.seq);
                }
            }
        }

        void MarkSelection()
        {
            foreach (var refs in body.GetComponentsInChildren<WidgetRefs>())
            {
                if (!refs.name.StartsWith("Row_e")) continue;
                bool sel = refs.name == "Row_e" + selectedSeq;
                refs.mark.text = sel ? "●" : "";
                refs.border.color = sel ? UIKit.Selected : UIKit.BorderC;
            }
        }

        public override void BuildFooter()
        {
            FooterReason(selectedSeq < 0 ? "활동을 선택하면 이력 상세를 볼 수 있습니다." : "");
            FooterButton("엔딩 도감", () => Flow.Show(ScreenId.Collection), false);
            FooterButton("이력 상세 보기", () => Flow.Show(ScreenId.History, new HistoryView.Focus { run = C, seq = selectedSeq }), true, selectedSeq >= 0);
        }

        public override void BuildContext()
        {
            var src = Source.Where(h => !(h.kind == EntryKind.Activity && h.activity == Activity.Rest)).ToList();
            CtxHeading("분류별 기록");
            foreach (var c in Rules.PortfolioCategories)
                CtxLine($"{c} {(c == "프로젝트" ? src.Count(h => h.tag == "프로젝트") : src.Count(h => h.category == c))}건");
            CtxGap();
            CtxMuted("게임 내 기록입니다. 실제 이력·증빙이 아닙니다.");
        }

        public override bool OnBack() { Flow.GoBack(C != null ? ScreenId.Final : ScreenId.ResultsIndex); return true; }
    }

    // ───────────── 19 History ─────────────
    public class HistoryView : ScreenView
    {
        public class Focus { public CompletedRun run; public int seq = -1; }
        Focus F => Payload as Focus;
        CompletedRun C => F?.run;
        public override string Heading => "선택 이력";
        public override string NavLockReason => C != null ? "완료 기록 열람 중에는 진행 조작이 잠깁니다." : null;
        public override Stats? HeaderOverride => C != null ? RunView.FinalStats(C) : (Stats?)null;
        public override string TermOverride => C != null ? $"{C.name} · 완료 기록 열람" : null;

        int termFilter;          // 0 = 전체
        string actFilter = "전체";
        int expanded = -1;
        static readonly string[] ActFilters = { "전체", "공부", "아르바이트", "휴식", "진로 특강", "퀘스트" };

        List<HistoryEntry> Source => C?.history ?? Run?.history ?? new List<HistoryEntry>();

        public override void OnShown()
        {
            termFilter = 0; actFilter = "전체";
            expanded = F?.seq ?? -1;
            Rebuild();
        }

        bool Match(HistoryEntry h)
        {
            if (termFilter > 0 && h.term != termFilter) return false;
            if (actFilter == "전체") return true;
            if (actFilter == "퀘스트") return h.kind == EntryKind.QuestReward;
            return h.kind == EntryKind.Activity && Rules.ActivityName(h.activity) == actFilter;
        }

        public override void BuildBody()
        {
            var src = Source;
            if (src.Count == 0)
            {
                UIKit.EmptyState(body, "아직 기록이 없습니다. 메인에서 첫 활동을 선택하면 이곳에 표시됩니다.", Run != null ? "메인으로" : null, () => Flow.ResumeRun());
                return;
            }
            var filters = UIKit.Row(body, "Filters", 8);
            var terms = new List<string> { "전체 학기" };
            int maxTerm = src.Max(h => h.term);
            for (int t = 1; t <= maxTerm; t++) terms.Add(Rules.TermLabel(t));
            var dd = UIKit.Dropdown(filters, "TermFilter", terms, termFilter, v => { termFilter = v; expanded = -1; Rebuild(); });
            UIKit.LE(dd, 56, 56, 220, 240);
            foreach (var f in ActFilters)
            {
                var cap = f;
                var b = UIKit.ActionButton(filters, f, () => { actFilter = cap; expanded = -1; Rebuild(); }, actFilter == f, true, "Tab_" + f);
                UIKit.LE(b, 56, 56, 90, -1);
            }
            var list = src.Where(Match).OrderBy(h => h.seq).ToList();
            if (list.Count == 0) { UIKit.EmptyState(body, "조건에 맞는 기록이 없습니다.", "필터 초기화", () => { termFilter = 0; actFilter = "전체"; Rebuild(); }); return; }
            var w = new float[] { 230, -2f, -1.4f };
            UIKit.DataRow(body, "hdr", new[] { "주차", "활동", "결과" }, w, null, false, true);
            foreach (var h in list)
            {
                var cap = h.seq;
                UIKit.DataRow(body, "h" + h.seq, new[] { RunView.When(h), RunView.EntryTitle(h), h.kind == EntryKind.QuestReward ? $"[{h.tag}] {h.category}" : DeltaShort(h) }, w,
                    () => { expanded = expanded == cap ? -1 : cap; Rebuild(); }, expanded == h.seq);
                if (expanded == h.seq)
                {
                    var card = UIKit.Card(body, "Detail_" + h.seq, 20, 6);
                    UIKit.Text(card, h.resultText, UIKit.BodySize, UIKit.TitleC, true);
                    UIKit.Text(card, "선택 전  " + StatsLine(h.before), UIKit.SubSize, UIKit.Muted);
                    UIKit.Text(card, "선택 후  " + StatsLine(h.after), UIKit.SubSize, UIKit.BodyC);
                    if (h.after.career != h.before.career) UIKit.Text(card, $"진로역량 {h.before.career} → {h.after.career}", UIKit.SubSize, UIKit.BodyC);
                    if (!string.IsNullOrEmpty(h.form)) UIKit.Text(card, "참가 형태: " + h.form, UIKit.SubSize, UIKit.Selected, true);
                }
            }
        }

        static string DeltaShort(HistoryEntry h)
        {
            var d = Rules.Diff(h.before, h.after);
            var parts = new List<string>();
            if (d.gpa10 != 0) parts.Add("학점 " + Rules.SignedGpa(d.gpa10));
            if (d.hp != 0) parts.Add("체력 " + Rules.Signed(d.hp));
            if (d.stress != 0) parts.Add("스트레스 " + Rules.Signed(d.stress));
            if (d.money != 0) parts.Add(Rules.SignedWon(d.money));
            if (d.career != 0) parts.Add("진로 " + Rules.Signed(d.career));
            return parts.Count == 0 ? "변화 없음" : string.Join(" · ", parts);
        }

        public override void BuildFooter()
        {
            FooterReason("");
            if (CanGoBackHere) FooterButton("뒤로", () => Flow.GoBack(ScreenId.Week), false);
            FooterButton("이전 기록 비교", () => Flow.Show(ScreenId.Collection));
        }

        bool CanGoBackHere => Flow.CanGoBack;

        public override void BuildContext()
        {
            var h = Source.FirstOrDefault(x => x.seq == expanded);
            CtxHeading("선택 당시 전후 수치");
            if (h == null) { CtxMuted("행을 선택하면 펼쳐서 표시합니다."); }
            else
            {
                CtxLine(RunView.When(h) + " · " + RunView.EntryTitle(h));
                CtxLine("전: " + StatsLine(h.before));
                CtxLine("후: " + StatsLine(h.after));
                CtxLine("참가 형태: " + (string.IsNullOrEmpty(h.form) ? "-" : h.form));
            }
            CtxGap();
            CtxMuted($"전체 기록 {Source.Count}건 · 활동 {Source.Count(x => x.kind == EntryKind.Activity)}건");
        }

        public override bool OnBack() { if (Flow.CanGoBack) Flow.GoBack(); else Flow.ResumeRun(); return true; }
    }

    // ───────────── 20 Collection ─────────────
    public class CollectionView : ScreenView
    {
        public override string Heading => "엔딩 도감";
        readonly List<string> picks = new List<string>();

        public override void BuildBody()
        {
            var unlocked = Store.UnlockedEndings();
            var grid = UIKit.Rect("Endings", body);
            var gl = grid.gameObject.AddComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(330, 120); gl.spacing = new Vector2(12, 12); gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 3;
            foreach (var e in Rules.Endings.OrderBy(x => x.id))
            {
                bool on = unlocked.Contains(e.id);
                var cell = UIKit.Framed(grid, "Ending_" + e.id, on ? UIKit.SoftBlue : UIKit.Bg, on ? UIKit.Selected : UIKit.BorderC, out _, out _, on ? 3 : 2);
                UIKit.VStack(cell, 4, 14);
                UIKit.Text(cell, $"{e.id:00} · {(on ? "해금" : "미해금")}", UIKit.SubSize, on ? UIKit.Selected : UIKit.Muted, true);
                UIKit.Text(cell, on ? e.name : "???", UIKit.BodySize, on ? UIKit.TitleC : UIKit.Muted, true);
                UIKit.Text(cell, on ? e.condition : "조건 비공개", UIKit.SubSize - 4, UIKit.Muted);
            }
            int rows = Mathf.CeilToInt(Rules.Endings.Length / 3f);
            UIKit.LE(grid, rows * 132, rows * 132);

            Gap(8);
            UIKit.Label(body, "완료 회차 비교 (같은 모드 2개 선택)");
            var done = Store.Root.completed;
            if (done.Count == 0) { UIKit.EmptyState(body, "완료한 회차가 없습니다. 졸업하면 이곳에 기록됩니다."); return; }
            picks.RemoveAll(id => done.All(c => c.runId != id));
            foreach (var c in done)
            {
                var cap = c.runId;
                bool sel = picks.Contains(c.runId);
                UIKit.ChoiceRow(body, null, "run_" + c.runId, RunView.Label(c), $"목표 {Rules.GoalName(c.goal)} · 최종 학점 {Rules.Gpa(c.finalGpa10)} · {Rules.Won(c.money)} · 활동 {c.activityCount}회 · {c.completedAt}", sel, on =>
                {
                    if (on && !picks.Contains(cap)) { picks.Add(cap); if (picks.Count > 2) picks.RemoveAt(0); }
                    else if (!on) picks.Remove(cap);
                    Rebuild();
                });
            }
            var reason = CompareReason(out var a, out var b);
            if (reason != null) Para(reason, UIKit.SubSize, UIKit.Muted);
            else
            {
                var w = new float[] { -1, -1.4f, -1.4f };
                UIKit.DataRow(body, "cmp_h", new[] { "비교", a.name, b.name }, w, null, false, true);
                StaticRow(body, "cmp_gpa", new[] { "최종 학점", Rules.Gpa(a.finalGpa10), Rules.Gpa(b.finalGpa10) }, w);
                StaticRow(body, "cmp_money", new[] { "자금", Rules.Won(a.money), Rules.Won(b.money) }, w);
                StaticRow(body, "cmp_act", new[] { "활동 수", a.activityCount + "회", b.activityCount + "회" }, w);
                StaticRow(body, "cmp_end", new[] { "엔딩", Rules.Ending(a.endingId).name, Rules.Ending(b.endingId).name }, w);
            }
        }

        string CompareReason(out CompletedRun a, out CompletedRun b)
        {
            a = b = null;
            var done = Store.Root.completed;
            if (done.Count < 2) return "비교하려면 완료 회차가 2개 이상 필요합니다. 지금은 도감만 이용할 수 있습니다.";
            if (picks.Count < 2) return "비교할 회차 2개를 선택하세요.";
            a = done.First(c => c.runId == picks[0]); b = done.First(c => c.runId == picks[1]);
            if (a.mode != b.mode) return "모드가 다른 회차끼리는 비교할 수 없습니다. 같은 모드의 회차를 선택하세요.";
            return null;
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("타이틀로", () => { Flow.ClearBack(); Flow.Show(ScreenId.Title, null, false); }, false);
            FooterButton("다시 플레이", () => Flow.Show(ScreenId.Replay));
        }

        public override void BuildContext()
        {
            CtxHeading($"해금 {Store.UnlockedEndings().Count}/6");
            CtxGap();
            CtxHeading("완료 회차");
            if (Store.Root.completed.Count == 0) CtxMuted("없음");
            foreach (var c in Store.Root.completed) CtxLine($"· {c.name}: 목표 {Rules.GoalName(c.goal)} · {Rules.ModeName(c.mode)}");
        }

        public override bool OnBack() { if (Flow.CanGoBack) Flow.GoBack(); else Flow.Show(ScreenId.Title, null, false); return true; }
    }

    // ───────────── 21 Replay ─────────────
    public class ReplayView : ScreenView
    {
        public override string Heading => "재도전";
        public override bool HideStats => !Store.HasRun;

        public override void BuildBody()
        {
            Para("다시 도전할까요?", 34, UIKit.TitleC, true);
            Sub("완료한 회차와 엔딩 도감은 새 게임을 시작해도 교체되지 않습니다.");
            var col = UIKit.Rect("Menu", body);
            var v = UIKit.VStack(col, 12); v.childForceExpandWidth = false;
            var a = UIKit.ActionButton(col, "새 게임", () => Flow.Guard(() => Flow.Show(ScreenId.Admission)), true); UIKit.LE(a, 64, 64, 420, 420);
            var b = UIKit.ActionButton(col, "이어하기", () => Flow.Guard(Flow.ResumeRun), false, Store.HasRun); UIKit.LE(b, 64, 64, 420, 420);
            if (!Store.HasRun) UIKit.Text(col, "진행 중인 회차가 없어 이어하기를 사용할 수 없습니다.", UIKit.SubSize, UIKit.Muted);
            var c = UIKit.ActionButton(col, "타이틀로", () => Flow.Guard(() => { Flow.ClearBack(); Flow.Show(ScreenId.Title, null, false); }), false); UIKit.LE(c, 64, 64, 420, 420);
        }

        public override void BuildContext()
        {
            CtxHeading("보존된 기록");
            CtxLine($"해금 엔딩 {Store.UnlockedEndings().Count}/6");
            CtxLine($"완료 회차 {Store.Root.completed.Count}개");
            CtxGap();
            CtxHeading("현재 진행");
            CtxLine(Store.HasRun ? $"{Store.Run.name} · {Rules.TermLabel(Store.Run.term)} {Store.Run.week}주차" : "없음");
        }
    }
}
