using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ContestView : ScreenView
    {
        public override string Heading => "공모전·창업";
        int choice = -1;
        public override string ActivityPreview => choice == 0 || choice == 1 ? ActivityKey.Assignment : ActivityKey.Idle;
        QuestDef Q => Payload as QuestDef ?? Store.Catalog.Find(QuestCatalog.SampleContestId);
        static readonly string[] Forms = { "팀", "개인" };
        public override void OnShown() { choice = -1; Rebuild(); }   // 이전 선택이 화면에 남지 않게 본문까지 다시 그린다

        public override void BuildBody()
        {
            var q = Q;
            Para(q.title, 34, UIKit.TitleC, true);
            QuestUI.Details(body, q);
            Para(q.description, UIKit.SubSize, UIKit.Muted);
            UIKit.Label(body, "참가 형태");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            string[] titles = { "A  팀으로 도전", "B  개인으로 제출", "C  참여하지 않음" };
            string[] descs = { "팀원과 함께 준비합니다. 공부 3회 목표 등록.", "혼자 준비해 제출합니다. 공부 3회 목표 등록.", "목록으로 돌아갑니다." };
            for (int i = 0; i < 3; i++)
            {
                int c = i;
                UIKit.ChoiceRow(body, g, "opt" + i, titles[i], descs[i], choice == i, on => { choice = on ? c : (choice == c ? -1 : choice); RefreshSide(); });
            }
        }

        public override void BuildFooter()
        {
            var block = Store.AcceptBlockReason(Q);
            if (choice == 0 || choice == 1) { FooterReason(block ?? ""); FooterButton("도전하기", Accept, true, block == null); }
            else if (choice == 2) { FooterReason(""); FooterButton("돌아가기", () => Flow.Show(ScreenId.Quests, null, false)); }
            else { FooterReason("참가 형태를 선택하세요."); FooterButton("도전하기", null, true, false); }
        }

        void Accept()
        {
            string form = Forms[choice];
            Flow.Handle(Store.AcceptQuest(Q, form), Accept, () => { Flow.ShowToast($"공모전 {form} 참가를 등록했습니다."); Flow.Show(ScreenId.Quests, null, false); });
        }

        public override void BuildContext()
        {
            CtxHeading("준비 기간");
            CtxLine($"목표 {QuestUI.Goal(Q)} (학기를 넘어도 유지)");
            var p = Store.Progress(Q.id);
            CtxLine(p == null ? "진행 주 수: 시작 전" : $"진행 {p.count}/{p.goalCount}회 · {Rules.TermLabel(p.acceptedTerm)} {p.acceptedWeek}주차 수락");
            CtxGap();
            CtxHeading("이력에 표시될 참가 형태");
            CtxLine(choice == 0 ? "팀" : choice == 1 ? "개인" : p?.form ?? "미선택");
            CtxGap();
            QuestUI.SourceInfo(this, Ctx, Q);
        }

        public override bool OnBack() { Flow.Show(ScreenId.Quests, null, false); return true; }
    }

    // ───────────── 11 Import (관리자) ─────────────
}
