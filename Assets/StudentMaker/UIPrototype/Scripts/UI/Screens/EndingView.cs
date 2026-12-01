using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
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
}
