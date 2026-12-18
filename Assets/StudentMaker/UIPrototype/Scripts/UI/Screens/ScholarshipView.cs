using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ScholarshipView : ScreenView
    {
        public override string Heading => "장학금";
        int choice = -1;
        public override string ActivityPreview => choice == 0 ? ActivityKey.Assignment : ActivityKey.Idle;
        QuestDef Q => Payload as QuestDef ?? Store.Catalog.Find(QuestCatalog.SampleScholarshipId);
        public override void OnShown() { choice = -1; Rebuild(); }   // 이전 선택이 화면에 남지 않게 본문까지 다시 그린다

        public override void BuildBody()
        {
            var q = Q;
            Para(q.title, 34, UIKit.TitleC, true);
            QuestUI.Details(body, q);
            Para(q.description, UIKit.SubSize, UIKit.Muted);
            UIKit.Label(body, "어떻게 할까요?");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            UIKit.ChoiceRow(body, g, "A", "A  신청서 준비", "퀘스트를 수락하고 공부 목표를 진행 중으로 등록합니다.", choice == 0, on => { choice = on ? 0 : (choice == 0 ? -1 : choice); RefreshSide(); });
            UIKit.ChoiceRow(body, g, "B", "B  다음 기회에", "상태를 유지하고 목록으로 돌아갑니다.", choice == 1, on => { choice = on ? 1 : (choice == 1 ? -1 : choice); RefreshSide(); });
        }

        public override void BuildFooter()
        {
            var block = Store.AcceptBlockReason(Q);
            if (choice == 0)
            {
                FooterReason(block ?? "");
                FooterButton("퀘스트 수락", Accept, true, block == null);
            }
            else if (choice == 1) { FooterReason(""); FooterButton("돌아가기", () => Flow.Show(ScreenId.Quests, null, false)); }
            else { FooterReason("A 또는 B를 선택하세요."); FooterButton("퀘스트 수락", null, true, false); }
        }

        void Accept() => Flow.Handle(Store.AcceptQuest(Q), Accept, () => { Flow.ShowToast("퀘스트를 수락했습니다: " + Q.title); Flow.Show(ScreenId.Quests, null, false); });

        public override void BuildContext()
        {
            QuestUI.SourceInfo(this, Ctx, Q);
            CtxGap();
            CtxHeading("조건");
            CtxLine($"{Q.audience} · 목표 {QuestUI.Goal(Q)}");
            CtxGap();
            CtxHeading("게임 보상");
            CtxLine("완료 시 활동 기록 1건 [장학] 태그");
            CtxMuted("실제 신청은 공식 페이지에서 진행합니다.");
            CtxMuted("상태: " + QuestUI.Status(Store, Q));
        }

        public override bool OnBack() { Flow.Show(ScreenId.Quests, null, false); return true; }
    }

    // ───────────── 09 Career ─────────────
}
