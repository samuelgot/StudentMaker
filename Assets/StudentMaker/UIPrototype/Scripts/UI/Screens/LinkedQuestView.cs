using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class LinkedQuestView : ScreenView
    {
        public override string Heading => "연동 퀘스트";
        QuestDef Q => Payload as QuestDef ?? Store.Catalog.Find(QuestCatalog.SampleLinkedId);

        public override void BuildBody()
        {
            var q = Q;
            if (q.sample) Para("[가상 자료] 시연용 예시", UIKit.SubSize, UIKit.Bad, true);
            Para(q.title, 34, UIKit.TitleC, true);
            QuestUI.Details(body, q);
            StaticRow(body, "reward", new[] { "게임 보상", $"활동 기록 1건 [{Rules.TagOfQuest(q)}] · 포트폴리오 {Rules.PortfolioCategoryOfQuest(q)}" }, new float[] { 200, -1 });
            Para(q.description, UIKit.SubSize, UIKit.Muted);
            var row = UIKit.Row(body, "Actions");
            UIKit.ActionButton(row, "공식 링크 열기", () => Application.OpenURL(q.sourceUrl), false, Rules.IsOpenableUrl(q));
            if (!Rules.IsOpenableUrl(q)) UIKit.Text(row, q.sample ? "가상 자료는 링크를 열 수 없습니다." : "HTTPS 주소가 아닙니다.", UIKit.SubSize, UIKit.Muted);
        }

        public override void BuildFooter()
        {
            var block = Store.AcceptBlockReason(Q);
            FooterReason(block ?? "");
            FooterButton("목록으로", () => Flow.Show(ScreenId.Quests, null, false), false);
            FooterButton("퀘스트 수락", Accept, true, block == null);
        }

        void Accept() => Flow.Handle(Store.AcceptQuest(Q), Accept, () => { Flow.ShowToast("퀘스트를 수락했습니다: " + Q.title); Flow.Show(ScreenId.Quests, null, false); });

        public override void BuildContext()
        {
            CtxHeading("출처명");
            CtxLine(Q.sourceName);
            CtxHeading("승인일");
            CtxLine(string.IsNullOrEmpty(Q.approvedDate) ? "-" : Q.approvedDate);
            CtxHeading("수락 가능 여부");
            var b = Store.AcceptBlockReason(Q);
            CtxLine(b == null ? "수락 가능" : "불가: " + b);
            CtxMuted("상태: " + QuestUI.Status(Store, Q));
        }

        public override bool OnBack() { Flow.Show(ScreenId.Quests, null, false); return true; }
    }
}
