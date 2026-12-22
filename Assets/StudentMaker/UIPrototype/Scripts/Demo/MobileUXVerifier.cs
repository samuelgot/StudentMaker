#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StudentMaker.Core;
using StudentMaker.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>Actual Game View checks: touch sizes, safe areas, font, navigation, result reset.</summary>
    public class MobileUXVerifier : MonoBehaviour
    {
        public string outputDir;
        public Action<int,int> SetViewport;
        public string status = "ready";
        readonly List<string> checks = new List<string>();
        readonly Dictionary<string,byte[]> backup = new Dictionary<string,byte[]>();
        bool restored;
        GameFlow F => GameFlow.Instance;
        public void Begin()
        {
            Directory.CreateDirectory(outputDir);
            foreach(var path in new[]{SaveService.SavePath,SaveService.SettingsPath})
                foreach(var suffix in new[]{"",".bak",".tmp"}) { var file=path+suffix; backup[file]=File.Exists(file)?File.ReadAllBytes(file):null; }
            StartCoroutine(Guard(Run()));
        }
        IEnumerator Guard(IEnumerator run)
        {
            while(true)
            {
                bool moved=false; object next=null; Exception error=null;
                try { moved=run.MoveNext(); if(moved) next=run.Current; } catch(Exception e) { error=e; }
                if(error!=null) { status="failed"; File.WriteAllText(Path.Combine(outputDir,"failed.txt"),error.ToString()); Restore(); Debug.LogException(error); yield break; }
                if(!moved) yield break;
                yield return next;
            }
        }
        void Check(bool value,string message) { if(!value) throw new Exception(message); checks.Add("PASS "+message); }
        static Rect Pixels(RectTransform rect)
        {
            var corners=new Vector3[4];rect.GetWorldCorners(corners);
            var low=RectTransformUtility.WorldToScreenPoint(null,corners[0]);
            var high=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
            return Rect.MinMaxRect(low.x,low.y,high.x,high.y);
        }
        static bool Inside(Rect area,Rect item,float margin=1) => item.xMin>=area.xMin-margin && item.yMin>=area.yMin-margin && item.xMax<=area.xMax+margin && item.yMax<=area.yMax+margin;
        void Shot(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(outputDir,name+".png"));
        void FreshRun()
        {
            F.Store.Root.hasCurrent=true;
            F.Store.Root.current=new RunState { name="대학생",major="게임공학",gender=CharacterGender.Female,phase=RunPhase.Week,stats=new Stats(30,100,0,300000,0),weeklyPlan=Rules.DefaultPlan() };
        }
        IEnumerator Run()
        {
            status="running"; FreshRun();
            Check(UIKit.Font.name=="CampusMobile","Generated Korean pixel font selected");
            Check(UIKit.Font.material.shader.name.Contains("Distance Field"),"Distance field text material selected");
            Check(FontService.MissingGlyphs(UIKit.Font)=="","Korean, numbers and UI symbols covered");
            Check(UIKit.Font.atlasTextures.All(t=>t.filterMode==FilterMode.Bilinear),"Pixel font atlases use bilinear filtering");
            Check(UIKit.Font.fontWeightTable[7].regularTypeface!=null,"Real bold pixel typeface connected");
            int previewWeek=0;
            foreach(var size in new[]{new Vector2Int(844,390),new Vector2Int(1280,720),new Vector2Int(1920,900)})
            {
                SetViewport(size.x,size.y); MobileShellBuilder.PreviewSafeArea=null;
                yield return new WaitForSecondsRealtime(.3f);
                F.Store.Run.week=++previewWeek;
                F.Show(ScreenId.Week,null,false); yield return new WaitForEndOfFrame();
                string prefix=size.x+"x"+size.y;
                var safe=new Rect(0,0,Screen.width,Screen.height);
                Check(Screen.width==size.x && Screen.height==size.y,prefix+" exact viewport");
                Check(Inside(safe,Pixels(F.headerRect)) && Inside(safe,Pixels(F.navRect)),prefix+" HUD and dock inside screen");
                Check(Pixels(F.contentRect).yMin>Pixels(F.navRect).yMax,prefix+" body and bottom dock never overlap");
                var choices=F.Current.body.GetComponentsInChildren<Toggle>();
                Check(choices.Length==3,prefix+" three side-by-side activities");
                foreach(var choice in choices)
                {
                    var bounds=Pixels((RectTransform)choice.transform);
                    Check(bounds.width>=44 && bounds.height>=44,prefix+" touch target >=44px: "+choice.name);
                    Check(Inside(Pixels(F.Current.scroll.viewport),bounds),prefix+" full activity visible without scrolling: "+choice.name);
                    Check(choice.GetComponent<WidgetRefs>().border.type==Image.Type.Sliced && choice.GetComponent<WidgetRefs>().border.sprite!=null,prefix+" generated sliced frame: "+choice.name);
                }
                var confirm=F.Current.footer.GetComponentsInChildren<Button>().Last();
                Check(!confirm.interactable,prefix+" confirm disabled before selection");
                choices.First().isOn=true;
                Check(F.Current.footer.GetComponentsInChildren<Button>().Last().interactable,prefix+" confirm enabled after selection");
                Check(F.navButtons.Count(b=>b.gameObject.activeSelf)==4,prefix+" four primary destinations plus menu");
                foreach(var button in F.navRect.GetComponentsInChildren<Button>())
                    Check(Pixels((RectTransform)button.transform).height>=44,prefix+" dock touch height: "+button.name);
                F.OpenInfo(); yield return new WaitForEndOfFrame();
                Check(F.modal.IsOpen && Inside(safe,Pixels(F.modal.dialog)),prefix+" readable information drawer inside screen");
                F.modal.Close(true); F.OpenMobileMenu();
                Check(F.modal.IsOpen,prefix+" secondary destinations available from menu"); F.modal.Close(true);
                yield return null; yield return new WaitForEndOfFrame();
                Shot("week_"+prefix);
            }
            SetViewport(844,390); yield return new WaitForSecondsRealtime(.3f);
            MobileShellBuilder.PreviewSafeArea=new Rect(44,20,756,370);
            F.Show(ScreenId.Week,null,false); yield return new WaitForEndOfFrame();
            var inset=MobileShellBuilder.PreviewSafeArea.Value;
            Check(Inside(inset,Pixels(F.headerRect)) && Inside(inset,Pixels(F.navRect)) && Inside(inset,Pixels(F.contentRect)),"Notch and home gesture safe area respected");
            Shot("notch_safe_area");
            MobileShellBuilder.PreviewSafeArea=null;
            foreach(var id in new[]{ScreenId.Title,ScreenId.Admission,ScreenId.Schedule,ScreenId.Quests,ScreenId.History,ScreenId.Profile,ScreenId.Portfolio,ScreenId.ResultsIndex})
            {
                F.Show(id,null,false);yield return new WaitForEndOfFrame();
                Check(F.CurrentId==id,"Mobile screen builds: "+id);
                Check(F.Current.titleText.font==UIKit.Font,"Pixel typeface on "+id);
                foreach(var control in F.Current.body.GetComponentsInChildren<Selectable>().Where(c=>c.interactable && !(c is Scrollbar))) Check(Pixels((RectTransform)control.transform).height>=44,"Touch control height >=44px on "+id+": "+control.name);
                Shot(id.ToString().ToLowerInvariant());
            }
            foreach(Activity activity in Enum.GetValues(typeof(Activity)))
            {
                var r=F.Store.Run;var before=new Stats(30,100,0,300000,0);var after=Rules.Apply(before,activity);
                r.stats=after;r.phase=RunPhase.Outcome;r.hasPending=true;
                r.pending=new PendingOutcome{term=1,week=1,activity=activity,label=Rules.ActivityName(activity),resultText=Rules.ResultSentence(activity,before,after),before=before,after=after};
                F.Show(ScreenId.Outcome,null,false);yield return new WaitForEndOfFrame();
                Check(F.contentRect.Find("Fill").GetComponent<Image>().color.a==0,activity+" mobile result remains transparent");
                Check(F.Current.body.GetComponentsInChildren<ActivityDot>().Single().Current=="female:"+ActivityKey.From(activity),activity+" central actor preserved");
                foreach(var tile in F.Current.body.GetComponentsInChildren<RectTransform>().Where(t=>t.name.StartsWith("StatTile_"))) Check(Inside(Pixels(F.Current.scroll.viewport),Pixels(tile)),activity+" essential stat tile visible: "+tile.name);
                Shot("result_"+activity);
                r.phase=RunPhase.Week;r.hasPending=false;F.Show(ScreenId.Week,null,false);
                Check(F.contentRect.Find("Fill").GetComponent<Image>().color.a==1,activity+" choice surface restored");
            }
            F.OpenSettings(F.settingsButton);yield return new WaitForEndOfFrame();
            Check(Inside(new Rect(0,0,Screen.width,Screen.height),Pixels(F.modal.dialog)),"Scrollable settings dialog fits landscape viewport");Shot("settings");F.modal.Close(true);
            Restore();
            foreach(var pair in backup) Check(pair.Value==null?!File.Exists(pair.Key):pair.Value.SequenceEqual(File.ReadAllBytes(pair.Key)),"Original save/settings restored: "+Path.GetFileName(pair.Key));
            F.Store.ReloadFromDisk();F.Show(ScreenId.Title,null,false);
            File.WriteAllLines(Path.Combine(outputDir,"checks.txt"),checks);File.WriteAllText(Path.Combine(outputDir,"complete.txt"),checks.Count.ToString());status="complete";
        }
        void Restore()
        {
            MobileShellBuilder.PreviewSafeArea=null;
            if(restored) return;
            foreach(var pair in backup) if(pair.Value!=null) File.WriteAllBytes(pair.Key,pair.Value);else if(File.Exists(pair.Key)) File.Delete(pair.Key);
            restored=true;
        }
        void OnDestroy() => Restore();
    }
}

#endif
