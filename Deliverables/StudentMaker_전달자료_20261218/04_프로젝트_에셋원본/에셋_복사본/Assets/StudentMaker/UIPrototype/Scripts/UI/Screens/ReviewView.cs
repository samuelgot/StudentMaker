using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ReviewView : ScreenView
    {
        public override string Heading => "데이터 검토 (관리자)";
        int selectedRow = -1;

        public override void BuildBody()
        {
            var s = Flow.Staging;
            if (s == null || s.rows.Count == 0) { UIKit.EmptyState(body, "검토할 목록이 없습니다.", "공지 수집으로", () => Flow.Show(ScreenId.Import)); return; }
            var w = new float[] { 90, -2f, 80, -1.1f, 140, -1.2f, -1.4f };
            UIKit.DataRow(body, "hdr", new[] { "ID", "제목", "분류", "대상", "기한", "출처", "상태" }, w, null, false, true);
            foreach (var r in s.rows)
            {
                var cap = r.rowNumber;
                string status = r.approved ? UIKit.ColorTag("승인됨", UIKit.Good) : r.Valid ? "검토 대기" : UIKit.ColorTag($"{r.rowNumber}행 오류: " + string.Join(", ", r.errors), UIKit.Bad);
                UIKit.DataRow(body, "r" + r.rowNumber, new[] { r.def.id, r.def.title, r.def.category, r.def.audience, r.def.deadline, r.def.sourceName, status }, w,
                    () => { selectedRow = cap; Rebuild(); }, selectedRow == r.rowNumber);
            }
        }

        QuestCatalog.ImportRow Sel => Flow.Staging?.rows.FirstOrDefault(r => r.rowNumber == selectedRow);

        public override void BuildFooter()
        {
            var r = Sel;
            string reason = r == null ? "행을 선택하세요." : r.approved ? "이미 승인한 행입니다." : !r.Valid ? "오류 행은 검증할 수 없습니다: " + string.Join(", ", r.errors) : "";
            FooterReason(reason);
            FooterButton("뒤로", () => Flow.Show(ScreenId.Import, null, false), false);
            FooterButton("검증하기", () => Flow.Show(ScreenId.Verify, r), true, r != null && r.Valid && !r.approved);
        }

        public override void BuildContext()
        {
            var s = Flow.Staging; if (s == null) return;
            CtxHeading("필수 필드 누락");
            var miss = s.rows.Where(r => r.errors.Any(e => e.EndsWith("누락"))).ToList();
            CtxLine(miss.Count == 0 ? "없음" : string.Join(", ", miss.Select(r => r.rowNumber + "행")));
            CtxHeading("중복 ID");
            var dup = s.rows.Where(r => r.errors.Any(e => e.StartsWith("중복 ID"))).ToList();
            CtxLine(dup.Count == 0 ? "없음" : string.Join(", ", dup.Select(r => $"{r.rowNumber}행({r.def.id})")));
            CtxHeading("오류 행 번호");
            var err = s.rows.Where(r => !r.Valid).ToList();
            CtxLine(err.Count == 0 ? "없음" : string.Join(", ", err.Select(r => r.rowNumber + "행")));
            foreach (var r in err) CtxMuted($"{r.rowNumber}행: {string.Join(", ", r.errors)}");
        }

        public override bool OnBack() { Flow.Show(ScreenId.Import, null, false); return true; }
    }

    // ───────────── 13 Verify ─────────────
}
