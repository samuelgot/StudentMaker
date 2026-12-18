using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ImportView : ScreenView
    {
        public override string Heading => "공지 수집 관리 (관리자)";
        int mode;          // 0 내장 샘플, 1 로컬 파일
        string path = "", paste = "", lastError;

        public override void BuildBody()
        {
            if (!GameFlow.AdminEnabled) { UIKit.EmptyState(body, "개발 빌드 또는 관리자 옵션(-admin)에서만 사용할 수 있습니다."); return; }
            Sub("외부 수집기가 내보낸 파일을 사람이 검토하는 흐름입니다. ‘읽기’는 임시 목록만 만들고, 승인 전에는 플레이어 목록에 노출하지 않습니다.");
            UIKit.Label(body, "입력 방식");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = false;
            UIKit.ChoiceRow(body, g, "m0", "내장 샘플", "시연용 가상 공지 6행 (오류 예시 포함)", mode == 0, on => { if (on) { mode = 0; Rebuild(); } });
            UIKit.ChoiceRow(body, g, "m1", "로컬 파일", "TXT(탭 구분)·CSV·JSON(UTF-8, BOM 허용)·XLSX(첫 시트). 경로 입력 또는 내용 붙여넣기", mode == 1, on => { if (on) { mode = 1; Rebuild(); } });
            if (mode == 1)
            {
                UIKit.Label(body, "파일 경로");
                var pf = UIKit.Input(body, "PathField", path, @"예: C:\data\notices.csv", 400);
                pf.onValueChanged.AddListener(v => path = v);
                UIKit.Label(body, "또는 내용 붙여넣기 (경로가 비어 있을 때 사용)");
                var tf = UIKit.Input(body, "PasteField", paste, "id,title,category,...", 20000, true, 200);
                tf.onValueChanged.AddListener(v => paste = v);
            }
            if (!string.IsNullOrEmpty(lastError)) Para("읽기 실패: " + lastError + " (현재 목록 유지)", UIKit.SubSize, UIKit.Bad, true);
            var s = Flow.Staging;
            if (s != null)
            {
                Gap(8);
                UIKit.Label(body, "수집 결과 (임시 목록)");
                Para($"{s.sourceType} · {s.format} · 전체 {s.rows.Count}행 · 정상 {s.rows.Count(r => r.Valid)} · 오류 {s.ErrorCount} · 승인 {s.rows.Count(r => r.approved)}", UIKit.SubSize);
            }
        }

        public override void BuildFooter()
        {
            if (!GameFlow.AdminEnabled) return;
            FooterReason("");
            FooterButton("읽기", Read, false);
            FooterButton("검토", () => Flow.Show(ScreenId.Review), true, Flow.Staging != null && Flow.Staging.rows.Count > 0);
        }

        void Read()
        {
            QuestCatalog.ImportBatch b;
            if (mode == 0) b = QuestCatalog.ReadText(QuestCatalog.BuiltInImportSample, "내장 샘플", Store.Root.approvedCatalog, true);
            else if (!string.IsNullOrWhiteSpace(path)) b = QuestCatalog.ReadFile(path, Store.Root.approvedCatalog);
            else b = QuestCatalog.ReadText(paste, "붙여넣기", Store.Root.approvedCatalog, false);
            if (b.batchError != null) { lastError = b.batchError; Flow.Staging = null; Flow.ShowToast("배치 거부: " + b.batchError); }   // 실패한 읽기는 이전 목록을 지운다
            else { lastError = null; Flow.Staging = b; Flow.ShowToast($"{b.rows.Count}행을 읽었습니다. 검토하세요."); }
            Rebuild();
        }

        public override void BuildContext()
        {
            var s = Flow.Staging;
            CtxHeading("출처 유형");
            CtxLine(s == null ? "아직 읽지 않음" : $"{s.sourceType} ({s.format})");
            if (s?.sourcePath != null) CtxMuted(s.sourcePath);
            CtxGap();
            CtxHeading("수집 현황");
            CtxLine($"신규 {s?.NewCount ?? 0} · 오류 {s?.ErrorCount ?? 0} · 검토 대기 {s?.PendingCount ?? 0}");
            CtxGap();
            CtxHeading("필수 헤더");
            CtxMuted(string.Join(", ", QuestCatalog.RequiredFields));
            CtxMuted($"승인된 카탈로그 {Store.Root.approvedCatalog.Count}건");
        }
    }

    // ───────────── 12 Review ─────────────
}
