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
        public override string Heading => Run != null && Run.hasPending ? $"{Run.pending.label} 결과 · {Run.pending.week}주차" : "선택 결과";
        public override string NavLockReason => "결과를 확인하고 다음 주로 진행하세요.";

        public override void BuildBody()
        {
            var r = Run;
            if (r == null || !r.hasPending) { UIKit.EmptyState(body, "표시할 결과가 없습니다.", "메인으로", () => Flow.ResumeRun()); return; }
            var p = r.pending;
            var summary = UIKit.Card(body, "ResultSummary", 10, 4);
            string career = p.after.career != p.before.career ? $" · 진로 {Rules.Signed(p.after.career-p.before.career)}" : "";
            UIKit.Text(summary, p.resultText + career, 26, UIKit.TitleC, true);
            var scene = UIKit.Rect("ResultScene", body);
            UIKit.HStack(scene, 16, 0, TextAnchor.UpperLeft);
            var numbers = UIKit.Rect("ResultStats", scene);
            UIKit.VStack(numbers, 10);
            UIKit.LE(numbers, -1, -1, 320, -1, 1);
            var top = UIKit.Rect("StatTilesTop", numbers); UIKit.HStack(top, 10, 0, TextAnchor.MiddleLeft, true); UIKit.LE(top, 92, 92);
            var bottom = UIKit.Rect("StatTilesBottom", numbers); UIKit.HStack(bottom, 10, 0, TextAnchor.MiddleLeft, true); UIKit.LE(bottom, 92, 92);
            Tile(top, "학점", Rules.Gpa(p.before.gpa10), Rules.Gpa(p.after.gpa10), Rules.SignedGpa(p.after.gpa10-p.before.gpa10));
            Tile(top, "체력", p.before.hp.ToString(), p.after.hp.ToString(), Rules.Signed(p.after.hp-p.before.hp));
            Tile(bottom, "스트레스", p.before.stress.ToString(), p.after.stress.ToString(), Rules.Signed(p.after.stress-p.before.stress));
            Tile(bottom, "자금", Rules.Won(p.before.money), Rules.Won(p.after.money), Rules.SignedWon(p.after.money-p.before.money));
            var actor = UIKit.Rect("ResultActor", scene);
            UIKit.LE(actor, 200, 200, 180, 180, 0);
            var actorImage = actor.gameObject.AddComponent<Image>(); actorImage.raycastTarget = false;
            var action = actor.gameObject.AddComponent<ActivityDot>(); action.image = actorImage;
            action.Show(ActivityKey.From(p.activity));
            if (p.completedQuestTitles.Count > 0)
            {
                Gap(8);
                foreach (var t in p.completedQuestTitles) Para("퀘스트 완료: " + t, UIKit.BodySize, UIKit.Good, true);
            }
        }

        static void Tile(Transform parent, string label, string before, string after, string delta)
        {
            var card=UIKit.Card(parent,"StatTile_"+label,10,3);
            UIKit.LE(card,92,92,140,-1,1);
            UIKit.Text(card,label+" ("+delta+")",22,UIKit.Muted,true);
            UIKit.Text(card,before+" → "+after,26,UIKit.TitleC,true);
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
