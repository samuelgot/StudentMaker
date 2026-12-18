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
    public sealed class WorkStationVerifier : MonoBehaviour
    {
        public string outputDir;
        public string status="ready";
        readonly List<string> checks=new List<string>();
        string snapshot;
        GameFlow F=>GameFlow.Instance;
        public void Begin(){Directory.CreateDirectory(outputDir);snapshot=JsonUtility.ToJson(F.Store.Root);StartCoroutine(Guard(Run()));}
        void Check(bool ok,string message){if(!ok)throw new Exception(message);checks.Add("PASS "+message);}
        IEnumerator Guard(IEnumerator routine)
        {
            while(true)
            {
                bool moved=false;object step=null;Exception error=null;
                try{moved=routine.MoveNext();if(moved)step=routine.Current;}catch(Exception e){error=e;}
                if(error!=null){File.WriteAllText(Path.Combine(outputDir,"failed.txt"),error.ToString());status="failed";Restore();Debug.LogException(error);yield break;}
                if(!moved)yield break;yield return step;
            }
        }
        IEnumerator Run()
        {
            status="running";
            foreach(CharacterGender gender in Enum.GetValues(typeof(CharacterGender)))
            {
                var before=new Stats(30,100,0,300000,0);var after=Rules.Apply(before,Activity.Work);
                F.Store.Root.hasCurrent=true;
                F.Store.Root.current=new RunState{name="검증",major="게임공학",gender=gender,phase=RunPhase.Outcome,hasPending=true,stats=after,weeklyPlan=Rules.DefaultPlan(),pending=new PendingOutcome{term=1,week=1,activity=Activity.Work,label="아르바이트",before=before,after=after,resultText=Rules.ResultSentence(Activity.Work,before,after)}};
                F.Show(ScreenId.Outcome,null,false);
                yield return new WaitForEndOfFrame();
                var right=F.activityDot;var center=F.Current.body.GetComponentsInChildren<ActivityDot>().Single();
                var pose=right.image.sprite;var actorPose=center.image.sprite;
                var position=right.image.rectTransform.anchoredPosition;var dimensions=right.image.rectTransform.rect.size;
                Check(pose && pose.texture==Resources.Load<Texture2D>("ActivitySheets/WorkStations/"+(gender==CharacterGender.Male?"male":"female")),gender+" corrected work master loaded");
                Check(pose.rect.size==new Vector2(pose.texture.width,pose.texture.height),gender+" entire single pose used");
                var fx=right.transform.Find("BrewingEffects");
                Check(fx && fx.gameObject.activeSelf,gender+" separate brewing effects active in result");
                var effects=fx.GetComponentsInChildren<Image>();
                Check(effects.All(x=>!x.raycastTarget),gender+" effects never intercept input");
                var frames=new HashSet<int>();var effectStates=new HashSet<string>();
                var corners=new Vector3[4];F.activityRect.GetWorldCorners(corners);
                var low=RectTransformUtility.WorldToScreenPoint(null,corners[0]);var high=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
                // The lower 36% of the square source contains the counter/feet, below brewing effects.
                var bounds=right.image.rectTransform.rect;float fit=Mathf.Min(bounds.width/pose.rect.width,bounds.height/pose.rect.height);
                float side=pose.rect.width*fit*F.canvas.scaleFactor;
                var mid=RectTransformUtility.WorldToScreenPoint(null,right.image.rectTransform.TransformPoint(bounds.center));
                int x0=Mathf.CeilToInt(mid.x-side*.45f),x1=Mathf.FloorToInt(mid.x+side*.45f);
                int y0=Mathf.CeilToInt(Screen.height-(mid.y-side*.14f)),y1=Mathf.FloorToInt(Screen.height-(mid.y-side*.48f));
                File.WriteAllText(Path.Combine(outputDir,gender+"_counter_crop.txt"),$"{x0},{y0},{x1},{y1}");
                for(int i=0;i<8;i++)
                {
                    yield return new WaitForSecondsRealtime(.26f);yield return new WaitForEndOfFrame();
                    Check(ReferenceEquals(right.image.sprite,pose)&&ReferenceEquals(center.image.sprite,actorPose),gender+" sample "+i+" same immutable station sprite");
                    Check(right.image.rectTransform.anchoredPosition==position&&right.image.rectTransform.rect.size==dimensions&&right.FrameOffset==Vector2.zero,gender+" sample "+i+" no station translation or resize");
                    frames.Add(right.FrameIndex);
                    effectStates.Add(effects[0].rectTransform.anchoredPosition+"/"+effects[0].color.a);
                    ScreenCapture.CaptureScreenshot(Path.Combine(outputDir,gender+"_work_"+i+".png"));
                }
                Check(frames.Count>1&&effectStates.Count>1,gender+" brewing effects actually animate");
                var run=F.Store.Run;run.phase=RunPhase.Week;run.hasPending=false;
                F.Show(ScreenId.Week,null,false);
                F.Current.body.GetComponentsInChildren<Toggle>().Single(t=>t.name=="Choice_act_Work").isOn=true;
                yield return new WaitForEndOfFrame();
                Check(!right.IsAnimating&&right.FrameIndex==0&&!right.transform.Find("BrewingEffects").gameObject.activeSelf,gender+" selection shows stationary pose without effects");
            }
            Restore();File.WriteAllLines(Path.Combine(outputDir,"checks.txt"),checks);File.WriteAllText(Path.Combine(outputDir,"complete.txt"),checks.Count.ToString());status="complete";
        }
        void Restore(){if(snapshot==null||!F)return;var original=JsonUtility.FromJson<SaveRoot>(snapshot);F.Store.Root.hasCurrent=original.hasCurrent;F.Store.Root.current=original.current;snapshot=null;F.ResumeRun();}
        void OnDestroy()=>Restore();
    }
}
#endif
