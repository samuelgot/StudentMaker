using System;
using System.Collections.Generic;

namespace StudentMaker.Core
{
    public enum CharacterGender { Male = 0, Female = 1 }
    public enum GameMode { Standard = 0, Exhibition = 1 }
    public enum Goal { Academic = 0, Career = 1, Balance = 2 }
    public enum Activity { Study = 0, Work = 1, Rest = 2, Career = 3 }
    public enum RunPhase { Tutorial = 0, Week = 1, Outcome = 2, TermResult = 3 }
    public enum QuestKind { Scholarship = 0, CareerTalk = 1, Contest = 2, Linked = 3 }
    public enum QuestStatus { None = 0, Active = 1, Completed = 2, Failed = 3 }
    public enum EntryKind { Activity = 0, QuestReward = 1 }

    [Serializable]
    public struct Stats
    {
        public int gpa10;   // 0~45
        public int hp;      // 0~100
        public int stress;  // 0~100
        public int money;   // >= 0
        public int career;  // >= 0

        public Stats(int gpa10, int hp, int stress, int money, int career)
        {
            this.gpa10 = gpa10; this.hp = hp; this.stress = stress; this.money = money; this.career = career;
        }
    }

    [Serializable]
    public class HistoryEntry
    {
        public int seq;
        public EntryKind kind;
        public int term;
        public int week;
        public Activity activity;
        public string label;
        public string resultText;
        public Stats before;
        public Stats after;
        public string questId;
        public string questTitle;
        public string category;   // 학업·비교과·프로젝트·수상·진로·창업
        public string tag;        // 프로젝트 / 장학 등
        public string form;       // 팀 / 개인 (공모전 참가 형태)
    }

    [Serializable]
    public class QuestProgress
    {
        public string id;
        public QuestStatus status;
        public int count;
        public int goalCount;
        public Activity goalActivity;
        public string form;
        public int acceptedTerm, acceptedWeek;
        public int completedTerm, completedWeek;
        public int endedTerm, endedWeek;   // 실패(기한 경과) 시점의 게임 학기·주차 (참고용)
    }

    [Serializable]
    public class PendingOutcome
    {
        public int term;
        public int week;
        public Activity activity;
        public string label;
        public string resultText;
        public Stats before;
        public Stats after;
        public List<int> entrySeqs = new List<int>();
        public List<string> completedQuestTitles = new List<string>();
    }

    [Serializable]
    public class TermReport
    {
        public int term;
        public int year;
        public int semester;
        public float avgGpa;        // 소수 한 자리 표시용
        public int endHp;
        public int endStress;
        public int endMoney;
        public int careerThisTerm;
        public int weeks;
        public List<string> categoryNames = new List<string>();
        public List<int> categoryCounts = new List<int>();
        public Goal goal;
        public bool goalMet;
        public string goalBasis;
    }

    [Serializable]
    public class RunState
    {
        public CharacterGender gender;
        public string runId;
        public GameMode mode;
        public string name;
        public string major;
        public Goal goal;
        public int term = 1;
        public int week = 1;
        public RunPhase phase;
        public int tutorialStep;
        public Stats stats;
        public List<int> weeklyPlan = new List<int>();   // 월~금 일정 인덱스
        public List<QuestProgress> quests = new List<QuestProgress>();
        public List<string> exposedQuestIds = new List<string>();
        public List<HistoryEntry> history = new List<HistoryEntry>();
        public List<TermReport> termReports = new List<TermReport>();
        public bool hasPending;
        public PendingOutcome pending = new PendingOutcome();
        public int nextSeq = 1;
        public string startedAt;
    }

    [Serializable]
    public class CompletedRun
    {
        public string runId;
        public GameMode mode;
        public string name;
        public string major;
        public Goal goal;
        public int endingId;
        public bool firstUnlock;
        public int finalGpa10;
        public int hp;
        public int stress;
        public int money;
        public int career;
        public int questsCompleted;
        public int questsExposed;
        public int activityCount;
        public int termCount;
        public string completedAt;
        public List<TermReport> termReports = new List<TermReport>();
        public List<HistoryEntry> history = new List<HistoryEntry>();
    }

    [Serializable]
    public class QuestDef
    {
        public string id;
        public string title;
        public string category;      // 학사/장학/비교과/취업/창업
        public string audience;
        public string deadline;      // yyyy-MM-dd
        public string sourceName;
        public string sourceUrl;
        public string goalActivity;  // study/work/rest/career
        public int goalCount;
        public bool sample;
        public QuestKind kind;
        public string approvedDate;
        public string description;
    }

    [Serializable]
    public class SaveRoot
    {
        public int schemaVersion = SaveService.SchemaVersion;
        public bool hasCurrent;
        public RunState current = new RunState();
        public List<CompletedRun> completed = new List<CompletedRun>();
        public List<QuestDef> approvedCatalog = new List<QuestDef>();
        public string savedAt;
    }

    [Serializable]
    public class AppSettings
    {
        public int schemaVersion = 1;
        public int fontScalePercent = 100;
        public bool fullscreen;
        // 창 모드 크기 (16:9). 기본 1920×1080 창 모드. 전체 화면일 때는 모니터 해상도를 쓴다.
        public int windowWidth = 1920;
        public int windowHeight = 1080;
    }
}
