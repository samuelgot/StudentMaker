using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class CollectionView : ScreenView
    {
        public override string Heading => "엔딩 도감";
        readonly List<string> picks = new List<string>();

        public override void BuildBody()
        {
            var unlocked = Store.UnlockedEndings();
            var grid = UIKit.Rect("Endings", body);
            var gl = grid.gameObject.AddComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(330, 120); gl.spacing = new Vector2(12, 12); gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 3;
            foreach (var e in Rules.Endings.OrderBy(x => x.id))
            {
                bool on = unlocked.Contains(e.id);
                var cell = UIKit.Framed(grid, "Ending_" + e.id, on ? UIKit.SoftBlue : UIKit.Bg, on ? UIKit.Selected : UIKit.BorderC, out _, out _, on ? 3 : 2);
                UIKit.VStack(cell, 4, 14);
                UIKit.Text(cell, $"{e.id:00} · {(on ? "해금" : "미해금")}", UIKit.SubSize, on ? UIKit.Selected : UIKit.Muted, true);
                UIKit.Text(cell, on ? e.name : "???", UIKit.BodySize, on ? UIKit.TitleC : UIKit.Muted, true);
                UIKit.Text(cell, on ? e.condition : "조건 비공개", UIKit.SubSize - 4, UIKit.Muted);
            }
            int rows = Mathf.CeilToInt(Rules.Endings.Length / 3f);
            UIKit.LE(grid, rows * 132, rows * 132);

            Gap(8);
            UIKit.Label(body, "완료 회차 비교 (같은 모드 2개 선택)");
            var done = Store.Root.completed;
            if (done.Count == 0) { UIKit.EmptyState(body, "완료한 회차가 없습니다. 졸업하면 이곳에 기록됩니다."); return; }
            picks.RemoveAll(id => done.All(c => c.runId != id));
            foreach (var c in done)
            {
                var cap = c.runId;
                bool sel = picks.Contains(c.runId);
                UIKit.ChoiceRow(body, null, "run_" + c.runId, RunView.Label(c), $"목표 {Rules.GoalName(c.goal)} · 최종 학점 {Rules.Gpa(c.finalGpa10)} · {Rules.Won(c.money)} · 활동 {c.activityCount}회 · {c.completedAt}", sel, on =>
                {
                    if (on && !picks.Contains(cap)) { picks.Add(cap); if (picks.Count > 2) picks.RemoveAt(0); }
                    else if (!on) picks.Remove(cap);
                    Rebuild();
                });
            }
            var reason = CompareReason(out var a, out var b);
            if (reason != null) Para(reason, UIKit.SubSize, UIKit.Muted);
            else
            {
                var w = new float[] { -1, -1.4f, -1.4f };
                UIKit.DataRow(body, "cmp_h", new[] { "비교", a.name, b.name }, w, null, false, true);
                StaticRow(body, "cmp_gpa", new[] { "최종 학점", Rules.Gpa(a.finalGpa10), Rules.Gpa(b.finalGpa10) }, w);
                StaticRow(body, "cmp_money", new[] { "자금", Rules.Won(a.money), Rules.Won(b.money) }, w);
                StaticRow(body, "cmp_act", new[] { "활동 수", a.activityCount + "회", b.activityCount + "회" }, w);
                StaticRow(body, "cmp_end", new[] { "엔딩", Rules.Ending(a.endingId).name, Rules.Ending(b.endingId).name }, w);
            }
        }

        string CompareReason(out CompletedRun a, out CompletedRun b)
        {
            a = b = null;
            var done = Store.Root.completed;
            if (done.Count < 2) return "비교하려면 완료 회차가 2개 이상 필요합니다. 지금은 도감만 이용할 수 있습니다.";
            if (picks.Count < 2) return "비교할 회차 2개를 선택하세요.";
            a = done.First(c => c.runId == picks[0]); b = done.First(c => c.runId == picks[1]);
            if (a.mode != b.mode) return "모드가 다른 회차끼리는 비교할 수 없습니다. 같은 모드의 회차를 선택하세요.";
            return null;
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("타이틀로", () => { Flow.ClearBack(); Flow.Show(ScreenId.Title, null, false); }, false);
            FooterButton("다시 플레이", () => Flow.Show(ScreenId.Replay));
        }

        public override void BuildContext()
        {
            CtxHeading($"해금 {Store.UnlockedEndings().Count}/6");
            CtxGap();
            CtxHeading("완료 회차");
            if (Store.Root.completed.Count == 0) CtxMuted("없음");
            foreach (var c in Store.Root.completed) CtxLine($"· {c.name}: 목표 {Rules.GoalName(c.goal)} · {Rules.ModeName(c.mode)}");
        }

        public override bool OnBack() { if (Flow.CanGoBack) Flow.GoBack(); else Flow.Show(ScreenId.Title, null, false); return true; }
    }

    // ───────────── 21 Replay ─────────────
}
