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
    public class QuestsView : ScreenView
    {
        public override string Heading => "학생지원 활동";
        static readonly string[] Filters = { "전체", "학사", "장학", "비교과", "취업", "창업" };
        string filter = "전체";
        string selectedId;

        List<QuestDef> Visible() => Store.Catalog.All().Where(q => filter == "전체" || q.category == filter).ToList();

        public override void BuildBody()
        {
            var tabs = UIKit.Row(body, "Tabs", 8);
            foreach (var f in Filters)
            {
                var cap = f;
                var b = UIKit.ActionButton(tabs, f, () => { filter = cap; selectedId = null; Rebuild(); }, filter == f, true, "Tab_" + f);
                UIKit.LE(b, 56, 56, 110, 110);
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
    public class ScholarshipView : ScreenView
    {
        public override string Heading => "장학금";
        int choice = -1;
        QuestDef Q => Payload as QuestDef ?? Store.Catalog.Find(QuestCatalog.SampleScholarshipId);
        public override void OnShown() { choice = -1; RefreshSide(); }

        public override void BuildBody()
        {
            var q = Q;
            Para(q.title, 34, UIKit.TitleC, true);
            QuestUI.Details(body, q);
            Para(q.description, UIKit.SubSize, UIKit.Muted);
            UIKit.Label(body, "어떻게 할까요?");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            UIKit.ChoiceRow(body, g, "A", "A  신청서 준비", "퀘스트를 수락하고 공부 목표를 진행 중으로 등록합니다.", choice == 0, on => { choice = on ? 0 : (choice == 0 ? -1 : choice); RefreshSide(); });
            UIKit.ChoiceRow(body, g, "B", "B  다음 기회에", "상태를 유지하고 목록으로 돌아갑니다.", choice == 1, on => { choice = on ? 1 : (choice == 1 ? -1 : choice); RefreshSide(); });
        }

        public override void BuildFooter()
        {
            var block = Store.AcceptBlockReason(Q);
            if (choice == 0)
            {
                FooterReason(block ?? "");
                FooterButton("퀘스트 수락", Accept, true, block == null);
            }
            else if (choice == 1) { FooterReason(""); FooterButton("돌아가기", () => Flow.Show(ScreenId.Quests, null, false)); }
            else { FooterReason("A 또는 B를 선택하세요."); FooterButton("퀘스트 수락", null, true, false); }
        }

        void Accept() => Flow.Handle(Store.AcceptQuest(Q), Accept, () => { Flow.ShowToast("퀘스트를 수락했습니다: " + Q.title); Flow.Show(ScreenId.Quests, null, false); });

        public override void BuildContext()
        {
            QuestUI.SourceInfo(this, Ctx, Q);
            CtxGap();
            CtxHeading("조건");
            CtxLine($"{Q.audience} · 목표 {QuestUI.Goal(Q)}");
            CtxGap();
            CtxHeading("게임 보상");
            CtxLine("완료 시 활동 기록 1건 [장학] 태그");
            CtxMuted("실제 신청은 공식 페이지에서 진행합니다.");
            CtxMuted("상태: " + QuestUI.Status(Store, Q));
        }

        public override bool OnBack() { Flow.Show(ScreenId.Quests, null, false); return true; }
    }

    // ───────────── 09 Career ─────────────
    public class CareerView : ScreenView
    {
        public override string Heading => "진로 특강";
        int choice = -1;
        QuestDef Q => Payload as QuestDef ?? Store.Catalog.Find(QuestCatalog.SampleCareerId);
        public override void OnShown() { choice = -1; RefreshSide(); }

        string Block()
        {
            var b = Store.CommitBlockReason();
            if (b != null) return b;
            if (Run.stats.hp < Rules.CareerTalkMinHp) return $"체력이 {Rules.CareerTalkMinHp} 미만(현재 {Run.stats.hp})이라 참여할 수 없습니다. 먼저 휴식하세요.";
            var p = Store.Progress(Q.id);
            if (p != null && p.status == QuestStatus.Completed) return "이미 참여를 완료한 특강입니다.";
            if (p == null && Rules.IsExpired(Q)) return "신청 기한이 지났습니다.";
            return null;
        }

        public override void BuildBody()
        {
            var q = Q;
            Para(q.title, 34, UIKit.TitleC, true);
            QuestUI.Details(body, q);
            Para(q.description, UIKit.SubSize, UIKit.Muted);
            UIKit.Label(body, "참여할까요?");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            UIKit.ChoiceRow(body, g, "A", "A  참여한다", "이번 주 활동을 특강으로 확정합니다. 체력 -5 · 진로 +1", choice == 0, on => { choice = on ? 0 : (choice == 0 ? -1 : choice); RefreshSide(); });
            UIKit.ChoiceRow(body, g, "B", "B  다른 일정이 있다", "목록으로 돌아갑니다.", choice == 1, on => { choice = on ? 1 : (choice == 1 ? -1 : choice); RefreshSide(); });
        }

        public override void BuildFooter()
        {
            var block = Run == null ? "진행 중인 회차가 없습니다." : Block();
            if (choice == 0) { FooterReason(block ?? ""); FooterButton("참여하기", Join, true, block == null); }
            else if (choice == 1) { FooterReason(""); FooterButton("돌아가기", () => Flow.Show(ScreenId.Quests, null, false)); }
            else { FooterReason(block ?? "A 또는 B를 선택하세요."); FooterButton("참여하기", null, true, false); }
        }

        void Join() => Flow.Handle(Store.CommitActivity(Activity.Career, Q), Join, () => Flow.Show(ScreenId.Outcome, null, false));

        public override void BuildContext()
        {
            CtxHeading("취업·진로");
            CtxLine("소요 2시간 (설명용)");
            CtxLine("체력 -5 · 진로 +1 · 참여 즉시 완료");
            CtxGap();
            QuestUI.SourceInfo(this, Ctx, Q);
            if (Run != null) { CtxGap(); CtxMuted($"현재 체력 {Run.stats.hp} · 진로역량 {Run.stats.career}"); }
        }

        public override bool OnBack() { Flow.Show(ScreenId.Quests, null, false); return true; }
    }

    // ───────────── 10 Contest ─────────────
    public class ContestView : ScreenView
    {
        public override string Heading => "공모전·창업";
        int choice = -1;
        QuestDef Q => Payload as QuestDef ?? Store.Catalog.Find(QuestCatalog.SampleContestId);
        static readonly string[] Forms = { "팀", "개인" };
        public override void OnShown() { choice = -1; RefreshSide(); }

        public override void BuildBody()
        {
            var q = Q;
            Para(q.title, 34, UIKit.TitleC, true);
            QuestUI.Details(body, q);
            Para(q.description, UIKit.SubSize, UIKit.Muted);
            UIKit.Label(body, "참가 형태");
            var g = body.gameObject.GetComponent<ToggleGroup>() ?? body.gameObject.AddComponent<ToggleGroup>();
            g.allowSwitchOff = true;
            string[] titles = { "A  팀으로 도전", "B  개인으로 제출", "C  참여하지 않음" };
            string[] descs = { "팀원과 함께 준비합니다. 공부 3회 목표 등록.", "혼자 준비해 제출합니다. 공부 3회 목표 등록.", "목록으로 돌아갑니다." };
            for (int i = 0; i < 3; i++)
            {
                int c = i;
                UIKit.ChoiceRow(body, g, "opt" + i, titles[i], descs[i], choice == i, on => { choice = on ? c : (choice == c ? -1 : choice); RefreshSide(); });
            }
        }

        public override void BuildFooter()
        {
            var block = Store.AcceptBlockReason(Q);
            if (choice == 0 || choice == 1) { FooterReason(block ?? ""); FooterButton("도전하기", Accept, true, block == null); }
            else if (choice == 2) { FooterReason(""); FooterButton("돌아가기", () => Flow.Show(ScreenId.Quests, null, false)); }
            else { FooterReason("참가 형태를 선택하세요."); FooterButton("도전하기", null, true, false); }
        }

        void Accept()
        {
            string form = Forms[choice];
            Flow.Handle(Store.AcceptQuest(Q, form), Accept, () => { Flow.ShowToast($"공모전 {form} 참가를 등록했습니다."); Flow.Show(ScreenId.Quests, null, false); });
        }

        public override void BuildContext()
        {
            CtxHeading("준비 기간");
            CtxLine($"목표 {QuestUI.Goal(Q)} (학기를 넘어도 유지)");
            var p = Store.Progress(Q.id);
            CtxLine(p == null ? "진행 주 수: 시작 전" : $"진행 {p.count}/{p.goalCount}회 · {Rules.TermLabel(p.acceptedTerm)} {p.acceptedWeek}주차 수락");
            CtxGap();
            CtxHeading("이력에 표시될 참가 형태");
            CtxLine(choice == 0 ? "팀" : choice == 1 ? "개인" : p?.form ?? "미선택");
            CtxGap();
            QuestUI.SourceInfo(this, Ctx, Q);
        }

        public override bool OnBack() { Flow.Show(ScreenId.Quests, null, false); return true; }
    }

    // ───────────── 11 Import (관리자) ─────────────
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
            UIKit.ChoiceRow(body, g, "m1", "로컬 파일", "TXT(탭 구분)·CSV·JSON(UTF-8, BOM 허용). 경로 입력 또는 내용 붙여넣기", mode == 1, on => { if (on) { mode = 1; Rebuild(); } });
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
            if (b.batchError != null) { lastError = b.batchError; Flow.ShowToast("배치 거부: " + b.batchError); }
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
    public class VerifyView : ScreenView
    {
        public override string Heading => "출처·기한 검증 (관리자)";
        bool checkedSource;
        QuestCatalog.ImportRow Row => Payload as QuestCatalog.ImportRow;
        public override void OnShown() { checkedSource = false; RefreshSide(); }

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
