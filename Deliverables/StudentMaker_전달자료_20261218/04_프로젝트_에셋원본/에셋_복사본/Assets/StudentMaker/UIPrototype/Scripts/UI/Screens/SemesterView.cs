using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class SemesterView : ScreenView
    {
        public class ReadOnly { public TermReport report; public CompletedRun run; }
        ReadOnly RO => Payload as ReadOnly;
        bool Live => RO == null;
        TermReport Report => RO?.report ?? (Run != null ? Run.termReports.LastOrDefault(t => t.term == Run.term) : null);
        List<HistoryEntry> TermHistory => (RO?.run?.history ?? Run?.history ?? new List<HistoryEntry>()).Where(h => h.term == Report?.term).OrderBy(h => h.seq).ToList();

        void SummaryRow(string key, string label, string value, float[] widths)
        {
            var row = StaticRow(body, key, new[] { label, value }, widths);
            UIKit.LE(row, 44, 44);
        }

        public override string Heading => "학기 결과";
        public override string NavLockReason => Live ? "학기 결산을 마치면 진행 메뉴가 열립니다." : null;
        public override Stats? HeaderOverride => RO?.run != null ? RunView.FinalStats(RO.run) : (Stats?)null;
        public override string TermOverride => Report != null && !Live ? $"{Report.year}학년 {Report.semester}학기 결과 (열람)" : null;

        public override void BuildBody()
        {
            var t = Report;
            if (t == null) { UIKit.EmptyState(body, "표시할 학기 결과가 없습니다.", "메인으로", () => Flow.ResumeRun()); return; }
            Para($"{t.year}학년 {t.semester}학기 결과", 34, UIKit.TitleC, true);
            if (!Live) Sub("읽기 전용 열람입니다.");
            var w = new float[] { -1, -1 };
            UIKit.DataRow(body, "hdr", new[] { "항목", "값" }, w, null, false, true);
            SummaryRow("gpa", "학기 평균 학점", Rules.Gpa(t.avgGpa) + $" / 4.5 ({t.weeks}주 평균)", w);
            SummaryRow("hp", "종료 체력", t.endHp.ToString(), w);
            SummaryRow("st", "종료 스트레스", t.endStress.ToString(), w);
            SummaryRow("money", "종료 자금", Rules.Won(t.endMoney), w);
            SummaryRow("career", "종료 진로역량", (TermHistory.LastOrDefault()?.after.career ?? 0).ToString(), w);
            Gap(8);
            UIKit.Label(body, "분야별 완료 건수");
            var cw = Enumerable.Repeat(-1f, t.categoryNames.Count).ToArray();
            UIKit.DataRow(body, "chdr", t.categoryNames.ToArray(), cw, null, false, true);
            StaticRow(body, "ccount", t.categoryCounts.Select(c => c + "건").ToArray(), cw);
            var history = TermHistory;
            int activities = history.Count(h => h.kind == EntryKind.Activity);
            int rewards = history.Count(h => h.kind == EntryKind.QuestReward);
            int portfolio = history.Count(h => !(h.kind == EntryKind.Activity && h.activity == Activity.Rest));
            Sub($"활동 {activities}회 · 퀘스트 완료 {rewards}건 · 포트폴리오 {portfolio}건");
        }

        public override void BuildFooter()
        {
            var t = Report; if (t == null) return;
            FooterReason("");
            if (!Live) { FooterButton("닫기", () => Flow.GoBack(ScreenId.ResultsIndex)); return; }
            FooterButton("포트폴리오", () => Flow.Show(ScreenId.Portfolio), false);
            FooterButton("저장 후 종료", SaveAndQuit, false);
            if (Store.IsLastTerm) FooterButton("졸업 엔딩", Graduate);
            else FooterButton("다음 학기", NextTerm);
        }

        void NextTerm() => Flow.Handle(Store.NextTerm(), NextTerm, () => { Flow.ClearBack(); Flow.Show(ScreenId.Week, null, false); });

        void SaveAndQuit() => Flow.Handle(Store.SaveCurrent(), SaveAndQuit, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });

        void Graduate()
        {
            CompletedRun done = null;
            var res = Store.Graduate(out done);
            Flow.Handle(res, Graduate, () => { Flow.ClearBack(); Flow.Show(ScreenId.Ending, done, false); });
        }

        public override void BuildContext()
        {
            var t = Report; if (t == null) return;
            CtxHeading("목표 달성 여부");
            CtxLine($"{Rules.GoalName(t.goal)} 목표: {(t.goalMet ? UIKit.ColorTag("달성", UIKit.Good) : UIKit.ColorTag("미달성", UIKit.Bad))}");
            CtxGap();
            CtxHeading("근거 수치");
            CtxLine(t.goalBasis);
            CtxMuted("기준: " + Rules.GoalRule(t.goal));
            CtxGap();
            CtxHeading("이번 학기 활동 정산");
            foreach (Activity activity in System.Enum.GetValues(typeof(Activity)))
                CtxLine($"{Rules.ActivityName(activity)} {TermHistory.Count(h => h.kind == EntryKind.Activity && h.activity == activity)}회");
            if (Live && Run != null)
            {
                CtxGap();
                CtxMuted(Store.IsLastTerm ? "마지막 학기입니다. 졸업 엔딩으로 진행합니다." : $"다음: {Rules.TermLabel(Run.term + 1)} 1주차");
            }
        }

        public override bool OnBack()
        {
            if (Live) return true;
            Flow.GoBack(ScreenId.ResultsIndex); return true;
        }
    }

    // ───────────── 16 Ending ─────────────
}
