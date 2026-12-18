using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>공통 셸(Header/Nav/Content/Context/Overlay/Toast)과 화면별 View 골격 생성. Editor 생성기와 런타임 폴백이 공유.</summary>
    public static class ShellBuilder
    {
        public static readonly (ScreenId id, Type type)[] Registry =
        {
            (ScreenId.Title, typeof(TitleView)), (ScreenId.Admission, typeof(AdmissionView)), (ScreenId.Tutorial, typeof(TutorialView)),
            (ScreenId.Week, typeof(WeekView)), (ScreenId.Schedule, typeof(ScheduleView)), (ScreenId.Outcome, typeof(OutcomeView)),
            (ScreenId.Quests, typeof(QuestsView)), (ScreenId.Scholarship, typeof(ScholarshipView)), (ScreenId.Career, typeof(CareerView)),
            (ScreenId.Contest, typeof(ContestView)), (ScreenId.Import, typeof(ImportView)), (ScreenId.Review, typeof(ReviewView)),
            (ScreenId.Verify, typeof(VerifyView)), (ScreenId.LinkedQuest, typeof(LinkedQuestView)), (ScreenId.Semester, typeof(SemesterView)),
            (ScreenId.Ending, typeof(EndingView)), (ScreenId.Final, typeof(FinalView)), (ScreenId.Portfolio, typeof(PortfolioView)),
            (ScreenId.History, typeof(HistoryView)), (ScreenId.Collection, typeof(CollectionView)), (ScreenId.Replay, typeof(ReplayView)),
            (ScreenId.Profile, typeof(ProfileView)), (ScreenId.ResultsIndex, typeof(ResultsIndexView)),
        };

        public static void Build(GameFlow flow, Transform canvasRoot)
        {
            Canvas canvas = canvasRoot ? canvasRoot.GetComponent<Canvas>() : null;
            if (canvas == null)
            {
                var cgo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                cgo.layer = 5;
                canvas = cgo.GetComponent<Canvas>();
            }
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>() ?? canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            if (!canvas.GetComponent<GraphicRaycaster>()) canvas.gameObject.AddComponent<GraphicRaycaster>();
            UIKit.ClearChildren(canvas.transform);
            flow.canvas = canvas;
            var root = (RectTransform)canvas.transform;

            // 배경
            var bg = UIKit.Rect("Background", root); UIKit.Stretch(bg); UIKit.Img(bg, UIKit.Bg);

            // Shell
            var shell = UIKit.Rect("Shell", root); UIKit.Stretch(shell);
            flow.shellGroup = shell.gameObject.AddComponent<CanvasGroup>();

            // Header (32,24,1856,116)
            var header = UIKit.Framed(shell, "Header", UIKit.Panel, UIKit.BorderC, out _, out _);
            header.anchorMin = new Vector2(0, 1); header.anchorMax = new Vector2(1, 1); header.pivot = new Vector2(0.5f, 1);
            header.offsetMin = new Vector2(32, -140); header.offsetMax = new Vector2(-32, -24);
            flow.headerRect = header;
            var hl = UIKit.HStack(header, 24, 0, TextAnchor.MiddleLeft, false);
            hl.padding = new RectOffset(32, 32, 12, 12);
            flow.gameTitle = UIKit.Text(header, "대학생 키우기", UIKit.TitleSize, UIKit.TitleC, true, TextAlignmentOptions.MidlineLeft, "GameTitle");
            UIKit.LE(flow.gameTitle, -1, -1, 340, 340, 0);
            var strip = UIKit.Rect("StatStrip", header);
            UIKit.HStack(strip, 16, 0, TextAnchor.MiddleLeft, true);
            UIKit.LE(strip, -1, -1, 400, -1, 1);
            string[] labels = { "학점", "체력", "스트레스", "돈" };
            flow.statValues = new TMP_Text[4];
            for (int i = 0; i < 4; i++)
            {
                var cell = UIKit.StatCell(strip, labels[i], "—");
                UIKit.LE(cell, -1, -1, 100, -1, 1);
                flow.statValues[i] = cell.sub;
            }

            // Nav (32,160,248,888)
            var nav = UIKit.Framed(shell, "Nav", UIKit.Panel, UIKit.BorderC, out _, out _);
            nav.anchorMin = new Vector2(0, 0); nav.anchorMax = new Vector2(0, 1); nav.pivot = new Vector2(0, 1);
            nav.offsetMin = new Vector2(32, 32); nav.offsetMax = new Vector2(32 + 248, -160);
            flow.navRect = nav;
            var nv = UIKit.VStack(nav, 6, 12);
            var navButtons = UIKit.Rect("NavButtons", nav);
            UIKit.VStack(navButtons, 6);
            flow.navButtons = new Button[GameFlow.NavLabels.Length];
            for (int i = 0; i < GameFlow.NavLabels.Length; i++) flow.navButtons[i] = UIKit.NavButton(navButtons, GameFlow.NavLabels[i]);
            var spacer = UIKit.Rect("Spacer", nav); UIKit.LE(spacer, 0, 0, -1, -1, -1, 1);
            flow.navLockText = UIKit.Text(nav, "", UIKit.SubSize - 2, UIKit.Muted, false, TextAlignmentOptions.TopLeft, "LockReason");
            flow.settingsButton = UIKit.NavButton(nav, "설정");
            flow.settingsButton.name = "Nav_Settings";

            // Content (300,160,1156,888)
            var content = UIKit.Framed(shell, "Content", UIKit.Panel, UIKit.BorderC, out _, out _);
            content.anchorMin = Vector2.zero; content.anchorMax = Vector2.one;
            content.offsetMin = new Vector2(300, 32); content.offsetMax = new Vector2(-(412 + 32 + 20), -160);
            flow.contentRect = content;
            var host = UIKit.Rect("ScreenHost", content); UIKit.Stretch(host);
            flow.screenHost = host;
            flow.views = new List<ScreenView>();
            foreach (var (id, type) in Registry)
            {
                var vrt = UIKit.Rect($"View_{(int)id:00}_{id}", host); UIKit.Stretch(vrt);
                var view = (ScreenView)vrt.gameObject.AddComponent(type);
                view.id = id;
                var title = UIKit.Text(vrt, id.ToString(), UIKit.TitleSize, UIKit.TitleC, true, TextAlignmentOptions.MidlineLeft, "Title");
                var trt = (RectTransform)title.transform;
                trt.anchorMin = new Vector2(0, 1); trt.anchorMax = new Vector2(1, 1); trt.pivot = new Vector2(0.5f, 1);
                trt.offsetMin = new Vector2(32, -32 - 68); trt.offsetMax = new Vector2(-32, -32);
                view.titleText = title;
                var line = UIKit.Rect("Rule", vrt);
                line.anchorMin = new Vector2(0, 1); line.anchorMax = new Vector2(1, 1);
                line.offsetMin = new Vector2(32, -32 - 68 - 2); line.offsetMax = new Vector2(-32, -32 - 68);
                UIKit.Img(line, UIKit.BorderC);
                var sr = UIKit.Scroll(vrt, "Body", out var bodyContent, UIKit.RowGap, 0);
                UIKit.Stretch((RectTransform)sr.transform, 32, 32 + 68 + 16, 18, 32 + 88);
                view.scroll = sr; view.body = bodyContent;
                var footer = UIKit.Rect("Footer", vrt);
                footer.anchorMin = new Vector2(0, 0); footer.anchorMax = new Vector2(1, 0); footer.pivot = new Vector2(0.5f, 0);
                footer.offsetMin = new Vector2(32, 16); footer.offsetMax = new Vector2(-32, 16 + 72);
                UIKit.HStack(footer, 12, 0, TextAnchor.MiddleRight);
                view.footer = footer;
                vrt.gameObject.SetActive(false);
                flow.views.Add(view);
            }

            // Context: 오른쪽 열 위쪽 '안내 / 진행 정보' (아래는 활동 도트 정사각형 위까지)
            // 크기·위치는 GameFlow.ApplyResponsive가 화면 높이에 맞춰 다시 계산한다.
            var ctx = UIKit.Framed(shell, "Context", UIKit.Panel, UIKit.BorderC, out _, out _);
            ctx.anchorMin = new Vector2(1, 0); ctx.anchorMax = new Vector2(1, 1); ctx.pivot = new Vector2(1, 1);
            ctx.offsetMin = new Vector2(-(32 + 412), 32 + 412 + 20); ctx.offsetMax = new Vector2(-32, -160);
            flow.contextRect = ctx;

            // ActivityDot: 오른쪽 열 아래 고정 1:1 정사각형 (활동 상태 애니메이션)
            var dotPanel = UIKit.Framed(shell, "ActivityDot", UIKit.Panel, UIKit.BorderC, out _, out _);
            dotPanel.anchorMin = dotPanel.anchorMax = new Vector2(1, 0); dotPanel.pivot = new Vector2(1, 0);
            dotPanel.anchoredPosition = new Vector2(-32, 32); dotPanel.sizeDelta = new Vector2(412, 412);
            flow.activityRect = dotPanel;
            var dotSprite = UIKit.Rect("Sprite", dotPanel); UIKit.Stretch(dotSprite, 24, 24, 24, 24);
            var dotImg = dotSprite.gameObject.AddComponent<Image>();
            dotImg.color = Color.white; dotImg.preserveAspect = true; dotImg.raycastTarget = false;
            var dot = dotSprite.gameObject.AddComponent<ActivityDot>();
            dot.image = dotImg;
            flow.activityDot = dot;
            flow.contextTitle = UIKit.Text(ctx, "안내 / 진행 정보", 32, UIKit.TitleC, true, TextAlignmentOptions.TopLeft, "ContextTitle");
            var ctt = (RectTransform)flow.contextTitle.transform;
            ctt.anchorMin = new Vector2(0, 1); ctt.anchorMax = new Vector2(1, 1); ctt.pivot = new Vector2(0.5f, 1);
            ctt.offsetMin = new Vector2(24, -24 - 44); ctt.offsetMax = new Vector2(-24, -24);
            flow.contextTerm = UIKit.Text(ctx, "", UIKit.SubSize, UIKit.Selected, true, TextAlignmentOptions.TopLeft, "Term");
            var ctr = (RectTransform)flow.contextTerm.transform;
            ctr.anchorMin = new Vector2(0, 1); ctr.anchorMax = new Vector2(1, 1); ctr.pivot = new Vector2(0.5f, 1);
            ctr.offsetMin = new Vector2(24, -24 - 44 - 76); ctr.offsetMax = new Vector2(-24, -24 - 48);
            var csr = UIKit.Scroll(ctx, "ScrollView", out var cbody, 10, 0);
            UIKit.Stretch((RectTransform)csr.transform, 24, 24 + 44 + 84, 10, 24);
            flow.contextScroll = csr; flow.contextBody = cbody;

            // Overlay / ModalHost
            var overlay = UIKit.Rect("Overlay", root); UIKit.Stretch(overlay);
            var modalRt = UIKit.Rect("ModalHost", overlay); UIKit.Stretch(modalRt);
            UIKit.Img(modalRt, new Color(0.08f, 0.12f, 0.18f, 0.55f), true);
            var modal = modalRt.gameObject.AddComponent<ModalHost>();
            var dlg = UIKit.Framed(modalRt, "Dialog", UIKit.Panel, UIKit.Selected, out _, out _, 3);
            dlg.anchorMin = dlg.anchorMax = new Vector2(0.5f, 0.5f); dlg.pivot = new Vector2(0.5f, 0.5f);
            dlg.sizeDelta = new Vector2(760, 400);
            UIKit.VStack(dlg, 16, 36);
            dlg.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            modal.title = UIKit.Text(dlg, "", UIKit.TitleSize - 4, UIKit.TitleC, true, TextAlignmentOptions.TopLeft, "DialogTitle");
            modal.body = UIKit.Rect("DialogBody", dlg); UIKit.VStack(modal.body, 12);
            modal.buttons = UIKit.Rect("DialogButtons", dlg); UIKit.HStack(modal.buttons, 12, 0, TextAnchor.MiddleRight);
            UIKit.LE(modal.buttons, 72, 72);
            modal.dialog = dlg;
            modal.shellGroup = flow.shellGroup;
            flow.modal = modal;
            modalRt.gameObject.SetActive(false);

            // Toast
            var toastRt = UIKit.Framed(root, "Toast", UIKit.TitleC, UIKit.TitleC, out _, out _);
            // 하단 CTA 버튼을 가리지 않도록 헤더 아래 상단 중앙에 표시
            toastRt.anchorMin = toastRt.anchorMax = new Vector2(0.5f, 1); toastRt.pivot = new Vector2(0.5f, 1);
            toastRt.anchoredPosition = new Vector2(0, -150); toastRt.sizeDelta = new Vector2(900, 64);
            var hlay = UIKit.HStack(toastRt, 0, 0, TextAnchor.MiddleCenter, true); hlay.padding = new RectOffset(24, 24, 14, 14);
            var fitter = toastRt.gameObject.AddComponent<ContentSizeFitter>(); fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var toast = toastRt.gameObject.AddComponent<Toast>();
            toast.label = UIKit.Text(toastRt, "", UIKit.SubSize, Color.white, false, TextAlignmentOptions.Center, "Message");
            toast.group = toastRt.gameObject.AddComponent<CanvasGroup>();
            toast.group.blocksRaycasts = false; toast.group.interactable = false;
            flow.toast = toast;
            toastRt.gameObject.SetActive(false);
        }
    }
}
