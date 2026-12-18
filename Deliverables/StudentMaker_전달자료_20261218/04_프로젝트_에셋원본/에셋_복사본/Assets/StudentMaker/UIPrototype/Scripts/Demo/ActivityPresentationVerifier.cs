#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StudentMaker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public class ActivityPresentationVerifier : MonoBehaviour
    {
        public string outputDir;
        public string status = "ready";
        readonly List<string> checks = new List<string>();
        string snapshot;
        GameFlow F => GameFlow.Instance;
        public void Begin() { Directory.CreateDirectory(outputDir); snapshot = JsonUtility.ToJson(F.Store.Root); StartCoroutine(Run()); }
        void Check(bool ok, string message) { if (!ok) throw new Exception(message); checks.Add("PASS " + message); }
        void Restore()
        {
            if (snapshot == null || !F) return;
            var original = JsonUtility.FromJson<SaveRoot>(snapshot);
            F.Store.Root.hasCurrent = original.hasCurrent;
            F.Store.Root.current = original.current;
            snapshot = null;
            F.Show(ScreenId.Title, null, false);
        }
        IEnumerator Run()
        {
            status = "running";
            try
            {
                F.Store.Root.hasCurrent = true;
                F.Store.Root.current = new RunState { gender = CharacterGender.Female, name = "검증", major = "게임공학", stats = new Stats(30,100,0,300000,0), phase = RunPhase.Week, weeklyPlan = Rules.DefaultPlan() };
                F.Show(ScreenId.Week, null, false);
                var dot = F.activityDot;
                var keys = new[] { "idle", "study", "work", "rest", "career", "class", "assignment" };
                foreach (string key in keys)
                {
                    status = "complete frame playback: " + key;
                    dot.SetAnimated(true);
                    dot.Show(key);
                    yield return new WaitForEndOfFrame();
                    Check(!dot.UsesAnchoredMotion && dot.image.enabled, key + " complete visible frame without body slicing");
                    Check(dot.image.sprite.texture == Resources.Load<Texture2D>(key==ActivityKey.Work ? "ActivitySheets/WorkStations/female" : "ActivitySheets/FemaleActivities/"+key), key + " loads mannequin-derived action art");
                    Check(dot.transform.Find("AnchoredFemaleMotion")==null, key + " no stitched body renderer");
                    var root = dot.image.rectTransform;
                    var center = root.anchoredPosition-dot.FrameOffset;
                    var dimensions = root.rect.size;
                    var cell = dot.image.sprite.rect.size;
                    var indices = new System.Collections.Generic.HashSet<int>();
                    for (int frame = 0; frame < 4; frame++)
                    {
                        yield return new WaitForSecondsRealtime(.26f);
                        yield return new WaitForEndOfFrame();
                        indices.Add(dot.FrameIndex);
                        Check(Vector2.Distance(root.anchoredPosition-dot.FrameOffset,center)<.01f && root.rect.size == dimensions, key + " frame " + frame + " fixed registered origin and scale");
                        Check(dot.image.sprite && dot.image.sprite.rect.size==cell && dot.image.sprite.pivot==cell*.5f, key + " frame " + frame + " intact equal-sized centered frame");
                        ScreenCapture.CaptureScreenshot(Path.Combine(outputDir, $"female_{key}_{frame}.png"));
                    }
                    Check(indices.Count>1,key+" actual frame progression");
                    dot.SetAnimated(false);
                }
                dot.PreviewGender = CharacterGender.Male; dot.Show("study");
                Check(!dot.UsesAnchoredMotion && dot.image.enabled && dot.image.sprite.texture.name == "study", "Male original sheet and playback preserved");
                dot.PreviewGender = null;
                var background = F.canvas.GetComponentInChildren<ActivityBackdrop>();
                var fill = F.contentRect.Find("Fill").GetComponent<Image>();
                foreach (Activity activity in Enum.GetValues(typeof(Activity)))
                {
                    status = "result presentation: " + activity;
                    var r = F.Store.Run;
                    var before = new Stats(30,100,0,300000,0);
                    var after = Rules.Apply(before, activity);
                    r.stats = after;
                    r.phase = RunPhase.Outcome; r.hasPending = true;
                    r.pending = new PendingOutcome { term = 1, week = 1, activity = activity, label = Rules.ActivityName(activity), resultText = Rules.ResultSentence(activity, before, after), before = before, after = after };
                    F.Show(ScreenId.Outcome, null, false);
                    yield return new WaitForEndOfFrame();
                    Check(background.ResultPresentation && fill.color.a == 0, activity + " result central panel fully transparent");
                    Check(background.Current == ActivityKey.From(activity), activity + " correct result environment");
                    var actor = F.Current.body.GetComponentsInChildren<ActivityDot>().Single();
                    Check(actor.Current == "female:" + ActivityKey.From(activity) && actor.image.enabled && !actor.UsesAnchoredMotion, activity + " complete central action actor");
                    Check(!actor.image.raycastTarget, activity + " central actor does not block input");
                    ScreenCapture.CaptureScreenshot(Path.Combine(outputDir, "result_" + activity + ".png"));
                    yield return null;
                    r.phase = RunPhase.Week; r.hasPending = false;
                    F.Show(ScreenId.Week, null, false);
                    Check(!background.ResultPresentation && fill.color.a == 1, activity + " next choice restores white panel");
                }
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(outputDir, "choice_restored.png"));
                File.WriteAllLines(Path.Combine(outputDir, "checks.txt"), checks);
                status = "complete";
                File.WriteAllText(Path.Combine(outputDir, "complete.txt"), checks.Count.ToString());
            }
            finally { Restore(); if (status != "complete") { status = "failed"; File.WriteAllText(Path.Combine(outputDir, "failed.txt"), "Verification interrupted or failed; memory state restored."); } }
        }
        void OnDestroy() => Restore();
    }
}
#endif
