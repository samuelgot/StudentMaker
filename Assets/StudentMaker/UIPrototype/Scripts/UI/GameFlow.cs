using System;
using System.Collections.Generic;
using System.Linq;
using StudentMaker.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>화면 전환·셸 갱신·키보드·모달 담당. 능력치 변경은 RunStore가 담당.</summary>
    public class GameFlow : MonoBehaviour
    {
        public static GameFlow Instance { get; private set; }

        [Header("Services")]
        public RunStore store;
        public QuestCatalog catalog;
        public UIPrefabLibrary library;

        [Header("Shell")]
        public Canvas canvas;
        public CanvasGroup shellGroup;
        public RectTransform headerRect, navRect, contentRect, contextRect;
        public TMP_Text gameTitle;
        public TMP_Text[] statValues = new TMP_Text[4];
        public Button[] navButtons = new Button[7];
        public Button settingsButton;
        public TMP_Text navLockText;
        public RectTransform screenHost;
        public List<ScreenView> views = new List<ScreenView>();
        public TMP_Text contextTitle, contextTerm;
        public RectTransform contextBody;
        public ScrollRect contextScroll;
        public RectTransform activityRect;
        public ActivityDot activityDot;
        ActivityBackdrop activityBackdrop;

        [Header("Overlay")]
        public ModalHost modal;
        public Toast toast;

        public RunStore Store => store;
        public RectTransform ContextBody => contextBody;
        public ScreenView Current { get; private set; }
        public ScreenId CurrentId => Current ? Current.id : ScreenId.None;
        public QuestCatalog.ImportBatch Staging { get; set; }
        public static bool AdminEnabled => Debug.isDebugBuild || Environment.GetCommandLineArgs().Contains("-admin");

        readonly Stack<(ScreenId id, object payload)> backStack = new Stack<(ScreenId, object)>();
        static readonly ScreenId[] NavTargets =
            { ScreenId.Week, ScreenId.Schedule, ScreenId.Profile, ScreenId.Quests, ScreenId.History, ScreenId.ResultsIndex, ScreenId.Import };
        public static readonly string[] NavLabels = { "메인", "일정표", "내 정보", "퀘스트", "기록", "결과", "데이터 관리" };

        bool busy;
        Vector2 lastCanvasSize = new Vector2(-1, -1);
        public event Action<ScreenId> Shown;

        void Awake()
        {
            if (Instance && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (!store) store = GetComponent<RunStore>() ?? gameObject.AddComponent<RunStore>();
            if (!catalog) catalog = GetComponent<QuestCatalog>() ?? gameObject.AddComponent<QuestCatalog>();
            if (!library) library = GetComponent<UIPrefabLibrary>();
            store.Init(catalog);

            UIKit.Lib = library;
            UIKit.Font = FontService.Resolve(library ? library.font : null);
            UIKit.Scale = store.Settings.fontScalePercent / 100f;

            MobileShellBuilder.Build(this);   // Rebuild legacy serialized shells into the touch layout.
            // The generated camera only clears the background behind the overlay UI.
            var background = Camera.main;
            if (background && background.gameObject.scene == gameObject.scene &&
                background.orthographic && background.clearFlags == CameraClearFlags.SolidColor &&
                !background.targetTexture && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                background.cullingMask = 0;
                background.useOcclusionCulling = false;
                background.allowHDR = false;
                background.allowMSAA = false;
            }
            RefreshViewList();
            activityBackdrop = ActivityBackdrop.Install(this);

            if (EventSystem.current == null) EnsureEventSystem();
            UIKit.ApplyFontAndScale(canvas.transform);
            WireShell();
            foreach (var v in views) v.gameObject.SetActive(false);
            modal.Hide();
            ApplyDisplay(store.Settings);
        }

#if UNITY_EDITOR
        /// <summary>Serialize the same mobile shell for a truthful edit-mode Game View preview.</summary>
        public void RebuildMobileEditorPreview()
        {
            Instance = this;
            if (!store) store = GetComponent<RunStore>() ?? gameObject.AddComponent<RunStore>();
            if (!catalog) catalog = GetComponent<QuestCatalog>() ?? gameObject.AddComponent<QuestCatalog>();
            if (!library) library = GetComponent<UIPrefabLibrary>();
            store.Init(catalog);
            // Edit preview never writes or advances the player's saved run.
            store.Root.hasCurrent = false;
            UIKit.Lib = library;
            UIKit.Font = FontService.Resolve(library ? library.font : null);
            UIKit.Scale = store.Settings.fontScalePercent / 100f;
            MobileShellBuilder.Build(this);
            RefreshViewList();
            activityBackdrop = ActivityBackdrop.Install(this);
            WireShell();
            foreach (var view in views) view.gameObject.SetActive(false);
            modal.Hide();
            Show(ScreenId.Title, null, false);
            UIKit.ApplyFontAndScale(canvas.transform);
            Canvas.ForceUpdateCanvases();
            MobileShellBuilder.Apply(this);
            Canvas.ForceUpdateCanvases();
            foreach (var proxy in canvas.GetComponentsInChildren<PixelFrameProxy>(true)) proxy.RefreshNow();
        }
#endif

        /// <summary>설정 화면의 화면 옵션. 창 모드는 16:9 크기만 쓴다.</summary>
        public static readonly (string key, string label, bool full, int w, int h)[] DisplayOptions =
        {
            ("full", "전체 화면 (모니터 해상도)", true, 0, 0),
            ("w1280", "창 1280 × 720", false, 1280, 720),
            ("w1600", "창 1600 × 900", false, 1600, 900),
            ("w1920", "창 1920 × 1080 (기본)", false, 1920, 1080),
            ("w2560", "창 2560 × 1440", false, 2560, 1440),
        };

        public static void ApplyDisplay(AppSettings s)
        {
            if (Application.isMobilePlatform) { Screen.orientation = ScreenOrientation.AutoRotation; Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true; Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = false; return; }
            if (s.fullscreen)
            {
                var r = Screen.currentResolution;
                Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                int w = s.windowWidth > 0 ? s.windowWidth : 1920;
                int h = s.windowHeight > 0 ? s.windowHeight : 1080;
                Screen.SetResolution(w, h, FullScreenMode.Windowed);
            }
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        /// <summary>장면당 EventSystem 1개. 새 Input System UI 모듈 사용.</summary>
        static void EnsureEventSystem()
        {
            var go = new GameObject("EventSystem", typeof(EventSystem));
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        void Start()
        {
            if (!TitleSceneController.ConsumeStartRequest()) Show(ScreenId.Title, null, false);
            else if (store.HasRun) ResumeRun();
            else Show(ScreenId.Admission, null, false);
        }

        void WireShell()
        {
            for (int i = 0; i < navButtons.Length; i++)
            {
                int idx = i;
                navButtons[i].onClick.RemoveAllListeners();
                navButtons[i].onClick.AddListener(() => Guard(() => NavTo(idx)));
            }
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(OpenMobileMenu);
            navButtons[6].gameObject.SetActive(false);
        }

        void NavTo(int idx)
        {
            var target = NavTargets[idx];
            if (target == ScreenId.Week && store.Run != null)
            {
                ResumeRun(); return;
            }
            Show(target);
        }

        /// <summary>이어하기 → 저장된 진행 단계.</summary>
        public void ResumeRun()
        {
            var r = store.Run;
            if (r == null) { Show(ScreenId.Title); return; }
            backStack.Clear();
            switch (r.phase)
            {
                case RunPhase.Tutorial: Show(ScreenId.Tutorial, null, false); break;
                case RunPhase.Outcome: Show(ScreenId.Outcome, null, false); break;
                case RunPhase.TermResult: Show(ScreenId.Semester, null, false); break;
                default: Show(ScreenId.Week, null, false); break;
            }
        }

        /// <summary>직렬화된 목록은 일부 참조가 null이 될 수 있어, ScreenHost 아래 실제 컴포넌트에서 다시 수집한다.</summary>
        public void RefreshViewList()
        {
            if (screenHost == null) return;
            views = screenHost.GetComponentsInChildren<ScreenView>(true).ToList();
        }

        public ScreenView View(ScreenId id) => views.FirstOrDefault(v => v != null && v.id == id);

        /// <summary>화면 전환만 담당.</summary>
        public void Show(ScreenId id, object payload = null, bool pushBack = true)
        {
            if (id == ScreenId.Settings) { OpenSettings(null); return; }
            if (store != null && store.HasRun) store.SyncDeadlines();   // 마감 지난 진행 퀘스트를 실패로 갱신
            var v = View(id);
            if (v == null) { Debug.LogError("[GameFlow] 화면 없음: " + id); return; }
            if (modal.IsOpen) modal.Close(false);
            if (Current && pushBack && Current != v) backStack.Push((Current.id, Current.Payload));
            if (Current) Current.gameObject.SetActive(false);
            Current = v;
            v.Payload = payload;
            v.gameObject.SetActive(true);
            Rebuild(true);
            v.OnShown();
            Shown?.Invoke(id);
        }

        public bool CanGoBack => backStack.Count > 0;

        public void GoBack(ScreenId fallback = ScreenId.Title)
        {
            if (backStack.Count > 0) { var (id, p) = backStack.Pop(); Show(id, p, false); }
            else Show(fallback, null, false);
        }

        public void ClearBack() => backStack.Clear();

        public void Rebuild() => Rebuild(false);

        void Rebuild(bool resetScroll)
        {
            var v = Current;
            if (!v) return;
            string selName = EventSystem.current && EventSystem.current.currentSelectedGameObject ? EventSystem.current.currentSelectedGameObject.name : null;
            float scrollPos = v.scroll ? v.scroll.verticalNormalizedPosition : 1;
            v.titleText.text = v.Heading;
            UIKit.ClearChildren(v.body);
            v.BuildBody();
            BuildSide(v);
            UIKit.ApplyFontAndScale(v.transform);
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(v.body);
            if (v.scroll) v.scroll.verticalNormalizedPosition = resetScroll ? 1 : scrollPos;
            UpdateShell();
            if (resetScroll || !Reselect(selName)) SelectFirst();
        }

        public void RefreshSide()
        {
            if (!Current) return;
            string selName = EventSystem.current && EventSystem.current.currentSelectedGameObject ? EventSystem.current.currentSelectedGameObject.name : null;
            var selGo = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
            BuildSide(Current);
            UpdateShell();
            if (selGo == null || !selGo.activeInHierarchy) Reselect(selName);
        }

        void BuildSide(ScreenView v)
        {
            UIKit.ClearChildren(v.footer);
            v.BuildFooter();
            UIKit.ClearChildren(contextBody);
            v.BuildContext();
            UIKit.ApplyFontAndScale(v.footer);
            UIKit.ApplyFontAndScale(contextBody);
        }

        bool Reselect(string name)
        {
            if (string.IsNullOrEmpty(name) || EventSystem.current == null) return false;
            var root = modal.IsOpen ? modal.transform : canvas.transform;
            var found = root.GetComponentsInChildren<Selectable>(false).FirstOrDefault(s => s.name == name && s.IsInteractable());
            if (found) { EventSystem.current.SetSelectedGameObject(found.gameObject); return true; }
            return false;
        }

        public void SelectFirst()
        {
            if (EventSystem.current == null || !Current) return;
            var first = Current.body.GetComponentsInChildren<Selectable>(false).FirstOrDefault(s => s.IsInteractable() && s.navigation.mode != Navigation.Mode.None)
                     ?? Current.footer.GetComponentsInChildren<Selectable>(false).FirstOrDefault(s => s.IsInteractable());
            EventSystem.current.SetSelectedGameObject(first ? first.gameObject : null);
        }

        // ── 셸 ──
        public void UpdateShell()
        {
            var v = Current;
            gameTitle.text = "대학생\n키우기";
            var run = store.Run;
            Stats? s = v ? v.HeaderOverride : null;
            bool hide = v && v.HideStats;
            if (s == null && run != null && !hide) s = run.stats;
            statValues[0].text = s.HasValue ? Rules.Gpa(s.Value.gpa10) : "—";
            statValues[1].text = s.HasValue ? s.Value.hp.ToString() : "—";
            statValues[2].text = s.HasValue ? s.Value.stress.ToString() : "—";
            statValues[3].text = s.HasValue ? Rules.Won(s.Value.money) : "—";

            string lockReason = v ? v.NavLockReason : null;
            if (lockReason == null && run == null) lockReason = "진행 중인 회차가 없어 진행 메뉴를 사용할 수 없습니다.";
            for (int i = 0; i < navButtons.Length; i++)
            {
                bool admin = i == 6;
                bool enabled = admin ? (v == null || v.NavLockReason == null) : lockReason == null;
                navButtons[i].interactable = enabled;
                var refs = navButtons[i].GetComponent<WidgetRefs>();
                bool cur = v && NavTargets[i] == v.id;
                refs.border.color = cur ? UIKit.Selected : UIKit.Panel;
                refs.label.text = (cur ? "● " : "") + NavLabels[i];
                refs.label.color = enabled ? UIKit.TitleC : UIKit.Muted;
            }
            navLockText.text = lockReason ?? "";

            contextTitle.text = "안내 / 진행 정보";
            if (v && v.TermOverride != null) contextTerm.text = v.TermOverride;
            else if (run != null)
                contextTerm.text = $"{Rules.TermLabel(run.term)} · {run.week}주차 / {Rules.WeeksPerTerm(run.mode)}주\n{Rules.ModeName(run.mode)} · {run.term}/{Rules.TermCount(run.mode)}학기";
            else contextTerm.text = "진행 중인 회차 없음";
            string activity = v?.ActivityPreview ?? (v && v.id == ScreenId.Outcome ? ActivityKeyFor(run) : ActivityKey.Idle);
            bool showAction = v && v.id == ScreenId.Outcome && run != null && run.hasPending;
            if (activityDot)
            {
                activityDot.PreviewGender = v?.GenderPreview;
                activityDot.SetAnimated(showAction);
                activityDot.Show(activity);
            }
            if (activityBackdrop)
            {
                activityBackdrop.Show(activity);
                activityBackdrop.SetResultPresentation(v && v.id == ScreenId.Outcome && run != null && run.hasPending);
            }
            ApplyResponsive(true);
        }

        /// <summary>확정된 활동이 있는 결과 화면에서만 해당 애니메이션, 그 밖(선택 중·다음 주 이동 후)은 대기.</summary>
        static string ActivityKeyFor(RunState run)
        {
            if (run == null || run.phase != RunPhase.Outcome || !run.hasPending) return ActivityKey.Idle;
            return ActivityKey.From(run.pending.activity);
        }

        const float ShellGap = 20f;        // 안내 패널과 도트 정사각형 사이 간격
        const float MinInfoHeight = 260f;  // 안내 패널이 줄어들 수 있는 최소 높이 (제목 + 몇 줄)
        const float MinSquare = 120f;      // 정사각형 최소 한 변

        void ApplyResponsive(bool force)
        {
            MobileShellBuilder.Apply(this, force);
        }

        public void OpenInfo()
        {
            modal.Open("진행 정보", panel =>
            {
                UIKit.Text(panel, contextTerm.text, 28, UIKit.Selected, true);
                if (CurrentId == ScreenId.Week && store.Run != null) UIKit.Text(panel, Rules.SituationBody(store.Run.term, store.Run.week), 26, UIKit.BodyC);
                foreach (var line in contextBody.GetComponentsInChildren<TMP_Text>(true))
                    if (!string.IsNullOrEmpty(line.text)) UIKit.Text(panel, line.text, 26, line.color, line.fontStyle.HasFlag(FontStyles.Bold));
            }, new (string, Func<bool>, bool)[] { ("닫기", () => true, true) }, MobileShellBuilder.infoButton.gameObject, 0);
        }

        public void OpenMobileMenu()
        {
            modal.Open("캠퍼스 메뉴", panel =>
            {
                bool canNavigate = store.HasRun && Current.NavLockReason == null;
                foreach (int index in new[] { 2, 5, 6 })
                {
                    if (index == 6 && !AdminEnabled) continue;
                    int target = index;
                    UIKit.ActionButton(panel, NavLabels[index], () => { modal.Close(true); NavTo(target); }, false, canNavigate);
                }
                UIKit.ActionButton(panel, "환경 설정", () => { modal.Close(true); OpenSettings(settingsButton); }, false);
                UIKit.ActionButton(panel, "타이틀로", () => { modal.Close(true); Show(ScreenId.Title, null, false); }, false);
            }, new (string, Func<bool>, bool)[] { ("닫기", () => true, true) }, settingsButton.gameObject, 0);
        }

        // ── 입력 ──
        void Update()
        {
            ApplyResponsive(false);
            var kb = Keyboard.current;
            if (kb == null) { KeepSelectedVisible(); return; }
            if (kb.escapeKey.wasPressedThisFrame) Back();
            else if (kb.tabKey.wasPressedThisFrame) MoveFocus(kb.shiftKey.isPressed ? -1 : 1);
            else if ((kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame) && EventSystem.current && EventSystem.current.currentSelectedGameObject == null)
                SelectFirst();
            KeepSelectedVisible();
        }

        public void Back()
        {
            if (modal.IsOpen) { modal.Close(false); return; }
            if (EventSystem.current && EventSystem.current.currentSelectedGameObject is GameObject g && g.GetComponent<TMP_Dropdown>() is TMP_Dropdown dd && dd.IsExpanded) { dd.Hide(); return; }
            if (Current && Current.OnBack()) return;
            if (Current && Current.NavLockReason != null) return;
            if (CanGoBack) GoBack();
        }

        void MoveFocus(int dir)
        {
            if (EventSystem.current == null) return;
            Transform root = modal.IsOpen ? modal.transform : canvas.transform;
            var list = root.GetComponentsInChildren<Selectable>(false)
                .Where(s => s.IsInteractable() && s.navigation.mode != Navigation.Mode.None && (modal.IsOpen || !s.transform.IsChildOf(modal.transform)))
                .ToList();
            if (list.Count == 0) return;
            var cur = EventSystem.current.currentSelectedGameObject;
            int i = cur ? list.FindIndex(s => s.gameObject == cur) : -1;
            i = (i + dir + list.Count) % list.Count;
            EventSystem.current.SetSelectedGameObject(list[i].gameObject);
        }

        GameObject lastVisible;
        void KeepSelectedVisible()
        {
            var es = EventSystem.current;
            if (es == null) return;
            var g = es.currentSelectedGameObject;
            if (g == null || g == lastVisible) return;
            lastVisible = g;
            var sr = g.GetComponentInParent<ScrollRect>();
            if (sr == null || sr.content == null || g.GetComponent<Scrollbar>()) return;
            var item = (RectTransform)g.transform;
            var vp = sr.viewport;
            Canvas.ForceUpdateCanvases();
            var b = RectTransformUtility.CalculateRelativeRectTransformBounds(vp, item);
            float vpTop = vp.rect.yMax, vpBot = vp.rect.yMin;
            float delta = 0;
            if (b.max.y > vpTop) delta = b.max.y - vpTop + 8;
            else if (b.min.y < vpBot) delta = b.min.y - vpBot - 8;
            if (Mathf.Abs(delta) > 0.5f) sr.content.anchoredPosition -= new Vector2(0, delta);
        }

        /// <summary>로딩 중 확인 버튼 중복 입력 방지.</summary>
        public void Guard(UnityAction a)
        {
            if (busy || a == null) return;
            busy = true;
            try { a(); }
            catch (Exception e) { Debug.LogException(e); ShowToast("오류가 발생했습니다: " + e.Message); }
            finally { busy = false; }
        }

        // ── 저장 결과 처리 ──
        /// <summary>OpResult 처리. 저장 실패 시 재시도 모달.</summary>
        public bool Handle(OpResult r, Action retry, Action onOk)
        {
            switch (r)
            {
                case OpResult.Ok: onOk?.Invoke(); return true;
                case OpResult.Rejected: ShowToast(store.LastReject ?? "처리할 수 없습니다."); RefreshSide(); return false;
                default:
                    modal.Confirm("저장 실패", $"저장하지 못해 변경을 되돌렸습니다.\n{SaveService.LastError}\n다시 시도할까요?", "다시 시도", "취소",
                        () => retry?.Invoke(), () => Rebuild());
                    return false;
            }
        }

        public void ShowToast(string msg) { if (toast) toast.Show(msg); Debug.Log("[Toast] " + msg); }

        // ── 설정 모달 (24) ──
        public void OpenSettings(Selectable caller)
        {
            var s = store.Settings;
            int font = s.fontScalePercent;
            int disp = DisplayIndexOf(s);
            modal.Open("환경 설정", bodyRoot =>
            {
                // 토글 그룹은 매번 새 자식 오브젝트에 만든다. 모달 body는 재사용되어 두 번째 열기에서 AddComponent가 null을 반환한다.
                UIKit.Text(bodyRoot, "글자 크기", UIKit.BodySize, UIKit.TitleC, true);
                var fontBox = UIKit.Rect("FontGroup", bodyRoot);
                UIKit.VStack(fontBox, UIKit.RowGap);
                var g = fontBox.gameObject.AddComponent<ToggleGroup>();
                g.allowSwitchOff = false;
                UIKit.ChoiceRow(fontBox, g, "font100", "100% (기본)", null, font == 100, on => { if (on) font = 100; });
                UIKit.ChoiceRow(fontBox, g, "font115", "115% (크게)", null, font == 115, on => { if (on) font = 115; });
                UIKit.Text(bodyRoot, "화면", UIKit.BodySize, UIKit.TitleC, true);
                if (!Application.isMobilePlatform)
                {
                var dg = UIKit.Rect("DisplayGroup", bodyRoot);
                UIKit.VStack(dg, UIKit.RowGap);
                var dgroup = dg.gameObject.AddComponent<ToggleGroup>();
                dgroup.allowSwitchOff = false;
                for (int i = 0; i < DisplayOptions.Length; i++)
                {
                    int cap = i;
                    UIKit.ChoiceRow(dg, dgroup, "disp_" + DisplayOptions[i].key, DisplayOptions[i].label, null, disp == i, on => { if (on) disp = cap; });
                }
                UIKit.Text(bodyRoot, "창 크기는 16:9 기준입니다. 전체 화면은 모니터 해상도를 사용합니다.", UIKit.SubSize, UIKit.Muted);
                }
                else UIKit.Text(bodyRoot, "가로 화면 · 기기 화면과 안전 영역에 자동 맞춤", UIKit.SubSize, UIKit.Muted);
                UIKit.Text(bodyRoot, "설정은 회차와 별도로 저장됩니다. 취소 또는 Esc는 변경을 버립니다.", UIKit.SubSize, UIKit.Muted);
            }, new[]
            {
                ("취소", (Func<bool>)(() => true), false),
                ("적용", (Func<bool>)(() =>
                {
                    var opt = DisplayOptions[Mathf.Clamp(disp, 0, DisplayOptions.Length - 1)];
                    // 전체 화면을 골라도 마지막 창 크기는 보존한다
                    int ww = opt.full ? s.windowWidth : opt.w, wh = opt.full ? s.windowHeight : opt.h;
                    var ns = new AppSettings { fontScalePercent = font, fullscreen = opt.full, windowWidth = ww, windowHeight = wh };
                    if (!store.SaveSettings(ns)) { ShowToast("설정 저장 실패: " + SaveService.LastError); return false; }
                    UIKit.Scale = font / 100f;
                    ApplyDisplay(ns);
                    UIKit.ApplyFontAndScale(canvas.transform);
                    Rebuild();
                    ShowToast($"설정을 적용했습니다 (글자 {font}%, {opt.label}).");
                    return true;
                }), true)
            }, caller ? caller.gameObject : null, 0);
        }

        static int DisplayIndexOf(AppSettings s)
        {
            if (s.fullscreen) return 0;
            for (int i = 1; i < DisplayOptions.Length; i++)
                if (DisplayOptions[i].w == s.windowWidth && DisplayOptions[i].h == s.windowHeight) return i;
            return 3;   // 기본 1920×1080 창 모드
        }
    }
}
