using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace StudentMaker.Core
{
    public enum OpResult { Ok, SaveFailed, Rejected }

    /// <summary>
    /// 현재 회차·완료 기록·승인 카탈로그 보관. 모든 변경은 스냅샷 → 변경 → 저장, 실패 시 스냅샷으로 복원.
    /// </summary>
    public class RunStore : MonoBehaviour
    {
        public SaveRoot Root { get; private set; } = new SaveRoot();
        public AppSettings Settings { get; private set; } = new AppSettings();
        public QuestCatalog Catalog { get; private set; }
        public string LastReject { get; private set; }

        public RunState Run => Root.hasCurrent ? Root.current : null;
        public bool HasRun => Root.hasCurrent;

        public event Action Changed;

        public void Init(QuestCatalog catalog)
        {
            Catalog = catalog;
            Catalog.Bind(this);
            Root = SaveService.LoadRoot();
            Settings = SaveService.LoadSettings();
        }

        public void ReloadFromDisk()
        {
            Root = SaveService.LoadRoot();
            Changed?.Invoke();
        }

        public OpResult SaveCurrent() => Transact(() => Run != null || Reject("저장할 진행 중인 회차가 없습니다."));

        OpResult Transact(Func<bool> mutate)
        {
            string snapshot = JsonUtility.ToJson(Root);
            LastReject = null;
            bool ok;
            try { ok = mutate(); }
            catch (Exception e) { Debug.LogException(e); ok = false; LastReject = e.Message; }
            if (!ok)
            {
                Root = JsonUtility.FromJson<SaveRoot>(snapshot);
                return OpResult.Rejected;
            }
            if (!SaveService.SaveData(Root))
            {
                Root = JsonUtility.FromJson<SaveRoot>(snapshot);
                Changed?.Invoke();
                return OpResult.SaveFailed;
            }
            Changed?.Invoke();
            return OpResult.Ok;
        }

        bool Reject(string why) { LastReject = why; return false; }

        // ───────────── 회차 ─────────────
        public OpResult NewRun(string name, string major, Goal goal, GameMode mode, CharacterGender gender = CharacterGender.Male)
        {
            return Transact(() =>
            {
                Root.current = new RunState
                {
                    runId = Guid.NewGuid().ToString("N").Substring(0, 12),
                    gender = gender, mode = mode, name = name.Trim(), major = string.IsNullOrWhiteSpace(major) ? Rules.GameMajor : major.Trim(), goal = goal,
                    term = 1, week = 1, phase = RunPhase.Tutorial,
                    stats = new Stats(Rules.StartGpa10, Rules.StartHp, Rules.StartStress, Rules.StartMoney, 0),
                    weeklyPlan = Rules.DefaultPlan(),
                    startedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                };
                Root.hasCurrent = true;
                return true;
            });
        }

        public OpResult FinishTutorial() => Transact(() =>
        {
            if (Run == null) return Reject("진행 중인 회차가 없습니다.");
            if (Run.phase == RunPhase.Tutorial) Run.phase = RunPhase.Week;
            return true;
        });

        public OpResult SetTutorialStep(int step) => Transact(() =>
        {
            if (Run == null) return Reject("진행 중인 회차가 없습니다.");
            Run.tutorialStep = step; return true;
        });

        public OpResult SavePlan(List<int> plan) => Transact(() =>
        {
            if (Run == null) return Reject("진행 중인 회차가 없습니다.");
            Run.weeklyPlan = new List<int>(plan);
            return true;
        });

        public void MarkExposed(IEnumerable<string> ids)
        {
            if (Run == null) return;
            foreach (var id in ids) if (!Run.exposedQuestIds.Contains(id)) Run.exposedQuestIds.Add(id);
        }

        // ───────────── 퀘스트 ─────────────
        public QuestProgress Progress(string id) => Run?.quests.FirstOrDefault(q => q.id == id);

        public string AcceptBlockReason(QuestDef q)
        {
            if (Run == null) return "진행 중인 회차가 없습니다.";
            var p = Progress(q.id);
            if (p != null && p.status == QuestStatus.Completed) return "이미 완료한 퀘스트입니다. 다시 수락할 수 없습니다.";
            if (p != null && p.status == QuestStatus.Failed) return "기한이 지나 실패한 퀘스트입니다. 다시 수락할 수 없습니다.";
            if (p != null && p.status == QuestStatus.Active) return "이미 수락해 진행 중입니다.";
            if (Rules.IsExpired(q)) return "신청 기한이 지나 새로 수락할 수 없습니다.";
            if (!Rules.TryParseActivity(q.goalActivity, out _) || q.goalCount < 1) return "퀘스트 목표 데이터가 올바르지 않습니다.";
            return null;
        }

        public OpResult AcceptQuest(QuestDef q, string form = null) => Transact(() => AcceptInternal(q, form));

        /// <summary>진행 중인데 마감(실제 날짜 기준)이 지난 퀘스트를 실패로 바꾼다. 변경이 있을 때만 저장한다.</summary>
        public OpResult SyncDeadlines()
        {
            if (Run == null || !Run.quests.Any(q => q.status == QuestStatus.Active && Catalog.Find(q.id) is QuestDef d && Rules.IsExpired(d)))
                return OpResult.Ok;
            return Transact(() => ExpireInternal());
        }

        bool ExpireInternal()
        {
            if (Run == null) return true;
            foreach (var qp in Run.quests)
            {
                if (qp.status != QuestStatus.Active) continue;
                var def = Catalog.Find(qp.id);
                if (def == null || !Rules.IsExpired(def)) continue;
                qp.status = QuestStatus.Failed;
                qp.endedTerm = Run.term; qp.endedWeek = Run.week;
            }
            return true;
        }

        bool AcceptInternal(QuestDef q, string form)
        {
            var why = AcceptBlockReason(q);
            if (why != null) return Reject(why);
            Rules.TryParseActivity(q.goalActivity, out var act);
            Run.quests.Add(new QuestProgress
            {
                id = q.id, status = QuestStatus.Active, goalActivity = act, goalCount = q.goalCount, form = form,
                acceptedTerm = Run.term, acceptedWeek = Run.week
            });
            if (!Run.exposedQuestIds.Contains(q.id)) Run.exposedQuestIds.Add(q.id);
            return true;
        }

        // ───────────── 활동 확정 ─────────────
        public string CommitBlockReason()
        {
            if (Run == null) return "진행 중인 회차가 없습니다.";
            if (Run.phase == RunPhase.Tutorial) return "튜토리얼을 먼저 마치세요.";
            if (Run.hasPending || Run.phase == RunPhase.Outcome) return "이번 주 활동은 이미 확정했습니다. 결과 화면에서 다음 주로 진행하세요.";
            if (Run.phase == RunPhase.TermResult) return "학기 결과를 먼저 확인하세요.";
            if (Run.history.Any(h => h.kind == EntryKind.Activity && h.term == Run.term && h.week == Run.week))
                return "이번 주 활동은 이미 기록되었습니다.";
            return null;
        }

        /// <summary>능력치·퀘스트·로그 변경만 담당. (runId, 학기, 주차)당 1회.</summary>
        public OpResult CommitActivity(Activity act, QuestDef acceptFirst = null, string form = null)
        {
            return Transact(() =>
            {
                ExpireInternal();   // 기한이 지난 진행 퀘스트는 이 활동으로 완료할 수 없다
                var why = CommitBlockReason();
                if (why != null) return Reject(why);
                if (act == Activity.Career && Run.stats.hp < Rules.CareerTalkMinHp)
                    return Reject($"체력이 {Rules.CareerTalkMinHp} 미만이라 특강에 참여할 수 없습니다.");
                if (acceptFirst != null && Progress(acceptFirst.id)?.status != QuestStatus.Active)
                    if (!AcceptInternal(acceptFirst, form)) return false;

                var r = Run;
                var before = r.stats;
                var after = Rules.Apply(before, act);
                r.stats = after;
                var pending = new PendingOutcome
                {
                    term = r.term, week = r.week, activity = act, label = Rules.ActivityName(act),
                    resultText = Rules.ResultSentence(act, before, after), before = before, after = after
                };
                var entry = new HistoryEntry
                {
                    seq = r.nextSeq++, kind = EntryKind.Activity, term = r.term, week = r.week, activity = act,
                    label = Rules.ActivityName(act), resultText = pending.resultText, before = before, after = after,
                    category = Rules.CategoryOfActivity(act)
                };
                r.history.Add(entry);
                pending.entrySeqs.Add(entry.seq);

                foreach (var qp in r.quests.Where(q => q.status == QuestStatus.Active && q.goalActivity == act).ToList())
                {
                    qp.count++;
                    if (qp.count < qp.goalCount) continue;
                    qp.status = QuestStatus.Completed;
                    qp.completedTerm = r.term; qp.completedWeek = r.week;
                    var def = Catalog.Find(qp.id);
                    var reward = new HistoryEntry
                    {
                        seq = r.nextSeq++, kind = EntryKind.QuestReward, term = r.term, week = r.week, activity = act,
                        label = "퀘스트 완료", questId = qp.id, questTitle = def?.title ?? qp.id,
                        resultText = $"'{def?.title ?? qp.id}' 완료" + (string.IsNullOrEmpty(qp.form) ? "" : $" ({qp.form} 참가)"),
                        before = after, after = after,
                        category = def != null ? Rules.PortfolioCategoryOfQuest(def) : "비교과",
                        tag = def != null ? Rules.TagOfQuest(def) : "프로젝트", form = qp.form
                    };
                    r.history.Add(reward);
                    pending.entrySeqs.Add(reward.seq);
                    pending.completedQuestTitles.Add(reward.questTitle);
                }
                r.pending = pending;
                r.hasPending = true;
                r.phase = RunPhase.Outcome;
                return true;
            });
        }

        public bool IsLastWeek => Run != null && Run.week >= Rules.WeeksPerTerm(Run.mode);
        public bool IsLastTerm => Run != null && Run.term >= Rules.TermCount(Run.mode);

        /// <summary>‘다음 주’만 주차를 올린다. 학기 마지막 주면 학기 결산으로 전환.</summary>
        public OpResult NextWeek() => Transact(() =>
        {
            var r = Run;
            if (r == null || !r.hasPending) return Reject("확정된 활동이 없습니다.");
            r.hasPending = false;
            r.pending = new PendingOutcome();
            if (r.week >= Rules.WeeksPerTerm(r.mode))
            {
                r.termReports.RemoveAll(t => t.term == r.term);
                r.termReports.Add(Rules.BuildTermReport(r, r.term));
                r.phase = RunPhase.TermResult;
            }
            else
            {
                r.week++;
                r.phase = RunPhase.Week;
            }
            return true;
        });

        public OpResult NextTerm() => Transact(() =>
        {
            var r = Run;
            if (r == null || r.phase != RunPhase.TermResult) return Reject("학기 결산 단계가 아닙니다.");
            if (r.term >= Rules.TermCount(r.mode)) return Reject("마지막 학기입니다. 졸업 엔딩으로 진행하세요.");
            r.term++; r.week = 1; r.phase = RunPhase.Week;
            return true;
        });

        /// <summary>현재 회차 → 완료 기록 전환을 하나의 저장 스냅샷에서 커밋. runId 중복 방지.</summary>
        public OpResult Graduate(out CompletedRun done)
        {
            CompletedRun created = null;
            var res = Transact(() =>
            {
                var r = Run;
                if (r == null) return Reject("진행 중인 회차가 없습니다.");
                if (r.phase != RunPhase.TermResult || r.term < Rules.TermCount(r.mode)) return Reject("마지막 학기 결산 후에 졸업할 수 있습니다.");
                var existing = Root.completed.FirstOrDefault(c => c.runId == r.runId);
                if (existing != null) { created = existing; Root.hasCurrent = false; Root.current = new RunState(); return true; }

                int final10 = Rules.FinalGpa10(r.history, r.stats.gpa10);
                bool contest = Rules.ContestCompleted(r, Catalog.Find);
                int ending = Rules.DetermineEnding(r.major, contest, r.stats.career, final10, r.stats.money, out _);
                created = new CompletedRun
                {
                    runId = r.runId, mode = r.mode, name = r.name, major = r.major, goal = r.goal, endingId = ending,
                    firstUnlock = !Root.completed.Any(c => c.endingId == ending),
                    finalGpa10 = final10, hp = r.stats.hp, stress = r.stats.stress, money = r.stats.money, career = r.stats.career,
                    questsCompleted = r.quests.Count(q => q.status == QuestStatus.Completed),
                    questsExposed = Math.Max(r.exposedQuestIds.Distinct().Count(), r.quests.Count),
                    activityCount = r.history.Count(h => h.kind == EntryKind.Activity),
                    termCount = r.termReports.Count,
                    completedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                    termReports = new List<TermReport>(r.termReports),
                    history = new List<HistoryEntry>(r.history)
                };
                Root.completed.Add(created);
                Root.hasCurrent = false;
                Root.current = new RunState();
                return true;
            });
            done = res == OpResult.Ok ? Root.completed.FirstOrDefault(c => c.runId == created?.runId) : null;
            return res;
        }

        public string EndingBasis(CompletedRun c)
        {
            bool contest = c.history.Any(h => h.kind == EntryKind.QuestReward && Catalog.Find(h.questId)?.category == "창업");
            Rules.DetermineEnding(c.major, contest, c.career, c.finalGpa10, c.money, out var basis);
            return basis;
        }

        public HashSet<int> UnlockedEndings() => new HashSet<int>(Root.completed.Select(c => c.endingId));

        // ───────────── 카탈로그 승인 ─────────────
        public OpResult Approve(QuestDef def) => Transact(() =>
        {
            if (Root.approvedCatalog.Any(q => q.id == def.id) || QuestCatalog.BuiltInSamples().Any(q => q.id == def.id))
                return Reject("중복 ID는 자동으로 덮어쓰지 않습니다.");
            var invalid = QuestCatalog.ApprovalError(def);
            if (invalid != null) return Reject("승인 거부: " + invalid);
            var copy = JsonUtility.FromJson<QuestDef>(JsonUtility.ToJson(def));
            copy.kind = QuestKind.Linked;
            copy.approvedDate = Rules.TodayKst.ToString("yyyy-MM-dd");
            Root.approvedCatalog.Add(copy);
            return true;
        });

        // ───────────── 설정 ─────────────
        public bool SaveSettings(AppSettings s)
        {
            if (!SaveService.SaveSettings(s)) return false;
            Settings = s;
            return true;
        }

        /// <summary>테스트용: 저장 파일 삭제 후 초기화.</summary>
        public void ResetAll()
        {
            SaveService.DeleteAll();
            Root = new SaveRoot();
            Settings = new AppSettings();
            Changed?.Invoke();
        }
    }
}
