#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    // Repeatable first-semester UI test and deterministic, under-one-minute capture.
    public class SemesterDemoRecorder : MonoBehaviour
    {
        public string outputDir;
        public string status = "ready";
        public int frames;
        readonly Dictionary<string, byte[]> backup = new Dictionary<string, byte[]>();
        readonly List<string> checks = new List<string>();
        readonly List<string> markers = new List<string>();
        int oldRate;
        bool restored;
        GameFlow F => GameFlow.Instance;

        public void Begin()
        {
            Directory.CreateDirectory(outputDir);
            foreach (var path in new[] { SaveService.SavePath, SaveService.SettingsPath })
                foreach (var suffix in new[] { "", ".bak", ".tmp" })
                {
                    var file = path + suffix;
                    backup[file] = File.Exists(file) ? File.ReadAllBytes(file) : null;
                }
            oldRate = Time.captureFramerate;
            Time.captureFramerate = 12;
            StartCoroutine(Guard(Run()));
        }

        IEnumerator Guard(IEnumerator routine)
        {
            // Flatten nested enumerators so every test/capture error restores user saves.
            var stack = new Stack<IEnumerator>(); stack.Push(routine);
            while (stack.Count > 0)
            {
                object next = null; bool moved = false; Exception failure = null;
                try { moved = stack.Peek().MoveNext(); if (moved) next = stack.Peek().Current; }
                catch (Exception e) { failure = e; }
                if (failure != null)
                {
                    status = "failed: " + failure.Message;
                    File.WriteAllText(Path.Combine(outputDir, "failed.txt"), failure.ToString());
                    Restore(); Debug.LogException(failure); yield break;
                }
                if (!moved) { stack.Pop(); continue; }
                if (next is IEnumerator nested) stack.Push(nested);
                else yield return next;
            }
        }

        void Check(bool ok, string text)
        {
            if (!ok) throw new InvalidOperationException(text);
            checks.Add("PASS " + text);
        }
        void Click(string text)
        {
            var b = FindObjectsByType<Button>().FirstOrDefault(x => x.isActiveAndEnabled && x.interactable && x.GetComponentInChildren<TMP_Text>()?.text.Replace("● ", "").Trim() == text);
            if (!b) throw new InvalidOperationException("Button missing: " + text);
            b.onClick.Invoke();
        }
        void Select(string key) => F.Current.body.GetComponentsInChildren<Toggle>().First(x => x.name == "Choice_" + key).isOn = true;
        IEnumerator Hold(float seconds, string caption)
        {
            status = caption; markers.Add(frames + "\t" + caption);
            for (int i = 0; i < Mathf.RoundToInt(seconds * 12); i++)
            {
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(outputDir, $"f_{frames:D5}.png"));
                frames++;
            }
        }

        IEnumerator Run()
        {
            F.Store.Root.hasCurrent = false;
            F.Show(ScreenId.Title, null, false);
            yield return Hold(2, "대학생 키우기 · 1학년 1학기 데모");
            Click("새 게임"); Select("gender_Female");
            Check(F.activityDot.Current == "female:idle", "Female admission preview");
            yield return Hold(3, "입학 준비 · 여자 캐릭터 선택");
            Click("입학하기");
            Check(F.Store.Run.gender == CharacterGender.Female && F.Store.Run.mode == GameMode.Standard, "Female standard run created");
            yield return Hold(1, "첫 주 안내");
            Click("건너뛰기");
            Check(F.Store.Run.term == 1 && F.Store.Run.week == 1, "Tutorial does not consume a week");
            Click("일정표");
            F.Current.body.GetComponentsInChildren<TMP_Dropdown>().First(x => x.name == "Plan_0").value = 2;
            yield return Hold(2, "일정표 · 월요일 공부 계획");
            Click("일정 확정");
            Check(F.Store.Run.stats.hp == 100 && F.Store.Run.week == 1, "Plan edit has no stat/time cost");
            var plan = new[] { Activity.Study, Activity.Work, Activity.Rest, Activity.Career, Activity.Study, Activity.Work, Activity.Rest, Activity.Study, Activity.Rest, Activity.Work, Activity.Study, Activity.Rest, Activity.Study, Activity.Work, Activity.Study, Activity.Rest };
            for (int i = 0; i < plan.Length; i++)
            {
                var a = plan[i]; int week = i + 1;
                if (a == Activity.Career) { F.Show(ScreenId.Career, null, false); Select("A"); }
                else { F.Show(ScreenId.Week, null, false); Select("act_" + a); }
                var key = ActivityKey.From(a);
                Check(F.canvas.GetComponentInChildren<ActivityBackdrop>().Current == key && F.activityDot.Current == "female:" + key, "Week " + week + " environment and female action");
                yield return Hold(i < 4 ? 1.5f : .65f, $"1학년 1학기 {week}/16주 · {Rules.ActivityName(a)} 선택");
                Click(a == Activity.Career ? "참여하기" : "선택하기");
                Check(F.Store.Run.phase == RunPhase.Outcome && F.Store.Run.hasPending, "Week " + week + " outcome");
                Check(F.Store.Run.history.Count(h => h.kind == EntryKind.Activity) == week, "Week " + week + " single activity record");
                if (i == 0) Check(F.Store.CommitActivity(a) == OpResult.Rejected && F.Store.Run.history.Count == 1, "Duplicate commit rejected");
                yield return Hold(i < 4 ? 1.5f : .65f, $"{week}주차 결과 · 능력치 변화");
                Click(week == 16 ? "학기 결과 보기" : "다음 주 진행");
                Check(F.Store.Run.week == Math.Min(week + 1, 16), "Week " + week + " progression");
            }
            var r = F.Store.Run;
            Check(r.phase == RunPhase.TermResult && r.term == 1 && r.termReports.Count == 1 && r.termReports[0].weeks == 16, "Full first semester completed");
            Check(r.stats.gpa10 == 42 && r.stats.hp == 78 && r.stats.stress == 20 && r.stats.money == 460000 && r.stats.career == 1, "Expected final stats 4.2/78/20/460000/1");
            Check(r.history.Count(h => h.kind == EntryKind.Activity) == 16 && r.history.Select(h => h.week).Distinct().Count() == 16, "16 distinct weekly activities");
            Check(r.weeklyPlan[0] == 2 && r.termReports[0].goalMet, "Plan persisted and balance goal achieved");
            Check(F.Store.SaveCurrent() == OpResult.Ok, "Semester save");
            F.Store.ReloadFromDisk(); F.ResumeRun();
            Check(F.CurrentId == ScreenId.Semester && F.Store.Run.gender == CharacterGender.Female, "Reload resumes semester result with female appearance");
            File.WriteAllText(Path.Combine(outputDir, "semester_result.json"), JsonUtility.ToJson(F.Store.Run, true));
            yield return Hold(6, "1학년 1학기 정산 · 16주 완료");
            Click("포트폴리오");
            yield return Hold(3, "포트폴리오 · 한 학기의 활동 기록");
            F.ResumeRun();
            yield return Hold(Mathf.Max(1, 52 - frames / 12f), "학기 결과 · 균형 목표 달성");
            Check(F.Store.NextTerm() == OpResult.Ok && F.Store.Run.term == 2 && F.Store.Run.week == 1, "Next semester starts at week 1");
            Check(frames < 720, "Video duration under 60 seconds");
            File.WriteAllLines(Path.Combine(outputDir, "checks.txt"), checks);
            File.WriteAllLines(Path.Combine(outputDir, "markers.txt"), markers);
            Restore(); F.Store.ReloadFromDisk(); F.Show(ScreenId.Title, null, false);
            status = "complete";
            File.WriteAllText(Path.Combine(outputDir, "complete.txt"), frames.ToString());
        }

        void Restore()
        {
            if (restored) return;
            foreach (var pair in backup)
                if (pair.Value != null) File.WriteAllBytes(pair.Key, pair.Value);
                else if (File.Exists(pair.Key)) File.Delete(pair.Key);
            Time.captureFramerate = oldRate; restored = true;
        }
        void OnDestroy() => Restore();
    }
}
#endif
