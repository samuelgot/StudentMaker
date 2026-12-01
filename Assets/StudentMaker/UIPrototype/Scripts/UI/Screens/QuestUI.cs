using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public static class QuestUI
    {
        public static string Status(RunStore store, QuestDef q)
        {
            var p = store.Progress(q.id);
            if (p != null && p.status == QuestStatus.Completed) return "완료" + (string.IsNullOrEmpty(p.form) ? "" : $" ({p.form})");
            if (p != null && p.status == QuestStatus.Failed) return "실패 (기한 경과)";
            if (p != null && p.status == QuestStatus.Active) return $"진행 중 {p.count}/{p.goalCount}";
            if (Rules.IsExpired(q)) return "만료";
            return "모집 중";
        }

        public static ScreenId Route(QuestDef q) => q.kind switch
        {
            QuestKind.Scholarship => ScreenId.Scholarship,
            QuestKind.CareerTalk => ScreenId.Career,
            QuestKind.Contest => ScreenId.Contest,
            _ => ScreenId.LinkedQuest
        };

        public static void SourceInfo(ScreenView v, Transform ctx, QuestDef q)
        {
            UIKit.Text(ctx, "출처", UIKit.BodySize, UIKit.TitleC, true);
            UIKit.Text(ctx, q.sourceName, UIKit.SubSize, UIKit.BodyC);
            UIKit.Text(ctx, q.sourceUrl, UIKit.SubSize - 2, UIKit.Muted);
            if (q.sample) UIKit.Text(ctx, "[가상 자료] 시연용 예시이며 공식 공지가 아닙니다. 링크 열기는 비활성입니다.", UIKit.SubSize, UIKit.Bad, true);
            else UIKit.Text(ctx, "공식 출처를 관리자가 원문과 대조해 승인했습니다." + (string.IsNullOrEmpty(q.approvedDate) ? "" : $" (승인일 {q.approvedDate})"), UIKit.SubSize, UIKit.Muted);
        }

        public static string Goal(QuestDef q) => Rules.TryParseActivity(q.goalActivity, out var a) ? $"{Rules.ActivityName(a)} {q.goalCount}회" : "목표 오류";

        public static void Details(Transform body, QuestDef q)
        {
            var w = new float[] { 200, -1 };
            void R(string k, string v)
            {
                var row = UIKit.DataRow(body, "f_" + k, new[] { k, v }, w, null, false);
                row.interactable = false; var cb = row.colors; cb.disabledColor = Color.white; row.colors = cb;
                row.navigation = new Navigation { mode = Navigation.Mode.None };
            }
            R("분류", q.category);
            R("대상", q.audience);
            R("기한", q.deadline + (Rules.IsExpired(q) ? "  (만료)" : ""));
            R("목표", Goal(q));
        }
    }

    // ───────────── 07 Quests ─────────────
}
