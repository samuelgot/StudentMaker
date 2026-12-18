using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ResultsIndexView : ScreenView
    {
        public override string Heading => "결과 목록";
        int selectedTerm = -1;

        public override void BuildBody()
        {
            var r = Run;
            var reports = r?.termReports ?? new List<TermReport>();
            if (reports.Count == 0) { UIKit.EmptyState(body, "첫 학기가 끝나면 결과가 표시됩니다."); return; }
            var w = new float[] { -1, -1, -1, -1.2f };
            UIKit.DataRow(body, "hdr", new[] { "학년", "학기", "평균 학점", "목표" }, w, null, false, true);
            foreach (var t in reports.OrderBy(x => x.term))
            {
                var cap = t.term;
                UIKit.DataRow(body, "term" + t.term, new[] { $"{t.year}학년", $"{t.semester}학기", Rules.Gpa(t.avgGpa), t.goalMet ? "달성" : "미달성" }, w,
                    () => { selectedTerm = cap; Rebuild(); }, selectedTerm == t.term);
            }
        }

        public override void BuildFooter()
        {
            var t = Run?.termReports.FirstOrDefault(x => x.term == selectedTerm);
            FooterReason(t == null && (Run?.termReports.Count ?? 0) > 0 ? "학기를 선택하면 결과를 볼 수 있습니다." : "");
            FooterButton("포트폴리오", () => Flow.Show(ScreenId.Portfolio, null), false, Run != null);
            FooterButton("학기 결과 보기", () => Flow.Show(ScreenId.Semester, new SemesterView.ReadOnly { report = t }), true, t != null);
        }

        public override void BuildContext()
        {
            var t = Run?.termReports.OrderBy(x => x.term).LastOrDefault();
            CtxHeading("최근 완료 학기");
            if (t == null) { CtxMuted("없음"); return; }
            CtxLine($"{t.year}학년 {t.semester}학기 · 평균 {Rules.Gpa(t.avgGpa)}");
            CtxLine($"목표 {Rules.GoalName(t.goal)}: {(t.goalMet ? "달성" : "미달성")}");
            CtxMuted(t.goalBasis);
        }
    }
}
