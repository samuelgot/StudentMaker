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
    public class ChoicePortraitVerifier : MonoBehaviour
    {
        public string outputDir;
        public string status = "ready";
        readonly List<string> checks = new List<string>();
        string original;
        GameFlow F => GameFlow.Instance;
        public void Begin() { Directory.CreateDirectory(outputDir); original=JsonUtility.ToJson(F.Store.Root); StartCoroutine(Guard(Run())); }
        void Check(bool value,string text) { if(!value) throw new Exception(text); checks.Add("PASS "+text); }
        IEnumerator Guard(IEnumerator routine)
        {
            while(true)
            {
                bool moved=false; object step=null; Exception fault=null;
                try { moved=routine.MoveNext(); if(moved) step=routine.Current; } catch(Exception e) { fault=e; }
                if(fault!=null) { Restore(); status="failed"; File.WriteAllText(Path.Combine(outputDir,"failed.txt"),fault.ToString());Debug.LogException(fault);yield break; }
                if(!moved) yield break; yield return step;
            }
        }
        IEnumerator Run()
        {
            status="running"; int week=0;
            F.Store.Root.hasCurrent=true;
            F.Store.Root.current=new RunState{name="대학생",major="게임공학",phase=RunPhase.Week,stats=new Stats(30,100,0,300000,0),weeklyPlan=Rules.DefaultPlan()};
            foreach(CharacterGender gender in Enum.GetValues(typeof(CharacterGender)))
            {
                F.Store.Run.gender=gender;
                foreach(string selected in new[]{"none","Study","Work","Rest"})
                {
                    F.Store.Run.week=++week; F.Store.Run.phase=RunPhase.Week; F.Store.Run.hasPending=false;
                    F.Show(ScreenId.Week,null,false);
                    if(selected!="none") F.Current.body.GetComponentsInChildren<Toggle>().Single(t=>t.name=="Choice_act_"+selected).isOn=true;
                    yield return new WaitForEndOfFrame();
                    string prefix=gender+"_"+selected;
                    Check(F.activityDot.Current==(gender==CharacterGender.Female?"female:":"")+(selected=="none"?"idle":selected.ToLowerInvariant()),prefix+" fixed selected pose");
                    if(selected=="Study")
                    {
                        var sprites=F.activityDot.GetComponentsInChildren<Image>(true).Where(x=>x.sprite && !UnityEditor.EditorUtility.IsPersistent(x.sprite)).Select(x=>x.sprite).Distinct().ToArray();
                        Check(sprites.Length>0,prefix+" visible runtime sprites");
                        foreach(var sprite in sprites) DestroyImmediate(sprite);
                        yield return null; yield return new WaitForEndOfFrame();
                        Check(F.activityDot.GetComponentsInChildren<Image>(true).Where(x=>x.enabled && x.gameObject.activeInHierarchy).All(x=>x.sprite && x.sprite.texture),prefix+" destroyed sprites recovered");
                    }
                    var corners=new Vector3[4]; F.activityRect.GetWorldCorners(corners);
                    var low=RectTransformUtility.WorldToScreenPoint(null,corners[0]);var high=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
                    File.WriteAllText(Path.Combine(outputDir,"crop.txt"),$"{Mathf.CeilToInt(low.x)},{Mathf.CeilToInt(Screen.height-high.y)},{Mathf.FloorToInt(high.x)},{Mathf.FloorToInt(Screen.height-low.y)}");
                    for(int sample=0;sample<4;sample++)
                    {
                        yield return new WaitForSecondsRealtime(.27f); yield return new WaitForEndOfFrame();
                        Check(!F.activityDot.IsAnimating && F.activityDot.FrameIndex==0,prefix+" sample "+sample+" frozen frame");
                        ScreenCapture.CaptureScreenshot(Path.Combine(outputDir,prefix+"_"+sample+".png"));
                    }
                }
                var r=F.Store.Run;var before=r.stats;var after=Rules.Apply(before,Activity.Study);
                r.phase=RunPhase.Outcome;r.hasPending=true;r.stats=after;
                r.pending=new PendingOutcome{term=1,week=r.week,activity=Activity.Study,label="공부",resultText=Rules.ResultSentence(Activity.Study,before,after),before=before,after=after};
                F.Show(ScreenId.Outcome,null,false);
                var actor=F.Current.body.GetComponentsInChildren<ActivityDot>().Single();
                var indices=new HashSet<int>();
                for(int sample=0;sample<4;sample++) { yield return new WaitForSecondsRealtime(.27f); indices.Add(actor.FrameIndex); }
                Check(F.activityDot.IsAnimating && actor.IsAnimating,gender+" result action resumes");
                Check(indices.Count>1,gender+" result frames actually advance");
            }
            Restore();
            File.WriteAllLines(Path.Combine(outputDir,"checks.txt"),checks);File.WriteAllText(Path.Combine(outputDir,"complete.txt"),checks.Count.ToString());status="complete";
        }
        void Restore()
        {
            if(original==null || !F) return;
            var root=JsonUtility.FromJson<SaveRoot>(original); F.Store.Root.hasCurrent=root.hasCurrent;F.Store.Root.current=root.current;original=null;
        }
        void OnDestroy()=>Restore();
    }
}
#endif
