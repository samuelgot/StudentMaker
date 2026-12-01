using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class WeekView : ScreenView
    {
        public override string Heading => "주간 메인";
        Activity? selected;
        int selTerm = -1, selWeek = -1;

        public override void OnShown()
        {
            if (Run != null && (Run.term != selTerm || Run.week != selWeek)) { selected = null; selTerm = Run.term; selWeek = Run.week; }
        }

        public override void BuildBody()
        {
            var r = Run;
            if (r == null) { UIKit.EmptyState(body, "진행 중인 회차가 없습니다.", "타이틀로", () => Flow.Show(ScreenId.Title)); return; }
            if (r.week != selWeek || r.term != selTerm) { selected = null; selTerm = r.term; selWeek = r.week; }
            Para(Rules.SituationTitle(r.term, r.week), 34, UIKit.TitleC, true);
            Para(Rules.SituationBody(r.term, r.week));
            Gap(8);
            UIKit.Label(body, "이번 주 활동 (하나 선택)");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            var opts = new[] { ('A', Activity.Study), ('B', Activity.Work), ('C', Activity.Rest) };
            foreach (var (key, act) in opts)
            {
                var d = Rules.Delta(act);
                string desc = act switch
                {
                    Activity.Study => "도서관에서 과제와 복습을 한다.",
                    Activity.Work => "카페 아르바이트로 생활비를 번다.",
                    _ => "기숙사에서 푹 쉬며 컨디션을 회복한다."
                };
                var cap = act;
                UIKit.ChoiceRow(body, g, "act_" + act, $"{key}  {Rules.ActivityName(act)}", desc, selected == act, on =>
                {
                    if (on) selected = cap; else if (selected == cap) selected = null;
                    RefreshSide();
                }, Store.CommitBlockReason() == null);
            }
        }

        public override void BuildFooter()
        {
            var block = Store.CommitBlockReason();
            string reason = block ?? (selected == null ? "활동을 하나 선택하면 확정할 수 있습니다." : "");
            FooterReason(reason);
            FooterButton("일정표", () => Flow.Show(ScreenId.Schedule), false);
            FooterButton("선택하기", Commit, true, block == null && selected != null);
        }

        void Commit()
        {
            if (selected == null) return;
            var act = selected.Value;
            Flow.Handle(Store.CommitActivity(act), Commit, () => { selected = null; Flow.Show(ScreenId.Outcome, null, false); });
        }

        public override void BuildContext()
        {
            var r = Run; if (r == null) return;
            CtxHeading("이번 주 일정");
            var plan = r.weeklyPlan.Count == 5 ? r.weeklyPlan : Rules.DefaultPlan();
            CtxLine(string.Join("  ", Enumerable.Range(0, 5).Select(i => $"{Rules.Weekdays[i]} {Rules.ScheduleOptions[plan[i]]}")));
            CtxMuted("일정표는 예상 일정입니다. 실제 변화는 ‘선택하기’에서만 적용됩니다.");
            CtxGap();
            CtxHeading("선택의 예상 변화");
            if (selected == null) CtxMuted("활동을 선택하면 표시됩니다.");
            else
            {
                var after = Rules.Apply(r.stats, selected.Value);
                var d = Rules.Diff(r.stats, after);
                CtxLine($"학점 {Rules.Gpa(r.stats.gpa10)} → {Rules.Gpa(after.gpa10)} ({Rules.SignedGpa(d.gpa10)})");
                CtxLine($"체력 {r.stats.hp} → {after.hp} ({Colored(d.hp, true)})");
                CtxLine($"스트레스 {r.stats.stress} → {after.stress} ({Colored(d.stress, false)})");
                CtxLine($"돈 {Rules.Won(r.stats.money)} → {Rules.Won(after.money)} ({Rules.SignedWon(d.money)})");
                var qs = r.quests.Where(q => q.status == QuestStatus.Active && q.goalActivity == selected.Value).ToList();
                foreach (var q in qs) CtxMuted($"퀘스트 진행 +1: {Store.Catalog.Find(q.id)?.title} ({q.count + 1}/{q.goalCount})");
            }
            CtxGap();
            CtxHeading("수락한 퀘스트");
            var act = r.quests.Where(q => q.status == QuestStatus.Active).ToList();
            if (act.Count == 0) CtxMuted("진행 중인 퀘스트가 없습니다.");
            foreach (var q in act)
                CtxLine($"· {Store.Catalog.Find(q.id)?.title ?? q.id}  {Rules.ActivityName(q.goalActivity)} {q.count}/{q.goalCount}");
        }

        static string Colored(int v, bool upGood)
        {
            var s = Rules.Signed(v);
            if (v == 0) return s;
            return UIKit.ColorTag(s, (v > 0) == upGood ? UIKit.Good : UIKit.Bad);
        }

        public override bool OnBack() => true;
    }

    // ───────────── 05 Schedule ─────────────
}
