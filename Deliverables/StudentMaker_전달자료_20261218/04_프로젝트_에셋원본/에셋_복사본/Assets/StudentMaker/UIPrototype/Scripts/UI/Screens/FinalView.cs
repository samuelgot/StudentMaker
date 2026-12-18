using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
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
}
