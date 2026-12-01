using System;
using System.Collections;
using System.IO;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>
    /// 플레이 시연 녹화용. 타이틀 → 졸업 엔딩 → 재도전 → 종료까지 실제 버튼 클릭으로 진행하며
    /// 화면을 0.1초 간격으로 PNG 저장한다. 프레임은 ffmpeg로 mp4로 묶는다.
    /// </summary>
    public class DemoRecorder : MonoBehaviour
    {
        public string outputDir = "C:/Users/USER/AppData/Local/Temp/claude/d6938f15b98fc7f8/85b30737-34b8-4fc7-a092-7b14046c864e/scratchpad/demo_frames";
        public bool running;
        public int frames;
        public string lastStep = "";

        float lastShot = -1f;

        public void StartDemo()
        {
            if (running) return;
            Directory.CreateDirectory(outputDir);
            foreach (var f in Directory.GetFiles(outputDir, "*.png")) File.Delete(f);
            frames = 0; lastShot = -1f;
            StartCoroutine(Run());
        }

        // ── 버튼/토글 도우미 ──
        static string Label(Button b)
        {
            var t = b.GetComponentInChildren<TMP_Text>(true);
            return t == null ? "" : t.text.Replace("● ", "").Trim();
        }

        static Button Btn(string label)
        {
            foreach (var b in FindObjectsByType<Button>(FindObjectsInactive.Exclude))
                if (Label(b) == label) return b;
            return null;
        }

        void Click(string label)
        {
            lastStep = "click " + label;
            var b = Btn(label);
            if (b == null || !b.interactable) { Debug.Log("[demo] skip: " + label); return; }
            b.onClick.Invoke();
        }

        static void SetTog(string name)
        {
            var t = FindObjectsByType<Toggle>(FindObjectsInactive.Exclude).FirstOrDefault(x => x.name == name);
            if (t != null) t.isOn = true;
        }

        // ── 프레임 저장 ──
        IEnumerator Hold(float seconds)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end)
            {
                yield return new WaitForEndOfFrame();
                if (Time.realtimeSinceStartup - lastShot >= 0.1f)
                {
                    lastShot = Time.realtimeSinceStartup;
                    ScreenCapture.CaptureScreenshot($"{outputDir}/f_{frames:D5}.png");
                    frames++;
                }
            }
        }

        IEnumerator Step(Action a, float hold)
        {
            try { a(); }
            catch (Exception e) { Debug.LogException(e); }
            yield return Hold(hold);
        }

        IEnumerator Run()
        {
            running = true;
            var flow = GameFlow.Instance;
            var st = flow.Store;
            st.ResetAll();
            Debug.Log("[demo] start");

            yield return Step(() => flow.Show(ScreenId.Title, null, false), 3.0f);
            yield return Step(() => Click("설정"), 2.0f);
            yield return Step(() => Click("취소"), 1.0f);
            yield return Step(() => Click("새 게임"), 1.0f);
            yield return Step(() =>
            {
                var nf = GameObject.Find("NameField")?.GetComponent<TMP_InputField>();
                if (nf) nf.text = "테스트";
                SetTog("Choice_goal_Balance"); SetTog("Choice_mode_Standard");
            }, 2.5f);
            yield return Step(() => Click("입학하기"), 1.0f);
            yield return Step(() => Click("다음"), 1.0f);
            yield return Step(() => Click("다음"), 1.0f);
            yield return Step(() => Click("다음"), 1.0f);
            yield return Step(() => Click("시작하기"), 1.5f);

            for (int w = 0; w < 3; w++)
            {
                yield return Step(() => SetTog("Choice_act_Study"), 1.0f);
                yield return Step(() => Click("선택하기"), 2.0f);
                yield return Step(() => Click("다음 주 진행"), 0.8f);
            }

            yield return Step(() => Click("퀘스트"), 1.5f);
            yield return Step(() => GameObject.Find("Row_q_" + QuestCatalog.SampleScholarshipId)?.GetComponent<Button>()?.onClick.Invoke(), 1.2f);
            yield return Step(() => Click("상세 보기"), 1.5f);
            yield return Step(() => SetTog("Choice_A"), 1.0f);
            yield return Step(() => Click("퀘스트 수락"), 1.5f);
            yield return Step(() => Click("메인"), 1.0f);

            yield return Step(() => FastForward(1), 3.5f);
            yield return Step(() => Click("다음 학기"), 1.0f);
            yield return Step(() => FastForward(8), 3.0f);

            yield return Step(() => Click("졸업 엔딩"), 1.0f);
            yield return Step(() => Click("최종 결과 보기"), 3.0f);
            yield return Step(() => Click("포트폴리오 보기"), 3.0f);
            yield return Step(() => Click("이전 기록 비교"), 1.0f);
            yield return Step(() => Click("엔딩 도감"), 2.0f);
            yield return Step(() => Click("다시 플레이"), 2.0f);
            yield return Step(() => Click("새 게임"), 1.5f);
            yield return Step(() => Click("타이틀로"), 2.0f);
            yield return Step(() => Click("종료"), 2.0f);
            yield return Step(() => Click("종료"), 1.0f);

            Debug.Log("[demo] finished frames=" + frames);
            running = false;
        }

        /// <summary>해당 학기 끝까지 상태만 빠르게 진행하고 학기 결과 화면을 보여준다.</summary>
        void FastForward(int untilTerm)
        {
            var flow = GameFlow.Instance;
            var st = flow.Store;
            int guard = 0;
            while (guard++ < 2000 && st.HasRun && !(st.Run.phase == RunPhase.TermResult && st.Run.term == untilTerm))
            {
                if (st.Run.phase == RunPhase.TermResult) { st.NextTerm(); continue; }
                st.CommitActivity(st.Run.stats.hp < 50 ? Activity.Rest : Activity.Study);
                st.NextWeek();
            }
            flow.Show(ScreenId.Semester, null, false);
        }
    }
}
