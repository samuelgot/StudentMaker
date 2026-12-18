using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class CareerView : ScreenView
    {
        public override string Heading => "진로 특강";
        int choice = -1;
        public override string ActivityPreview => choice == 1 ? ActivityKey.Idle : ActivityKey.Career;
        QuestDef Q => Payload as QuestDef ?? Store.Catalog.Find(QuestCatalog.SampleCareerId);
        public override void OnShown() { choice = -1; Rebuild(); }   // 이전 선택이 화면에 남지 않게 본문까지 다시 그린다

        string Block()
        {
            var b = Store.CommitBlockReason();
            if (b != null) return b;
            if (Run.stats.hp < Rules.CareerTalkMinHp) return $"체력이 {Rules.CareerTalkMinHp} 미만(현재 {Run.stats.hp})이라 참여할 수 없습니다. 먼저 휴식하세요.";
            var p = Store.Progress(Q.id);
            if (p != null && p.status == QuestStatus.Completed) return "이미 참여를 완료한 특강입니다.";
            if (p == null && Rules.IsExpired(Q)) return "신청 기한이 지났습니다.";
            return null;
        }

        public override void BuildBody()
        {
            var q = Q;
            Para(q.title, 34, UIKit.TitleC, true);
            QuestUI.Details(body, q);
            Para(q.description, UIKit.SubSize, UIKit.Muted);
            UIKit.Label(body, "참여할까요?");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            UIKit.ChoiceRow(body, g, "A", "A  참여한다", "이번 주 활동을 특강으로 확정합니다. 체력 -5 · 진로 +1", choice == 0, on => { choice = on ? 0 : (choice == 0 ? -1 : choice); RefreshSide(); });
            UIKit.ChoiceRow(body, g, "B", "B  다른 일정이 있다", "목록으로 돌아갑니다.", choice == 1, on => { choice = on ? 1 : (choice == 1 ? -1 : choice); RefreshSide(); });
        }

        public override void BuildFooter()
        {
            var block = Run == null ? "진행 중인 회차가 없습니다." : Block();
            if (choice == 0) { FooterReason(block ?? ""); FooterButton("참여하기", Join, true, block == null); }
            else if (choice == 1) { FooterReason(""); FooterButton("돌아가기", () => Flow.Show(ScreenId.Quests, null, false)); }
            else { FooterReason(block ?? "A 또는 B를 선택하세요."); FooterButton("참여하기", null, true, false); }
        }

        void Join() => Flow.Handle(Store.CommitActivity(Activity.Career, Q), Join, () => Flow.Show(ScreenId.Outcome, null, false));

        public override void BuildContext()
        {
            CtxHeading("취업·진로");
            CtxLine("소요 2시간 (설명용)");
            CtxLine("체력 -5 · 진로 +1 · 참여 즉시 완료");
            CtxGap();
            QuestUI.SourceInfo(this, Ctx, Q);
            if (Run != null) { CtxGap(); CtxMuted($"현재 체력 {Run.stats.hp} · 진로역량 {Run.stats.career}"); }
        }

        public override bool OnBack() { Flow.Show(ScreenId.Quests, null, false); return true; }
    }

    // ───────────── 10 Contest ─────────────
}
