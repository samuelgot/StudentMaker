using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class QuestsView : ScreenView
    {
        public override string Heading => "학생지원 활동";
        static readonly string[] Filters = { "전체", "학사", "장학", "비교과", "취업", "창업" };
        string filter = "전체";
        string selectedId;

        List<QuestDef> Visible() => Store.Catalog.All().Where(q => filter == "전체" || q.category == filter).ToList();

        public override void BuildBody()
        {
            var tabs = UIKit.HorizontalTabs(body, "Tabs");
            foreach (var f in Filters)
            {
                var cap = f;
                var b = UIKit.ActionButton(tabs, f, () => { filter = cap; selectedId = null; Rebuild(); }, filter == f, true, "Tab_" + f);
                UIKit.LE(b, 84, 84, 120, 120);
            }
            var list = Visible();
            Store.MarkExposed(list.Select(q => q.id));
            if (list.Count == 0)
            {
                UIKit.EmptyState(body, $"‘{filter}’ 분류의 활동이 없습니다.", "필터 초기화", () => { filter = "전체"; Rebuild(); });
                return;
            }
            var w = new float[] { -2.4f, 170, 190 };
            UIKit.DataRow(body, "hdr", new[] { "제목", "기한", "상태" }, w, null, false, true);
            foreach (var q in list)
            {
                var cap = q.id;
                string title = (q.sample ? "[가상] " : "") + q.title;
                UIKit.DataRow(body, "q_" + q.id, new[] { title, q.deadline, QuestUI.Status(Store, q) }, w,
                    () => { selectedId = cap; Rebuild(); }, selectedId == q.id);
            }
        }

        public override void BuildFooter()
        {
            var q = selectedId != null ? Store.Catalog.Find(selectedId) : null;
            FooterReason(q == null ? "활동을 선택하면 상세를 볼 수 있습니다." : "");
            FooterButton("상세 보기", () => Flow.Show(QuestUI.Route(q), q), true, q != null);
        }

        public override void BuildContext()
        {
            var all = Store.Catalog.All().ToList();
            CtxHeading("분류별 건수");
            CtxLine(string.Join(" · ", Filters.Select(f => $"{f} {(f == "전체" ? all.Count : all.Count(q => q.category == f))}")));
            CtxGap();
            CtxHeading("진행 중");
            CtxLine($"{Run?.quests.Count(q => q.status == QuestStatus.Active) ?? 0}건 · 완료 {Run?.quests.Count(q => q.status == QuestStatus.Completed) ?? 0}건");
            CtxGap();
            CtxHeading("선택한 대상");
            var s = selectedId != null ? Store.Catalog.Find(selectedId) : null;
            if (s == null) CtxMuted("없음");
            else
            {
                CtxLine(s.title);
                CtxMuted($"{s.category} · {s.audience} · 목표 {QuestUI.Goal(s)}");
                CtxMuted("상태: " + QuestUI.Status(Store, s));
            }
        }
    }

    // ───────────── 08 Scholarship ─────────────
}
