#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using StudentMaker.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.Core
{
    // Opt-in player regression test. No run state is injected or skipped.
    public sealed class GraduationCheck : MonoBehaviour
    {
        public static readonly bool Enabled = Environment.GetCommandLineArgs().Contains("-verify-graduation");
        public static readonly string Profile = Path.Combine(Application.temporaryCachePath, "Graduation", Guid.NewGuid().ToString("N"));
        static GameFlow Flow => GameFlow.Instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            if (!Enabled) return;
            Directory.CreateDirectory(Profile);
            Debug.Log("[Check] " + Profile);
            var go = new GameObject(nameof(GraduationCheck));
            DontDestroyOnLoad(go);
            go.AddComponent<GraduationCheck>();
            Application.runInBackground = true;
        }

        IEnumerator Start()
        {
            var run = Play();
            while (true)
            {
                try { if (!run.MoveNext()) break; }
                catch (Exception e) { Debug.LogException(e); Application.Quit(2); yield break; }
                yield return run.Current;
            }
            Application.Quit(0);
        }

        static void Expect(ScreenId screen)
        {
            if (Flow.CurrentId != screen) throw new Exception($"Expected {screen}, got {Flow.CurrentId}");
        }

        static void Click(string label)
        {
            var button = Flow.Current.GetComponentsInChildren<Button>().FirstOrDefault(b =>
                b.IsInteractable() && b.GetComponentsInChildren<TMP_Text>().Any(t => t.text == label));
            if (!button) throw new Exception($"Missing {label} on {Flow.CurrentId}");
            button.onClick.Invoke();
        }

        static void Capture(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(Profile, name + ".png"));
        }

        IEnumerator Play()
        {
            var start = Time.realtimeSinceStartup;
            while (!Flow || Flow.CurrentId != ScreenId.Title)
            {
                if (Time.realtimeSinceStartup - start > 30) throw new TimeoutException("Title");
                yield return null;
            }
            Screen.SetResolution(844, 390, FullScreenMode.Windowed);
            yield return new WaitForSecondsRealtime(.5f);
            Debug.Log($"[Check] {Screen.width}x{Screen.height} font={UIKit.Font.name} bold={UIKit.Font.fontWeightTable[7].regularTypeface.name}");
            Click("새 게임");
            yield return null;
            Expect(ScreenId.Admission);
            yield return new WaitForSecondsRealtime(.1f);
            Capture("admission");
            yield return null;
            Click("입학하기");
            yield return null;
            for (int i = 0; i < 4; i++)
            {
                Expect(ScreenId.Tutorial);
                Click(i == 3 ? "시작하기" : "다음");
                yield return null;
            }
            var choices = new[] { "Study", "Rest", "Work", "Rest" };
            for (int term = 1; term <= 8; term++)
            {
                for (int week = 1; week <= 16; week++)
                {
                    Expect(ScreenId.Week);
                    var run = Flow.Store.Run;
                    if (run.term != term || run.week != week || run.mode != GameMode.Standard)
                        throw new Exception($"Unexpected calendar at {term}/{week}");
                    string key = "Choice_act_" + choices[(week - 1) % choices.Length];
                    var toggle = Flow.Current.body.GetComponentsInChildren<Toggle>().Single(t => t.name == key);
                    if (!toggle.IsInteractable()) throw new Exception(key);
                    toggle.isOn = true;
                    yield return null;
                    if (term == 1 && week == 1) { Capture("week"); yield return null; }
                    Click("선택하기");
                    yield return null;
                    Expect(ScreenId.Outcome);
                    if (term == 1 && week == 3) { Capture("work"); yield return null; }
                    Click(week == 16 ? "학기 결과 보기" : "다음 주 진행");
                    yield return null;
                }
                Expect(ScreenId.Semester);
                Debug.Log($"[Check] Term {term}: 16 weeks complete");
                Click(term == 8 ? "졸업 엔딩" : "다음 학기");
                yield return null;
            }
            Expect(ScreenId.Ending);
            yield return new WaitForSecondsRealtime(.1f);
            Capture("ending");
            yield return null;
            Click("최종 결과 보기");
            yield return null;
            Expect(ScreenId.Final);
            var saved = SaveService.LoadRoot();
            var done = saved.completed.Single();
            if (saved.hasCurrent || done.termReports.Count != 8 || done.activityCount != 128 || done.endingId <= 0)
                throw new Exception("Graduation save mismatch");
            Capture("final");
            yield return new WaitForSecondsRealtime(.5f);
            Debug.Log($"[Check] PASS terms={done.termCount} activities={done.activityCount} ending={done.endingId}");
        }
    }
}
#endif
