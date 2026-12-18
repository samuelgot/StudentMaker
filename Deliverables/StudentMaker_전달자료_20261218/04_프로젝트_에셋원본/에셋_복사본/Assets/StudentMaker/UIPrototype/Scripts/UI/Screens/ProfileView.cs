using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ProfileView : ScreenView
    {
        public override string Heading => "내 정보";

        public override void BuildBody()
        {
            var r = Run;
            if (r == null) { UIKit.EmptyState(body, "진행 중인 회차가 없습니다.", "타이틀로", () => Flow.Show(ScreenId.Title)); return; }
            var w = new float[] { 240, -1 };
            StaticRow(body, "name", new[] { "이름", r.name }, w);
            StaticRow(body, "gender", new[] { "성별", r.gender == CharacterGender.Female ? "여자 대학생" : "남자 대학생" }, w);
            StaticRow(body, "major", new[] { "전공", r.major }, w);
            StaticRow(body, "term", new[] { "학년·학기", $"{Rules.TermLabel(r.term)} {r.week}주차 ({Rules.ModeName(r.mode)})" }, w);
            StaticRow(body, "goal", new[] { "목표", $"{Rules.GoalName(r.goal)} — {Rules.GoalRule(r.goal)}" }, w);
            Gap(8);
            UIKit.Label(body, "네 능력치");
            var w2 = new float[] { -1, -1, -1, -1 };
            UIKit.DataRow(body, "hdr", new[] { "학점", "체력", "스트레스", "돈" }, w2, null, false, true);
            StaticRow(body, "stats", new[] { Rules.Gpa(r.stats.gpa10), r.stats.hp.ToString(), r.stats.stress.ToString(), Rules.Won(r.stats.money) }, w2);
            Sub("읽기 전용입니다. 현재 회차와 같은 상태를 표시합니다.");
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("메인으로", () => Flow.ResumeRun(), true, Run != null);
        }

        public override void BuildContext()
        {
            var r = Run; if (r == null) return;
            CtxHeading("진로역량");
            CtxLine(r.stats.career.ToString());
            CtxGap();
            CtxHeading("진행 중 퀘스트");
            CtxLine($"{r.quests.Count(q => q.status == QuestStatus.Active)}건 (완료 {r.quests.Count(q => q.status == QuestStatus.Completed)}건)");
        }
    }

    // ───────────── 23 ResultsIndex ─────────────
}
