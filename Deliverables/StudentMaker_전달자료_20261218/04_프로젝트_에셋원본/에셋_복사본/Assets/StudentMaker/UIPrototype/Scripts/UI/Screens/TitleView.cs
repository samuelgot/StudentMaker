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
        public override string Heading => "대학생 키우기";
        public override string NavLockReason => "타이틀에서는 진행 메뉴가 잠겨 있습니다.";
        public override bool HideStats => true;

        public override void BuildBody()
        {
            Para("한 주의 선택이 대학생활을 만든다.", 28, UIKit.Muted);
            var top = UIKit.Rect("TitlePrimary", body); UIKit.HStack(top, 12, 0, TextAnchor.MiddleLeft, true); UIKit.LE(top, 88, 88);
            Btn(top, "새 게임", () => Flow.Show(ScreenId.Admission));
            var cont = Btn(top, "이어하기", () => Flow.ResumeRun()); cont.interactable = Store.HasRun;
            Btn(top, "엔딩 도감", () => Flow.Show(ScreenId.Collection));
            var bottom = UIKit.Rect("TitleSecondary", body); UIKit.HStack(bottom, 12, 0, TextAnchor.MiddleLeft, true); UIKit.LE(bottom, 88, 88);
            Btn(bottom, "설정", () => Flow.OpenSettings(UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject?.GetComponent<Selectable>()));
            Btn(bottom, "종료", () => Flow.modal.Confirm("게임 종료", "게임을 종료할까요?", "종료", "취소", Quit));
            if (!Store.HasRun) UIKit.Text(body, "새 게임을 눌러 캠퍼스 생활을 시작하세요.", 24, UIKit.Muted);

        }

        Button Btn(Transform p, string label, UnityEngine.Events.UnityAction a)
        {
            var b = UIKit.ActionButton(p, label, () => Flow.Guard(a), label == "새 게임" || (label == "이어하기" && Store.HasRun));
            UIKit.LE(b, 88, 88, 120, -1, 1);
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
