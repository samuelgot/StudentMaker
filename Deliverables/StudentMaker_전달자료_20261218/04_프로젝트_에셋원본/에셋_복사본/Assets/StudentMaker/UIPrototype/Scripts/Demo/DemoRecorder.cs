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
    /// <summary>
    /// 플레이 시연 녹화용. 타이틀 → TXT·XLSX 공고 가져오기·승인 → 퀘스트 수락 → 활동 → 일정 → 종료까지
    /// 실제 버튼 클릭으로 진행하며 화면을 0.1초 간격으로 PNG 저장한다.
    /// 단계마다 markers.txt에 (프레임 번호, 단계 이름, 설명)을 남겨 문서용 캡처를 뽑을 수 있게 한다.
    /// </summary>
    public class DemoRecorder : MonoBehaviour
    {
        public string outputDir = "";      // 프레임 저장 폴더 (StartDemo 전에 지정)
        public string txtPath = "";        // 시연용 TXT 공고 파일
        public string xlsxPath = "";       // 시연용 XLSX 공고 파일
        public bool running;
        public int frames;
        public string lastStep = "";

        float lastShot = -1f;
        readonly List<string> markers = new List<string>();

        public void StartDemo()
        {
            if (running || string.IsNullOrEmpty(outputDir)) return;
            Directory.CreateDirectory(outputDir);
            foreach (var f in Directory.GetFiles(outputDir, "*.png")) File.Delete(f);
            markers.Clear();
            frames = 0; lastShot = -1f;
            StartCoroutine(Run());
        }

        // ── 버튼/토글 도우미 ──
        static string Label(Button b)
        {
            var t = b.GetComponentInChildren<TMP_Text>(true);
            return t == null ? "" : t.text.Replace("● ", "").Trim();
        }

        static Button Btn(string label) =>
            FindObjectsByType<Button>(FindObjectsInactive.Exclude).FirstOrDefault(b => Label(b) == label);

        static Button BtnByName(string name) =>
            FindObjectsByType<Button>(FindObjectsInactive.Exclude).FirstOrDefault(b => b.name == name);

        void Click(string label)
        {
            lastStep = "click " + label;
            var b = Btn(label);
            if (b == null || !b.interactable) { Debug.Log("[demo] skip: " + label); return; }
            b.onClick.Invoke();
        }

        void ClickName(string name)
        {
            lastStep = "click " + name;
            var b = BtnByName(name);
            if (b == null || !b.interactable) { Debug.Log("[demo] skip: " + name); return; }
            b.onClick.Invoke();
        }

        static void SetTog(string name)
        {
            var t = FindObjectsByType<Toggle>(FindObjectsInactive.Exclude).FirstOrDefault(x => x.name == name);
            if (t != null) t.isOn = true;
        }

        static void SetInput(string name, string text)
        {
            var f = FindObjectsByType<TMP_InputField>(FindObjectsInactive.Exclude).FirstOrDefault(x => x.name == name);
            if (f != null) f.text = text;
        }

        static void ScrollBody(float normalized)
        {
            var v = GameFlow.Instance.Current;
            if (v != null && v.scroll != null) v.scroll.verticalNormalizedPosition = normalized;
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

        /// <summary>동작 후 hold초 동안 녹화. mark가 있으면 동작 직후 화면을 문서용 캡처로 표시한다.</summary>
        IEnumerator Step(Action a, float hold, string mark = null, string caption = null)
        {
            try { a(); }
            catch (Exception e) { Debug.LogException(e); }
            if (mark == null) { yield return Hold(hold); yield break; }
            // 화면 갱신 뒤(약 0.5초) 프레임을 캡처 대상으로 기록
            float first = Mathf.Min(0.6f, hold);
            yield return Hold(first);
            markers.Add($"{Math.Max(0, frames - 1)}\t{mark}\t{caption}");
            if (hold > first) yield return Hold(hold - first);
        }

        IEnumerator Run()
        {
            running = true;
            var flow = GameFlow.Instance;
            var st = flow.Store;
            Debug.Log("[demo] start");

            // 1. 타이틀 · 입학 · 튜토리얼
            yield return Step(() => flow.Show(ScreenId.Title, null, false), 2.5f, "01_title", "타이틀 화면");
            yield return Step(() => Click("새 게임"), 0.8f);
            yield return Step(() =>
            {
                SetInput("NameField", "시연");
                SetTog("Choice_goal_Balance"); SetTog("Choice_mode_Standard");
            }, 2.0f, "02_admission", "입학 준비 (이름·목표·모드)");
            yield return Step(() => Click("입학하기"), 1.5f, "03_tutorial", "첫 주 튜토리얼");
            yield return Step(() => Click("다음"), 0.5f);
            yield return Step(() => Click("다음"), 0.5f);
            yield return Step(() => Click("다음"), 0.5f);
            yield return Step(() => Click("시작하기"), 2.0f, "04_week", "주간 메인 (활동 선택)");

            // 2. TXT 공고 가져오기 → 검토 → 원문 대조 → 승인 (SM-DEMO-001)
            yield return Step(() => Click("데이터 관리"), 1.2f, "05_import", "데이터 관리 (관리자 모드)");
            yield return Step(() => { SetTog("Choice_m1"); }, 0.6f);
            yield return Step(() => SetInput("PathField", txtPath), 1.2f, "06_import_txt_path", "TXT 파일 경로 입력");
            yield return Step(() => Click("읽기"), 2.0f, "07_import_txt_read", "TXT 읽기 결과 (3행)");
            yield return Step(() => Click("검토"), 2.2f, "08_review_txt", "검토 화면 (3건 검토 대기)");
            yield return Step(() => ClickName("Row_r2"), 0.6f);
            yield return Step(() =>
            {
                var row = flow.Staging?.rows.FirstOrDefault(r => r.def.id == "SM-DEMO-001");
                if (row != null) flow.Show(ScreenId.Verify, row);
            }, 1.4f, "09_verify", "출처·기한 검증 (원문 대조 확인)");
            yield return Step(() => SetTog("Choice_check"), 1.0f);
            yield return Step(() => Click("게임 반영 승인"), 2.0f, "10_approved_txt", "승인 완료 (SM-DEMO-001)");

            // 3. XLSX 공고 가져오기 → 중복 ID 표시 → 나머지 2건 승인
            yield return Step(() => flow.Show(ScreenId.Import, null, false), 0.6f);
            yield return Step(() => { SetTog("Choice_m1"); }, 0.4f);
            yield return Step(() => SetInput("PathField", xlsxPath), 1.0f);
            yield return Step(() => Click("읽기"), 1.8f, "11_import_xlsx_read", "XLSX 읽기 결과");
            yield return Step(() => Click("검토"), 2.5f, "12_review_xlsx", "XLSX 검토 (001은 이미 승인된 중복 ID)");
            foreach (var id in new[] { "SM-DEMO-002", "SM-DEMO-003" })
            {
                var cap = id;
                yield return Step(() =>
                {
                    var row = flow.Staging?.rows.FirstOrDefault(r => r.def.id == cap);
                    if (row != null) flow.Show(ScreenId.Verify, row);
                }, 0.9f);
                yield return Step(() => SetTog("Choice_check"), 0.5f);
                yield return Step(() => Click("게임 반영 승인"), 1.0f);
            }
            yield return Step(() => { }, 1.2f, "13_review_all_approved", "검토 화면 (승인됨 표시)");

            // 4. 퀘스트 목록 → 상세 → 수락
            yield return Step(() => Click("퀘스트"), 2.2f, "14_quests", "학생지원 활동 목록 (승인된 공고 반영)");
            yield return Step(() => ClickName("Row_q_SM-DEMO-003"), 0.6f);
            yield return Step(() => Click("상세 보기"), 2.2f, "15_quest_detail", "퀘스트 상세 (분류·대상·기한·목표·출처)");
            yield return Step(() => Click("퀘스트 수락"), 1.2f);
            yield return Step(() => ClickName("Row_q_SM-DEMO-002"), 0.5f);
            yield return Step(() => Click("상세 보기"), 0.8f);
            yield return Step(() => Click("퀘스트 수락"), 1.8f, "16_quests_accepted", "수락 후 목록 (진행 중 0/3, 0/1)");

            // 5. 활동 확정 → 결과 (진행도·완료) → 다음 주
            yield return Step(() => Click("메인"), 0.8f);
            yield return Step(() => SetTog("Choice_act_Study"), 1.4f, "17_week_select", "공부 선택 (예상 변화 표시)");
            yield return Step(() => Click("선택하기"), 2.8f, "18_outcome", "선택 결과 (퀘스트 완료 · 공부 애니메이션)");
            yield return Step(() => Click("다음 주 진행"), 0.8f);

            // 6. 일정표 (마감 일정) → 퀘스트 진행 상태
            yield return Step(() => Click("일정표"), 1.0f);
            yield return Step(() => ScrollBody(0f), 2.6f, "19_schedule_deadlines", "일정표 · 퀘스트 마감 일정 (실제 날짜 기준)");
            yield return Step(() => Click("퀘스트"), 2.4f, "20_quests_progress", "퀘스트 진행 상태 (완료 · 진행 중 1/3)");

            // 7. 타이틀 → 종료
            yield return Step(() => flow.Show(ScreenId.Title, null, false), 1.2f);
            yield return Step(() => Click("종료"), 1.6f, "21_quit_confirm", "종료 확인");
            File.WriteAllLines(Path.Combine(outputDir, "markers.txt"), markers);
            Debug.Log("[demo] finished frames=" + frames);
            running = false;
            yield return Step(() => Click("종료"), 0.5f);
        }
    }
}
