using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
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
            var tabs = UIKit.HorizontalTabs(body, "Tabs");
            foreach (var f in Filters)
            {
                var cap = f;
                var b = UIKit.ActionButton(tabs, f, () => { filter = cap; selectedSeq = -1; Rebuild(); }, filter == f, true, "Tab_" + f);
                UIKit.LE(b, 84, 84, 120, 120);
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
            if (C == null && Run?.phase == RunPhase.TermResult)
                FooterButton("학기 결과", () => Flow.Show(ScreenId.Semester, null, false), false);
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
}
