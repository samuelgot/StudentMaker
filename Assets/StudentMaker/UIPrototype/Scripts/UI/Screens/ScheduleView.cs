using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ScheduleView : ScreenView
    {
        public override string Heading => "주간 일정표";
        List<int> draft;

        public override void OnShown() { draft = Run != null ? new List<int>(Run.weeklyPlan.Count == 5 ? Run.weeklyPlan : Rules.DefaultPlan()) : Rules.DefaultPlan(); Rebuild(); }

        bool Dirty => Run != null && draft != null && !draft.SequenceEqual(Run.weeklyPlan.Count == 5 ? Run.weeklyPlan : Rules.DefaultPlan());

        public override void BuildBody()
        {
            if (Run == null) { UIKit.EmptyState(body, "진행 중인 회차가 없습니다.", "타이틀로", () => Flow.Show(ScreenId.Title)); return; }
            draft ??= new List<int>(Run.weeklyPlan);
            Sub("요일별 예정 활동을 고릅니다. 일정표는 계획 저장만 하며 능력치와 주차는 메인의 ‘선택하기’에서만 변합니다.");
            for (int i = 0; i < 5; i++)
            {
                int day = i;
                var row = UIKit.Framed(body, "Day_" + i, UIKit.Panel, UIKit.BorderC, out _, out _);
                var h = UIKit.HStack(row, 16, 0, TextAnchor.MiddleLeft); h.padding = new RectOffset(20, 20, 8, 8);
                UIKit.LE(row, UIKit.RowH, UIKit.RowH);
                var t = UIKit.Text(row, Rules.Weekdays[i] + "요일", UIKit.BodySize, UIKit.TitleC, true, TextAlignmentOptions.MidlineLeft);
                UIKit.LE(t, -1, -1, 140, 140, 0);
                var dd = UIKit.Dropdown(row, "Plan_" + i, Rules.ScheduleOptions, draft[i], v => { draft[day] = v; RefreshSide(); });
                UIKit.LE(dd, 56, 56, 260, 320, 1);
            }
        }

        public override void BuildFooter()
        {
            FooterReason(Dirty ? "저장하지 않은 변경이 있습니다." : "");
            FooterButton("뒤로", () => TryLeave(), false);
            FooterButton("일정 확정", Save, true, Run != null);
        }

        void Save() => Flow.Handle(Store.SavePlan(draft), Save, () => { Flow.ShowToast("주간 일정을 저장했습니다."); Flow.Show(ScreenId.Week, null, false); });

        bool TryLeave()
        {
            if (Dirty)
                Flow.modal.Confirm("변경 폐기", "저장하지 않은 일정 변경을 버리고 나갈까요?", "버리기", "계속 수정", () => { draft = null; Flow.GoBack(ScreenId.Week); });
            else Flow.GoBack(ScreenId.Week);
            return true;
        }

        public override void BuildContext()
        {
            if (Run == null) return;
            CtxHeading("주간 목표");
            CtxLine($"{Rules.GoalName(Run.goal)}: {Rules.GoalRule(Run.goal)}");
            CtxGap();
            CtxHeading("선택한 일정 요약");
            if (draft != null)
            {
                for (int i = 0; i < 5; i++) CtxLine($"{Rules.Weekdays[i]}  {Rules.ScheduleOptions[draft[i]]}");
                var counts = draft.GroupBy(x => x).Select(gp => $"{Rules.ScheduleOptions[gp.Key]} {gp.Count()}").ToArray();
                CtxMuted(string.Join(" · ", counts));
            }
        }

        public override bool OnBack() => TryLeave();
    }

    // ───────────── 06 Outcome ─────────────
}
