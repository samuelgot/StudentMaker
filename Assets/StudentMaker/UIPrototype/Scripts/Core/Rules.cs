using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StudentMaker.Core
{
    /// <summary>주차·능력치·목표·엔딩 계산 계약 (실행서 5장).</summary>
    public static class Rules
    {
        public const int GpaMax10 = 45;
        public const int StartGpa10 = 30, StartHp = 100, StartStress = 0, StartMoney = 300000;
        public const int CareerTalkMinHp = 5;
        public const string GameMajor = "게임공학";

        public static int TermCount(GameMode m) => m == GameMode.Exhibition ? 2 : 8;
        public static int WeeksPerTerm(GameMode m) => m == GameMode.Exhibition ? 3 : 16;
        public static string ModeName(GameMode m) => m == GameMode.Exhibition ? "전시용 모드" : "기본 모드";
        public static string ModeLength(GameMode m) => m == GameMode.Exhibition ? "2학기 × 3주 (단축)" : "4년 8학기 × 16주";
        public static string GoalName(Goal g) => g == Goal.Academic ? "학업" : g == Goal.Career ? "진로" : "균형";
        public static string GoalRule(Goal g) => g == Goal.Academic ? "학기 평균 학점 3.5 이상"
            : g == Goal.Career ? "해당 학기 진로 특강 1회 이상" : "학기 종료 체력 60 이상 · 스트레스 50 이하";

        public static int YearOf(int term) => (term - 1) / 2 + 1;
        public static int SemesterOf(int term) => (term - 1) % 2 + 1;
        public static string TermLabel(int term) => $"{YearOf(term)}학년 {SemesterOf(term)}학기";

        public static readonly string[] ScheduleOptions = { "수업", "과제", "공부", "특강", "근로", "휴식" };
        public static readonly string[] Weekdays = { "월", "화", "수", "목", "금" };
        public static List<int> DefaultPlan() => new List<int> { 0, 1, 0, 2, 5 };

        public static string ActivityName(Activity a) => a switch
        {
            Activity.Study => "공부", Activity.Work => "아르바이트", Activity.Rest => "휴식", Activity.Career => "진로 특강", _ => "?"
        };
        public static string ActivityCode(Activity a) => a switch
        {
            Activity.Study => "study", Activity.Work => "work", Activity.Rest => "rest", Activity.Career => "career", _ => ""
        };
        public static bool TryParseActivity(string code, out Activity a)
        {
            switch ((code ?? "").Trim().ToLowerInvariant())
            {
                case "study": a = Activity.Study; return true;
                case "work": a = Activity.Work; return true;
                case "rest": a = Activity.Rest; return true;
                case "career": a = Activity.Career; return true;
            }
            a = Activity.Study; return false;
        }

        /// <summary>(학점×10, 체력, 스트레스, 돈, 진로) 변화량.</summary>
        public static Stats Delta(Activity a) => a switch
        {
            Activity.Study => new Stats(2, -10, 10, 0, 0),
            Activity.Work => new Stats(0, -8, 5, 40000, 0),
            Activity.Rest => new Stats(0, 15, -12, 0, 0),
            Activity.Career => new Stats(0, -5, 0, 0, 1),
            _ => default
        };

        public static Stats Clamp(Stats s)
        {
            s.gpa10 = Math.Clamp(s.gpa10, 0, GpaMax10);
            s.hp = Math.Clamp(s.hp, 0, 100);
            s.stress = Math.Clamp(s.stress, 0, 100);
            s.money = Math.Max(0, s.money);
            s.career = Math.Max(0, s.career);
            return s;
        }

        public static Stats Apply(Stats s, Activity a)
        {
            var d = Delta(a);
            return Clamp(new Stats(s.gpa10 + d.gpa10, s.hp + d.hp, s.stress + d.stress, s.money + d.money, s.career + d.career));
        }

        public static Stats Diff(Stats before, Stats after) =>
            new Stats(after.gpa10 - before.gpa10, after.hp - before.hp, after.stress - before.stress, after.money - before.money, after.career - before.career);

        public static string Gpa(int gpa10) => (gpa10 / 10f).ToString("0.0", CultureInfo.InvariantCulture);
        public static string Gpa(float gpa) => gpa.ToString("0.0", CultureInfo.InvariantCulture);
        public static string Won(int money) => money.ToString("N0", CultureInfo.InvariantCulture) + "원";
        public static string Signed(int v) => v > 0 ? "+" + v : v < 0 ? "-" + (-v) : "±0";
        public static string SignedGpa(int d10) => d10 > 0 ? "+" + Gpa(d10) : d10 < 0 ? "-" + Gpa(-d10) : "±0.0";
        public static string SignedWon(int d) => d > 0 ? "+" + Won(d) : d < 0 ? "-" + Won(-d) : "±0원";

        public static string ResultSentence(Activity a, Stats before, Stats after)
        {
            switch (a)
            {
                case Activity.Study: return after.gpa10 > before.gpa10 ? "도서관에서 집중해 공부했고 학점이 올랐다." : "공부했지만 학점은 이미 최고점이다.";
                case Activity.Work: return "아르바이트로 생활비를 벌었다.";
                case Activity.Rest: return "충분히 쉬며 몸과 마음을 회복했다.";
                case Activity.Career: return "직무 특강에 참여해 진로 방향을 구체화했다.";
            }
            return "";
        }

        static readonly string[] SituationTitles =
        {
            "새 학기의 시작", "첫 과제 공지", "동아리 모집 주간", "중간고사 준비", "축제 기간",
            "팀 프로젝트 회의", "장학금 공고", "기말고사 준비"
        };
        static readonly string[] SituationBodies =
        {
            "강의계획서를 받았다. 이번 주를 어떻게 보낼지 정해야 한다.",
            "첫 과제가 나왔다. 미리 해 두면 마음이 편하겠지만 생활비도 신경 쓰인다.",
            "곳곳에서 동아리 홍보가 한창이다. 체력과 시간을 어디에 쓸까.",
            "중간고사가 다가온다. 공부와 휴식 사이에서 균형을 잡아야 한다.",
            "캠퍼스가 축제 분위기다. 쉬어 가도 좋고 아르바이트 자리도 많다.",
            "팀원들과 일정을 맞추느라 피곤하다. 무엇을 우선할까.",
            "학생지원 활동 게시판에 새 공고가 올라왔다. 퀘스트 메뉴에서 확인할 수 있다.",
            "학기 마무리가 다가온다. 마지막 주를 어떻게 보낼까."
        };
        public static string SituationTitle(int term, int week) => SituationTitles[(term * 3 + week - 1) % SituationTitles.Length];
        public static string SituationBody(int term, int week) => SituationBodies[(term * 3 + week - 1) % SituationBodies.Length];

        public static string CategoryOfActivity(Activity a) => a switch
        {
            Activity.Study => "학업", Activity.Work => "비교과", Activity.Career => "진로", _ => ""
        };

        public static readonly string[] PortfolioCategories = { "학업", "비교과", "프로젝트", "수상", "진로", "창업" };
        public static readonly string[] QuestCategories = { "학사", "장학", "비교과", "취업", "창업" };

        public static string PortfolioCategoryOfQuest(QuestDef q) => q.category switch
        {
            "학사" => "학업", "장학" => "학업", "비교과" => "비교과", "취업" => "진로", "창업" => "창업", _ => "비교과"
        };
        public static string TagOfQuest(QuestDef q) => q.category == "장학" ? "장학" : "프로젝트";

        // ── 학기 결산 ──
        public static TermReport BuildTermReport(RunState r, int term)
        {
            var weekly = r.history.Where(h => h.kind == EntryKind.Activity && h.term == term).ToList();
            var rep = new TermReport
            {
                term = term, year = YearOf(term), semester = SemesterOf(term), weeks = weekly.Count,
                avgGpa = weekly.Count == 0 ? r.stats.gpa10 / 10f : (float)Math.Round(weekly.Average(h => h.after.gpa10) / 10.0, 1, MidpointRounding.AwayFromZero),
                endHp = r.stats.hp, endStress = r.stats.stress, endMoney = r.stats.money,
                careerThisTerm = weekly.Count(h => h.activity == Activity.Career),
                goal = r.goal
            };
            foreach (var c in PortfolioCategories)
            {
                rep.categoryNames.Add(c);
                rep.categoryCounts.Add(r.history.Count(h => h.term == term && (c == "프로젝트" ? h.tag == "프로젝트" : h.category == c)));
            }
            switch (r.goal)
            {
                case Goal.Academic:
                    rep.goalMet = rep.avgGpa >= 3.5f - 0.0001f;
                    rep.goalBasis = $"학기 평균 학점 {Gpa(rep.avgGpa)} (기준 3.5)"; break;
                case Goal.Career:
                    rep.goalMet = rep.careerThisTerm >= 1;
                    rep.goalBasis = $"이번 학기 진로 특강 {rep.careerThisTerm}회 (기준 1회)"; break;
                default:
                    rep.goalMet = rep.endHp >= 60 && rep.endStress <= 50;
                    rep.goalBasis = $"종료 체력 {rep.endHp} (기준 60↑) · 스트레스 {rep.endStress} (기준 50↓)"; break;
            }
            return rep;
        }

        public static int FinalGpa10(IEnumerable<HistoryEntry> history, int fallback)
        {
            var w = history.Where(h => h.kind == EntryKind.Activity).ToList();
            if (w.Count == 0) return fallback;
            return (int)Math.Round(w.Average(h => (double)h.after.gpa10), MidpointRounding.AwayFromZero);
        }

        // ── 엔딩 ──
        public class EndingDef { public int id; public string name; public string condition; public string story; }
        public static readonly EndingDef[] Endings =
        {
            new EndingDef { id = 1, name = "균형 있는 대학생활", condition = "다른 엔딩 조건을 충족하지 않음 (기본)",
                story = "공부도, 일도, 쉼도 적당히. 무리하지 않고 자신만의 속도로 대학생활을 마쳤다." },
            new EndingDef { id = 2, name = "학업 우수생", condition = "최종 학점 3.8 이상",
                story = "꾸준한 공부 끝에 우수한 성적으로 졸업했다. 대학원과 연구실에서 연락이 온다." },
            new EndingDef { id = 3, name = "게임 개발자의 길", condition = "게임공학 전공 · 공모전 완료 · 진로 1 이상",
                story = "공모전에서 만든 프로젝트와 진로 탐색을 바탕으로 게임 개발자로서 첫발을 내딛는다." },
            new EndingDef { id = 4, name = "창업 도전자", condition = "공모전·창업 활동 완료",
                story = "공모전 경험을 발판 삼아 작은 팀을 꾸렸다. 졸업과 함께 창업에 도전한다." },
            new EndingDef { id = 5, name = "진로 탐색가", condition = "진로역량 2 이상",
                story = "여러 특강과 활동으로 하고 싶은 일을 분명히 알게 되었다." },
            new EndingDef { id = 6, name = "자립형 대학생", condition = "자금 45만 원 이상",
                story = "스스로 생활비를 마련하며 경제적으로 자립한 채 졸업했다." },
        };
        public static EndingDef Ending(int id) => Endings.First(e => e.id == id);

        public static bool ContestCompleted(RunState r, Func<string, QuestDef> lookup) =>
            r.quests.Any(q => q.status == QuestStatus.Completed && lookup(q.id) is QuestDef d && d.category == "창업");

        /// <summary>위에서 처음 충족한 하나: 03 → 04 → 02 → 05 → 06 → 01.</summary>
        public static int DetermineEnding(string major, bool contestDone, int career, int finalGpa10, int money, out string basis)
        {
            bool game = (major ?? "").Replace(" ", "") == GameMajor;
            if (game && contestDone && career >= 1) { basis = $"전공 {major} · 공모전 완료 · 진로 {career}"; return 3; }
            if (contestDone) { basis = "공모전·창업 활동 완료"; return 4; }
            if (finalGpa10 >= 38) { basis = $"최종 학점 {Gpa(finalGpa10)} (기준 3.8)"; return 2; }
            if (career >= 2) { basis = $"진로역량 {career} (기준 2)"; return 5; }
            if (money >= 450000) { basis = $"자금 {Won(money)} (기준 450,000원)"; return 6; }
            basis = "다른 엔딩 조건 미충족"; return 1;
        }

        public static DateTime TodayKst => DateTime.UtcNow.AddHours(9).Date;

        public static bool TryParseDate(string s, out DateTime d) =>
            DateTime.TryParseExact((s ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d);

        public static bool IsExpired(QuestDef q)
        {
            if (!TryParseDate(q.deadline, out var d)) return true;
            return d < TodayKst; // 한국 날짜 기준 당일까지 유효
        }

        /// <summary>실제 날짜(KST) 기준 마감 표시. 게임 주차와는 별개.</summary>
        public static string DDayLabel(string deadline)
        {
            if (!TryParseDate(deadline, out var d)) return "기한 형식 오류";
            int diff = (d - TodayKst).Days;
            if (diff < 0) return "기한 경과";
            if (diff == 0) return "오늘 마감";
            return "D-" + diff;
        }

        public static bool IsOpenableUrl(QuestDef q) =>
            !q.sample && Uri.TryCreate(q.sourceUrl, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps;
    }
}
