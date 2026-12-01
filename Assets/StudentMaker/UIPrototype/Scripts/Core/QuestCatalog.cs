using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace StudentMaker.Core
{
    /// <summary>
    /// 내장 가상 예시(08~10, 승인 샘플) + 관리자 승인 카탈로그. 공지 파일(TXT/CSV/JSON) 읽기와 행 검증.
    /// </summary>
    public class QuestCatalog : MonoBehaviour
    {
        public static readonly string[] RequiredFields =
            { "id", "title", "category", "audience", "deadline", "sourceName", "sourceUrl", "goalActivity", "goalCount" };

        public const string SampleScholarshipId = "S-SCH01";
        public const string SampleCareerId = "S-CAR01";
        public const string SampleContestId = "S-CON01";
        public const string SampleLinkedId = "S-ACA01";

        public static List<QuestDef> BuiltInSamples()
        {
            return new List<QuestDef>
            {
                new QuestDef { id = SampleScholarshipId, title = "성적 우수 장학금 (시연용)", category = "장학", audience = "재학생 · 직전 학기 성적 기준",
                    deadline = "2027-12-31", sourceName = "시연용 가상 대학 학생지원팀", sourceUrl = "https://example.org/scholarship/S-SCH01",
                    goalActivity = "study", goalCount = 1, sample = true, kind = QuestKind.Scholarship, approvedDate = "2026-12-01",
                    description = "신청서를 준비하려면 이번 학기에 공부 활동 1회가 필요합니다. 실제 신청은 공식 페이지에서 진행합니다." },
                new QuestDef { id = SampleCareerId, title = "게임 기획 직무 특강 (시연용)", category = "취업", audience = "전 학년",
                    deadline = "2027-12-31", sourceName = "시연용 가상 대학 진로취업센터", sourceUrl = "https://example.org/career/S-CAR01",
                    goalActivity = "career", goalCount = 1, sample = true, kind = QuestKind.CareerTalk, approvedDate = "2026-12-01",
                    description = "현직자가 들려주는 게임 기획 직무 이야기. 참여 즉시 완료됩니다." },
                new QuestDef { id = SampleContestId, title = "캠퍼스 창업·게임 공모전 (시연용)", category = "창업", audience = "재학생 개인 또는 팀",
                    deadline = "2027-12-31", sourceName = "시연용 가상 대학 창업지원단", sourceUrl = "https://example.org/contest/S-CON01",
                    goalActivity = "study", goalCount = 3, sample = true, kind = QuestKind.Contest, approvedDate = "2026-12-01",
                    description = "아이디어를 다듬어 제출하는 공모전. 공부 활동 3회로 준비를 마칩니다." },
                new QuestDef { id = SampleLinkedId, title = "학사 일정 확인 주간 (시연용)", category = "학사", audience = "신입생",
                    deadline = "2027-12-31", sourceName = "시연용 가상 대학 학사지원팀", sourceUrl = "https://example.org/academic/S-ACA01",
                    goalActivity = "rest", goalCount = 1, sample = true, kind = QuestKind.Linked, approvedDate = "2026-12-01",
                    description = "수강 정정과 학사 일정을 확인하고 한 주를 정돈합니다. 휴식 1회로 완료됩니다." },
            };
        }

        /// <summary>승인 직전 최종 검사(서버 쪽 방어). 통과하면 null, 실패하면 첫 번째 사유.</summary>
        public static string ApprovalError(QuestDef q)
        {
            if (q == null) return "퀘스트 데이터가 없습니다.";
            if (string.IsNullOrWhiteSpace(q.id)) return "id가 비어 있습니다.";
            if (string.IsNullOrWhiteSpace(q.title)) return "title이 비어 있습니다.";
            if (!Rules.QuestCategories.Contains(q.category)) return "분류가 올바르지 않습니다.";
            if (string.IsNullOrWhiteSpace(q.audience) || string.IsNullOrWhiteSpace(q.sourceName) || string.IsNullOrWhiteSpace(q.sourceUrl))
                return "대상·출처명·출처 주소 중 비어 있는 항목이 있습니다.";
            if (!Rules.TryParseActivity(q.goalActivity, out _)) return "goalActivity가 올바르지 않습니다.";
            if (q.goalCount < 1) return "goalCount는 1 이상이어야 합니다.";
            if (!Rules.TryParseDate(q.deadline, out _)) return "deadline 형식이 올바르지 않습니다.";
            if (Rules.IsExpired(q)) return "기한이 지난 공고는 승인할 수 없습니다.";
            if (!(Uri.TryCreate(q.sourceUrl, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps)) return "출처 주소는 절대 HTTPS 주소여야 합니다.";
            return null;
        }

        public static string BuiltInImportSample =>
            "id,title,category,audience,deadline,sourceName,sourceUrl,goalActivity,goalCount\n" +
            "Q101,교내 진로 탐색 주간,취업,재학생,2027-12-31,시연용 가상 대학,https://example.org/events/Q101,study,1\n" +
            "Q102,\"봉사·멘토링, 비교과 프로그램\",비교과,전 학년,2027-06-30,시연용 가상 대학,https://example.org/events/Q102,rest,2\n" +
            "Q103,기한 누락 예시,학사,재학생,,시연용 가상 대학,https://example.org/events/Q103,study,1\n" +
            "Q101,중복 ID 예시,장학,재학생,2027-12-31,시연용 가상 대학,https://example.org/events/Q101b,study,1\n" +
            "Q104,만료된 공지 예시,장학,재학생,2020-01-01,시연용 가상 대학,https://example.org/events/Q104,study,1\n" +
            "Q105,잘못된 주소 예시,창업,재학생,2027-12-31,시연용 가상 대학,http://insecure.example.org/Q105,study,1\n";

        // ───────────── 수집 결과 ─────────────
        [Serializable]
        public class ImportRow
        {
            public int rowNumber;
            public QuestDef def;
            public List<string> errors = new List<string>();
            public bool approved;
            public bool Valid => errors.Count == 0;
        }

        public class ImportBatch
        {
            public string sourceType;     // 내장 샘플 / 로컬 파일 / 붙여넣기
            public string sourcePath;
            public string format;         // TXT / CSV / JSON
            public string batchError;     // 배치 거부 사유 (있으면 rows 비어 있음)
            public List<ImportRow> rows = new List<ImportRow>();
            public int NewCount => rows.Count(r => r.Valid && !r.approved);
            public int ErrorCount => rows.Count(r => !r.Valid);
            public int PendingCount => rows.Count(r => r.Valid && !r.approved);
        }

        [Serializable] public class JsonItems { public List<JsonItem> items; }
        [Serializable] public class JsonItem
        {
            public string id, title, category, audience, deadline, sourceName, sourceUrl, goalActivity;
            public int goalCount; public bool sample;
        }

        public static ImportBatch ReadFile(string path, IEnumerable<QuestDef> approved)
        {
            var b = new ImportBatch { sourceType = "로컬 파일", sourcePath = path };
            string text;
            try
            {
                path = (path ?? "").Trim().Trim('"');
                if (string.IsNullOrEmpty(path)) { b.batchError = "파일 경로를 입력하세요."; return b; }
                if (!File.Exists(path)) { b.batchError = "파일을 찾을 수 없습니다: " + path; return b; }
                if (Path.GetExtension(path).ToLowerInvariant() == ".xlsx") return ReadXlsx(path, b, approved);
                text = File.ReadAllText(path, Encoding.UTF8); // UTF-8 BOM 허용
            }
            catch (Exception e) { b.batchError = "파일 읽기 실패: " + e.Message; return b; }

            string ext = Path.GetExtension(path).ToLowerInvariant();
            string fmt = ext == ".json" ? "JSON" : ext == ".txt" || ext == ".tsv" ? "TXT" : ext == ".csv" ? "CSV" : DetectFormat(text);
            return Parse(text, fmt, b, approved);
        }

        /// <summary>.xlsx 첫 시트를 읽어 TXT/CSV와 같은 표 검증을 거친다. 외부 패키지 없이 XlsxReader로 읽는다.</summary>
        static ImportBatch ReadXlsx(string path, ImportBatch b, IEnumerable<QuestDef> approved)
        {
            b.format = "XLSX";
            List<List<string>> table;
            try { table = XlsxReader.ReadFirstSheet(path); }
            catch (Exception e) { b.batchError = "XLSX 읽기 실패: " + e.Message; return b; }
            return ParseTable(table, "XLSX", b, approved);
        }

        public static ImportBatch ReadText(string text, string sourceType, IEnumerable<QuestDef> approved, bool markSample)
        {
            var b = new ImportBatch { sourceType = sourceType };
            var batch = Parse(text, DetectFormat(text), b, approved);
            if (markSample) foreach (var r in batch.rows) r.def.sample = true;
            return batch;
        }

        public static string DetectFormat(string text)
        {
            var t = (text ?? "").TrimStart('﻿', ' ', '\r', '\n', '\t');
            if (t.StartsWith("{")) return "JSON";
            var first = t.Split('\n')[0];
            return first.Contains('\t') ? "TXT" : "CSV";
        }

        static ImportBatch Parse(string text, string format, ImportBatch b, IEnumerable<QuestDef> approved)
        {
            b.format = format;
            text = (text ?? "").TrimStart('﻿');
            if (string.IsNullOrWhiteSpace(text)) { b.batchError = "내용이 비어 있습니다."; return b; }

            var raw = new List<(int row, Dictionary<string, string> f, bool sample)>();
            if (format == "JSON")
            {
                JsonItems items;
                try { items = JsonUtility.FromJson<JsonItems>(text); }
                catch (Exception e) { b.batchError = "JSON 형식 오류: " + e.Message; return b; }
                if (items == null || items.items == null) { b.batchError = "JSON에 \"items\" 배열이 없습니다."; return b; }
                var missing = RequiredFields.Where(f => !text.Contains("\"" + f + "\"")).ToList();
                if (items.items.Count > 0 && missing.Count > 0) { b.batchError = "필수 필드 누락: " + string.Join(", ", missing); return b; }
                int n = 1;
                foreach (var it in items.items)
                {
                    var d = new Dictionary<string, string>
                    {
                        ["id"] = it.id, ["title"] = it.title, ["category"] = it.category, ["audience"] = it.audience,
                        ["deadline"] = it.deadline, ["sourceName"] = it.sourceName, ["sourceUrl"] = it.sourceUrl,
                        ["goalActivity"] = it.goalActivity, ["goalCount"] = it.goalCount.ToString()
                    };
                    raw.Add((n++, d, it.sample));
                }
            }
            else
            {
                char sep = format == "TXT" ? '\t' : ',';
                List<List<string>> table;
                try { table = SplitDelimited(text, sep); }
                catch (Exception e) { b.batchError = "구문 오류: " + e.Message; return b; }
                return ParseTable(table, format, b, approved);
            }

            if (raw.Count == 0) { b.batchError = "데이터 행이 없습니다 (빈 목록)."; return b; }
            return Validate(raw, b, approved);
        }

        /// <summary>행·열 표(TXT/CSV/XLSX 공통)를 가져오기 행으로 바꿔 검증한다. 첫 행은 헤더.</summary>
        public static ImportBatch ParseTable(List<List<string>> table, string format, ImportBatch b, IEnumerable<QuestDef> approved)
        {
            b.format = format;
            var raw = TableToRaw(table, b);
            if (raw == null) return b;
            return Validate(raw, b, approved);
        }

        static List<(int row, Dictionary<string, string> f, bool sample)> TableToRaw(List<List<string>> table, ImportBatch b)
        {
            table = table.Where(r => r.Any(c => !string.IsNullOrWhiteSpace(c))).ToList();
            if (table.Count == 0) { b.batchError = "헤더가 없습니다."; return null; }
            var header = table[0].Select(h => h.Trim()).ToList();
            var missing = RequiredFields.Where(f => !header.Contains(f)).ToList();
            if (missing.Count > 0) { b.batchError = "헤더 누락: " + string.Join(", ", missing); return null; }
            var raw = new List<(int row, Dictionary<string, string> f, bool sample)>();
            int sampleCol = header.IndexOf("sample");
            for (int i = 1; i < table.Count; i++)
            {
                var d = new Dictionary<string, string>();
                for (int c = 0; c < header.Count; c++) d[header[c]] = c < table[i].Count ? table[i][c] : "";
                bool sample = sampleCol >= 0 && sampleCol < table[i].Count && table[i][sampleCol].Trim().ToLowerInvariant() == "true";
                raw.Add((i + 1, d, sample));
            }
            if (raw.Count == 0) { b.batchError = "데이터 행이 없습니다 (빈 목록)."; return null; }
            return raw;
        }

        static ImportBatch Validate(List<(int row, Dictionary<string, string> f, bool sample)> raw, ImportBatch b, IEnumerable<QuestDef> approved)
        {
            var approvedIds = new HashSet<string>((approved ?? Enumerable.Empty<QuestDef>()).Select(q => q.id));
            approvedIds.UnionWith(BuiltInSamples().Select(q => q.id));
            var seen = new HashSet<string>();
            foreach (var (row, f, sample) in raw)
            {
                var r = new ImportRow { rowNumber = row };
                string Get(string k) => f.TryGetValue(k, out var v) ? (v ?? "").Trim() : "";
                var def = new QuestDef
                {
                    id = Get("id"), title = Get("title"), category = Get("category"), audience = Get("audience"),
                    deadline = Get("deadline"), sourceName = Get("sourceName"), sourceUrl = Get("sourceUrl"),
                    goalActivity = Get("goalActivity").ToLowerInvariant(), sample = sample, kind = QuestKind.Linked
                };
                foreach (var k in RequiredFields) if (string.IsNullOrEmpty(Get(k))) r.errors.Add($"{k} 누락");
                if (!string.IsNullOrEmpty(def.category) && !Rules.QuestCategories.Contains(def.category)) r.errors.Add("분류는 학사/장학/비교과/취업/창업 중 하나");
                if (!string.IsNullOrEmpty(def.goalActivity) && !Rules.TryParseActivity(def.goalActivity, out _)) r.errors.Add("goalActivity는 study/work/rest/career");
                if (int.TryParse(Get("goalCount"), out int gc) && gc >= 1) def.goalCount = gc;
                else if (!string.IsNullOrEmpty(Get("goalCount"))) r.errors.Add("goalCount는 1 이상 정수");
                if (!string.IsNullOrEmpty(def.deadline))
                {
                    if (!Rules.TryParseDate(def.deadline, out _)) r.errors.Add("deadline 형식 yyyy-MM-dd");
                    else if (Rules.IsExpired(def)) r.errors.Add("기한 만료");
                }
                if (!string.IsNullOrEmpty(def.sourceUrl) && !(Uri.TryCreate(def.sourceUrl, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps))
                    r.errors.Add("절대 HTTPS 주소가 아님");
                if (!string.IsNullOrEmpty(def.id))
                {
                    if (seen.Contains(def.id)) r.errors.Add("중복 ID (파일 내)");
                    else if (approvedIds.Contains(def.id)) r.errors.Add("중복 ID (이미 승인됨)");
                    seen.Add(def.id);
                }
                def.description = $"{def.audience} 대상. {Rules.ActivityName(ParseOr(def.goalActivity))} {def.goalCount}회로 목표를 달성합니다.";
                r.def = def;
                b.rows.Add(r);
            }
            return b;
        }

        static Activity ParseOr(string code) => Rules.TryParseActivity(code, out var a) ? a : Activity.Study;

        /// <summary>인용부호·쉼표 이스케이프("") 지원 분할.</summary>
        public static List<List<string>> SplitDelimited(string text, char sep)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var cell = new StringBuilder();
            bool inQ = false;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (inQ)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
                        else inQ = false;
                    }
                    else cell.Append(ch);
                }
                else if (ch == '"' && cell.Length == 0) inQ = true;
                else if (ch == sep) { row.Add(cell.ToString()); cell.Clear(); }
                else if (ch == '\r') { }
                else if (ch == '\n') { row.Add(cell.ToString()); cell.Clear(); rows.Add(row); row = new List<string>(); }
                else cell.Append(ch);
            }
            if (inQ) throw new FormatException("닫히지 않은 인용부호");
            if (cell.Length > 0 || row.Count > 0) { row.Add(cell.ToString()); rows.Add(row); }
            return rows;
        }

        // ───────────── 런타임 조회 ─────────────
        RunStore store;
        public void Bind(RunStore s) { store = s; }

        public IEnumerable<QuestDef> All()
        {
            foreach (var q in BuiltInSamples()) yield return q;
            if (store != null) foreach (var q in store.Root.approvedCatalog) yield return q;
        }

        public QuestDef Find(string id) => All().FirstOrDefault(q => q.id == id);
    }
}
