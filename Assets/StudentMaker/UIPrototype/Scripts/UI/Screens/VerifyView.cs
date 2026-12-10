using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class VerifyView : ScreenView
    {
        public override string Heading => "출처·기한 검증 (관리자)";
        bool checkedSource;
        QuestCatalog.ImportRow Row => Payload as QuestCatalog.ImportRow;
        public override void OnShown() { checkedSource = false; Rebuild(); }   // 본문(체크박스)까지 다시 그려 이전 행의 체크 상태가 남지 않게 한다

        public override void BuildBody()
        {
            var r = Row;
            if (r == null) { UIKit.EmptyState(body, "검증할 행이 없습니다.", "데이터 검토로", () => Flow.Show(ScreenId.Review)); return; }
            var q = r.def;
            Para(q.title, 34, UIKit.TitleC, true);
            var w = new float[] { 200, -1 };
            StaticRow(body, "url", new[] { "원문 URL", q.sourceUrl }, w);
            StaticRow(body, "period", new[] { "기간", $"~ {q.deadline} (한국 날짜 기준 당일까지)" }, w);
            StaticRow(body, "aud", new[] { "대상", q.audience }, w);
            StaticRow(body, "goal", new[] { "게임 목표", QuestUI.Goal(q) + " · 분류 " + q.category }, w);
            var row = UIKit.Row(body, "Actions");
            var open = UIKit.ActionButton(row, "원문 열기", () => Application.OpenURL(q.sourceUrl), false, Rules.IsOpenableUrl(q));
            if (!Rules.IsOpenableUrl(q)) UIKit.Text(row, q.sample ? "시연용 가상 자료라 열 수 없습니다." : "HTTPS 절대 주소만 열 수 있습니다.", UIKit.SubSize, UIKit.Muted);
            UIKit.ChoiceRow(body, null, "check", "원문과 대조해 확인했습니다", "기간·대상·목표가 원문과 일치하는지 확인했습니다.", checkedSource, on => { checkedSource = on; RefreshSide(); });
        }

        public override void BuildFooter()
        {
            var r = Row; if (r == null) return;
            string reason = !r.Valid ? "검증 실패 행입니다." : r.approved ? "이미 승인했습니다." : !checkedSource ? "대조 확인을 체크해야 승인할 수 있습니다." : "";
            FooterReason(reason);
            FooterButton("취소", () => Flow.Show(ScreenId.Review, null, false), false);
            FooterButton("게임 반영 승인", Approve, true, reason == "");
        }

        void Approve()
        {
            var r = Row;
            Flow.Handle(Store.Approve(r.def), Approve, () =>
            {
                r.approved = true;
                Flow.ShowToast($"{r.def.id} 승인 완료. 퀘스트 목록에서 확인할 수 있습니다.");
                Flow.Show(ScreenId.Review, null, false);
            });
        }

        public override void BuildContext()
        {
            var r = Row; if (r == null) return;
            CtxHeading("검증 결과");
            CtxLine(r.Valid ? "필수 필드·형식·기한·주소 통과" : string.Join(", ", r.errors));
            CtxGap();
            CtxHeading("승인 가능 여부");
            CtxLine(r.Valid && !r.approved && checkedSource ? "승인 가능" : "승인 불가");
            if (r.def.sample) CtxMuted("시연용 레코드(sample)로 표시되며 공식 공지로 표시되지 않습니다.");
        }

        public override bool OnBack() { Flow.Show(ScreenId.Review, null, false); return true; }
    }

    // ───────────── 14 LinkedQuest ─────────────
}
