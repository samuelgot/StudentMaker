using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ReplayView : ScreenView
    {
        public override string Heading => "재도전";
        public override bool HideStats => !Store.HasRun;

        public override void BuildBody()
        {
            Para("다시 도전할까요?", 34, UIKit.TitleC, true);
            Sub("완료한 회차와 엔딩 도감은 새 게임을 시작해도 교체되지 않습니다.");
            var col = UIKit.Rect("Menu", body);
            var v = UIKit.VStack(col, 12); v.childForceExpandWidth = false;
            var a = UIKit.ActionButton(col, "새 게임", () => Flow.Guard(() => Flow.Show(ScreenId.Admission)), true); UIKit.LE(a, 64, 64, 420, 420);
            var b = UIKit.ActionButton(col, "이어하기", () => Flow.Guard(Flow.ResumeRun), false, Store.HasRun); UIKit.LE(b, 64, 64, 420, 420);
            if (!Store.HasRun) UIKit.Text(col, "진행 중인 회차가 없어 이어하기를 사용할 수 없습니다.", UIKit.SubSize, UIKit.Muted);
            var c = UIKit.ActionButton(col, "타이틀로", () => Flow.Guard(() => { Flow.ClearBack(); Flow.Show(ScreenId.Title, null, false); }), false); UIKit.LE(c, 64, 64, 420, 420);
        }

        public override void BuildContext()
        {
            CtxHeading("보존된 기록");
            CtxLine($"해금 엔딩 {Store.UnlockedEndings().Count}/6");
            CtxLine($"완료 회차 {Store.Root.completed.Count}개");
            CtxGap();
            CtxHeading("현재 진행");
            CtxLine(Store.HasRun ? $"{Store.Run.name} · {Rules.TermLabel(Store.Run.term)} {Store.Run.week}주차" : "없음");
        }
    }
}
