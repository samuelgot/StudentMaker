using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class TutorialView : ScreenView
    {
        public override string Heading => "첫 주 안내";
        public override string NavLockReason => "튜토리얼을 마치면 진행 메뉴가 열립니다.";

        static readonly (string title, string text)[] Cards =
        {
            ("활동 선택", "매주 메인 화면에서 공부·아르바이트·휴식 중 하나를 고르고 ‘선택하기’로 확정합니다. 확정 전에는 오른쪽에 예상 변화만 표시됩니다."),
            ("수치 변화", "학점·체력·스트레스·돈이 변합니다. 스트레스 상승은 불리한 변화입니다. 체력이 부족하면 일부 활동을 할 수 없습니다."),
            ("퀘스트", "퀘스트 메뉴의 학생지원 활동을 수락하면, 목표 활동을 할 때마다 진행이 쌓입니다. 완료하면 포트폴리오 기록이 남습니다."),
            ("학기 결과", "학기 마지막 주가 끝나면 학기 결과가 표시되고, 마지막 학기 뒤에는 졸업 엔딩을 확인합니다."),
        };

        int Step => Run != null ? Mathf.Clamp(Run.tutorialStep, 0, Cards.Length - 1) : 0;

        public override void BuildBody()
        {
            var c = Cards[Step];
            var card = UIKit.Card(body, "Card", 32, 16);
            UIKit.Text(card, $"{Step + 1} / {Cards.Length}", UIKit.SubSize, UIKit.Selected, true);
            UIKit.Text(card, c.title, 36, UIKit.TitleC, true);
            UIKit.Text(card, c.text, UIKit.BodySize, UIKit.BodyC);
            var dots = UIKit.Row(body, "Dots", 8);
            for (int i = 0; i < Cards.Length; i++) UIKit.Text(dots, i == Step ? "●" : "○", UIKit.BodySize, i == Step ? UIKit.Selected : UIKit.Muted);
            Sub("튜토리얼은 시간(주차)을 소비하지 않습니다.");
        }

        public override void BuildFooter()
        {
            FooterReason("");
            FooterButton("건너뛰기", Finish, false);
            FooterButton("이전", () => Go(-1), false, Step > 0);
            if (Step < Cards.Length - 1) FooterButton("다음", () => Go(1));
            else FooterButton("시작하기", Finish);
        }

        void Go(int d)
        {
            int s = Mathf.Clamp(Step + d, 0, Cards.Length - 1);
            Flow.Handle(Store.SetTutorialStep(s), () => Go(d), Rebuild);
        }

        void Finish() => Flow.Handle(Store.FinishTutorial(), Finish, () => { Flow.ClearBack(); Flow.Show(ScreenId.Week, null, false); });

        public override void BuildContext()
        {
            CtxHeading($"현재 단계 {Step + 1}/{Cards.Length}");
            CtxLine(Cards[Step].title);
            if (Run != null) CtxMuted($"{Rules.TermLabel(Run.term)} {Run.week}주차 시작 전");
        }

        public override bool OnBack() { if (Step > 0) Go(-1); return true; }
    }

    // ───────────── 04 Week ─────────────
}
