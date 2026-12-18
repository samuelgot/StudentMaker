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
        string preview = ActivityKey.Idle;
        public override string ActivityPreview => preview;

        public override void OnShown() { preview = ActivityKey.Idle; draft = Run != null ? new List<int>(Run.weeklyPlan.Count == 5 ? Run.weeklyPlan : Rules.DefaultPlan()) : Rules.DefaultPlan(); Rebuild(); }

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
                UIKit.LE(row, 104, 104);
                var t = UIKit.Text(row, Rules.Weekdays[i] + "요일", UIKit.BodySize, UIKit.TitleC, true, TextAlignmentOptions.MidlineLeft);
                UIKit.LE(t, -1, -1, 140, 140, 0);
                var dd = UIKit.Dropdown(row, "Plan_" + i, Rules.ScheduleOptions, draft[i], v => { draft[day] = v; preview = new[] { ActivityKey.Class, ActivityKey.Assignment, ActivityKey.Study, ActivityKey.Career, ActivityKey.Work, ActivityKey.Rest }[v]; RefreshSide(); });
                UIKit.LE(dd, 84, 84, 260, 320, 1);
            }
            DeadlineSection();
        }

        /// <summary>승인된 퀘스트 중 마감일이 있는 항목. 같은 id는 한 번만 표시하고, 실제 날짜 기준 남은 기간과 상태를 보여준다.</summary>
        void DeadlineSection()
        {
            var quests = Store.Catalog.All()
                .GroupBy(q => q.id).Select(g => g.First())
                .Where(q => Rules.TryParseDate(q.deadline, out _))
                .OrderBy(q => q.deadline, StringComparer.Ordinal).ToList();
            UIKit.Text(body, "퀘스트 마감 일정 (실제 날짜 기준)", UIKit.BodySize, UIKit.TitleC, true);
            if (Run != null) UIKit.Text(body, $"현재 게임 시점: {Rules.TermLabel(Run.term)} {Run.week}주차 · 마감은 실제 날짜(한국 시간)로 판정합니다.", UIKit.SubSize, UIKit.Muted);
            if (quests.Count == 0) { UIKit.Text(body, "표시할 마감 일정이 없습니다.", UIKit.SubSize, UIKit.Muted); return; }
            var w = new float[] { -2.2f, 300, 190 };   // 마감일·D-day가 한 줄에 들어가도록
            UIKit.DataRow(body, "dl_hdr", new[] { "제목", "마감일 · 남은 기간", "상태" }, w, null, false, true);
            foreach (var q in quests)
            {
                string title = (q.sample ? "[가상] " : "") + q.title;
                UIKit.DataRow(body, "dl_" + q.id, new[] { title, $"{q.deadline} · {Rules.DDayLabel(q.deadline)}", QuestUI.Status(Store, q) }, w, null, false);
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
