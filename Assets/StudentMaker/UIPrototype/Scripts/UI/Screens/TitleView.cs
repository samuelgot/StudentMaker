using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class TitleView : ScreenView
    {
        public override string Heading => "타이틀";
        public override string NavLockReason => "타이틀에서는 진행 메뉴가 잠겨 있습니다.";
        public override bool HideStats => true;

        public override void BuildBody()
        {
            Para("대학생 키우기", 56, UIKit.TitleC, true);
            Para("한 주의 선택이 4년의 대학생활을 만든다.", UIKit.BodySize, UIKit.Muted);
            Gap(16);
            var col = UIKit.Rect("Menu", body);
            UIKit.VStack(col, 12);
            var c = col.GetComponent<VerticalLayoutGroup>(); c.childForceExpandWidth = false; c.childControlWidth = true;
            Btn(col, "새 게임", () => Flow.Show(ScreenId.Admission));
            var cont = Btn(col, "이어하기", () => Flow.ResumeRun());
            cont.interactable = Store.HasRun;
            if (!Store.HasRun) UIKit.Text(col, Store.Root.completed.Count > 0 ? "진행 중인 회차가 없습니다. 완료한 회차는 엔딩 도감에서 볼 수 있습니다." : "저장된 진행이 없어 이어하기를 사용할 수 없습니다.", UIKit.SubSize, UIKit.Muted);
            Btn(col, "엔딩 도감", () => Flow.Show(ScreenId.Collection));
            Btn(col, "설정", () => Flow.OpenSettings(UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject?.GetComponent<Selectable>()));
            Btn(col, "종료", () => Flow.modal.Confirm("게임 종료", "게임을 종료할까요? 진행 상황은 마지막 저장 시점까지 보관됩니다.", "종료", "취소", Quit));
        }

        Button Btn(Transform p, string label, UnityEngine.Events.UnityAction a)
        {
            var b = UIKit.ActionButton(p, label, () => Flow.Guard(a), label == "새 게임" || (label == "이어하기" && Store.HasRun));
            UIKit.LE(b, 64, 64, 420, 420);
            return b;
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public override void BuildContext()
        {
            CtxHeading("게임 소개");
            CtxLine("매주 공부·아르바이트·휴식 중 하나를 골라 학점, 체력, 스트레스, 돈을 관리합니다. 학생지원 활동(퀘스트)을 수행하고 졸업 엔딩을 모아 보세요.");
            CtxGap();
            CtxHeading("저장된 회차");
            var r = Store.Run;
            if (r != null)
            {
                CtxLine($"{r.name} · {r.major} · {Rules.ModeName(r.mode)}");
                CtxLine($"{Rules.TermLabel(r.term)} {r.week}주차 · 목표 {Rules.GoalName(r.goal)}");
                CtxMuted(StatsLine(r.stats));
            }
            else CtxMuted("진행 중인 회차 없음");
            CtxLine($"완료한 회차 {Store.Root.completed.Count}개 · 해금 엔딩 {Store.UnlockedEndings().Count}/6");
        }

        public override bool OnBack() => true;
    }

    // ───────────── 02 Admission ─────────────
}
