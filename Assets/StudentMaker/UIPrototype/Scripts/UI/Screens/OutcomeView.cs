using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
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
}
