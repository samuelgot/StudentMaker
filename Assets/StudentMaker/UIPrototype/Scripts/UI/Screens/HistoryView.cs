using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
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
}
