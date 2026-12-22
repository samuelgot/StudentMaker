using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>Landscape-first touch shell. Design height 720, safe area, persistent bottom dock.</summary>
    public static class MobileShellBuilder
    {
        public static RectTransform safeRoot;
        public static Button infoButton;
        public static RectTransform rightHeader;
#if UNITY_EDITOR
        public static Rect? PreviewSafeArea;
#endif
        public static void Build(GameFlow flow)
        {
            if (!flow.canvas)
            {
                var go = new GameObject("MobileCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                flow.canvas = go.GetComponent<Canvas>();
            }
            var canvas = flow.canvas;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = true;
            var scaler = canvas.GetComponent<CanvasScaler>() ?? canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 1;
            if (!canvas.GetComponent<GraphicRaycaster>()) canvas.gameObject.AddComponent<GraphicRaycaster>();
            UIKit.ClearChildren(canvas.transform);
            var bg = UIKit.Rect("Background", canvas.transform); UIKit.Stretch(bg); UIKit.Img(bg, UIKit.Bg);
            safeRoot = UIKit.Rect("SafeArea", canvas.transform); UIKit.Stretch(safeRoot);
            var shell = UIKit.Rect("Shell", safeRoot); UIKit.Stretch(shell);
            flow.shellGroup = shell.gameObject.AddComponent<CanvasGroup>();

            var header = UIKit.Framed(shell, "Header", UIKit.Panel, UIKit.BorderC, out _, out _);
            flow.headerRect = header;
            UIKit.HStack(header, 12, 14, TextAnchor.MiddleLeft, true);
            // Keep the reference for old screen controllers; no title occupies in-game HUD space.
            flow.gameTitle = UIKit.Text(shell, "", 28, UIKit.TitleC, true);
            flow.gameTitle.gameObject.SetActive(false);
            flow.statValues = new TMP_Text[4];
            var labels = new[] { "학점", "체력", "스트레스", "자금" };
            var symbols = new[] { "gpa", "health", "stress", "money" };
            for (int i = 0; i < 4; i++)
            {
                var cell = UIKit.Rect("Stat_" + symbols[i], header);
                UIKit.HStack(cell, 8, 0, TextAnchor.MiddleLeft);
                UIKit.LE(cell, -1, -1, 0, 0, 1);
                PixelIcons.Add(cell, symbols[i], 52);
                var words = UIKit.Rect("Values", cell); UIKit.VStack(words, 1, 0, TextAnchor.MiddleLeft);
                UIKit.LE(words, -1, -1, 80, -1, 1);
                UIKit.Text(words, labels[i], 22, UIKit.Muted);
                flow.statValues[i] = UIKit.Text(words, "—", 30, UIKit.TitleC, true);
                flow.statValues[i].textWrappingMode = TextWrappingModes.NoWrap;
            }
            rightHeader = UIKit.Framed(shell, "CharacterHeader", UIKit.Panel, UIKit.BorderC, out _, out _);
            UIKit.HStack(rightHeader, 0, 8, TextAnchor.MiddleCenter, true);
            infoButton = UIKit.ActionButton(rightHeader, "진행 정보", () => flow.OpenInfo(), false);
            UIKit.LE(infoButton, 84, 84, 220, -1, 1);

            var dock = UIKit.Framed(shell, "TouchDock", UIKit.Panel, UIKit.BorderC, out _, out _);
            flow.navRect = dock;
            UIKit.HStack(dock, 12, 10, TextAnchor.MiddleCenter, true);
            flow.navButtons = new Button[GameFlow.NavLabels.Length];
            for (int i = 0; i < flow.navButtons.Length; i++)
            {
                var button = UIKit.NavButton(dock, GameFlow.NavLabels[i]);
                flow.navButtons[i] = button;
                UIKit.LE(button, 88, 88, 90, -1, 1);
                button.GetComponent<WidgetRefs>().label.alignment = TextAlignmentOptions.Center;
                if (i == 0) PixelIcons.Decorate(button, "home");
                else if (i == 1) PixelIcons.Decorate(button, "schedule");
                else if (i == 3) PixelIcons.Decorate(button, "quests");
                else if (i == 4) PixelIcons.Decorate(button, "history");
                button.gameObject.SetActive(i == 0 || i == 1 || i == 3 || i == 4);
            }
            flow.settingsButton = UIKit.NavButton(dock, "메뉴");
            UIKit.LE(flow.settingsButton, 88, 88, 100, -1, 1);
            flow.settingsButton.GetComponent<WidgetRefs>().label.alignment = TextAlignmentOptions.Center;
            PixelIcons.Decorate(flow.settingsButton, "menu");
            flow.navLockText = UIKit.Text(shell, "", 20, UIKit.Muted);
            flow.navLockText.gameObject.SetActive(false);

            var content = UIKit.Framed(shell, "Content", UIKit.Panel, UIKit.BorderC, out _, out _);
            flow.contentRect = content;
            var host = UIKit.Rect("ScreenHost", content); UIKit.Stretch(host); flow.screenHost = host;
            flow.views = new List<ScreenView>();
            foreach (var entry in ShellBuilder.Registry)
            {
                var root = UIKit.Rect("View_" + entry.id, host); UIKit.Stretch(root);
                var view = (ScreenView)root.gameObject.AddComponent(entry.type); view.id = entry.id;
                var titlePlate = UIKit.Framed(root,"TitlePlate",UIKit.Panel,UIKit.BorderC,out _,out _);
                titlePlate.anchorMin = new Vector2(0,1); titlePlate.anchorMax = Vector2.one;
                titlePlate.offsetMin = new Vector2(18,-64); titlePlate.offsetMax = new Vector2(-18,-8);
                titlePlate.gameObject.SetActive(entry.id == ScreenId.Outcome);
                view.titleText = UIKit.Text(root, entry.id.ToString(), 36, UIKit.TitleC, true, TextAlignmentOptions.MidlineLeft, "Title");
                var title = (RectTransform)view.titleText.transform;
                title.anchorMin = new Vector2(0,1); title.anchorMax = Vector2.one;
                title.offsetMin = new Vector2(24,-64); title.offsetMax = new Vector2(-24,-10);
                view.scroll = UIKit.Scroll(root, "Body", out var body, 10, 0);
                UIKit.Stretch((RectTransform)view.scroll.transform, 24, 70, 18, 102);
                view.body = body;
                view.footer = UIKit.Rect("Footer", root);
                view.footer.anchorMin = Vector2.zero; view.footer.anchorMax = new Vector2(1,0);
                view.footer.offsetMin = new Vector2(20,12); view.footer.offsetMax = new Vector2(-20,96);
                UIKit.HStack(view.footer, 12, 0, TextAnchor.MiddleRight);
                root.gameObject.SetActive(false); flow.views.Add(view);
            }

            var portrait = UIKit.Framed(shell, "ActivityDot", UIKit.Panel, UIKit.BorderC, out _, out _);
            flow.activityRect = portrait;
            var actor = UIKit.Rect("Sprite", portrait); UIKit.Stretch(actor, 14, 38, 14, 14);
            var actorImage = actor.gameObject.AddComponent<Image>(); actorImage.raycastTarget = false;
            flow.activityDot = actor.gameObject.AddComponent<ActivityDot>(); flow.activityDot.image = actorImage;
            var tag = UIKit.Text(portrait, "CAMPUS LIFE", 18, UIKit.Muted, true, TextAlignmentOptions.Center);
            UIKit.TopLeft((RectTransform)tag.transform, 12, 10, 230, 26);

            // Context is populated as before, but read from the information drawer instead of a narrow third column.
            flow.contextRect = UIKit.Rect("ContextData", shell);
            flow.contextTitle = UIKit.Text(flow.contextRect, "진행 정보", 28);
            flow.contextTerm = UIKit.Text(flow.contextRect, "", 24);
            flow.contextScroll = UIKit.Scroll(flow.contextRect, "ContextScroll", out var ctx);
            flow.contextBody = ctx; flow.contextRect.gameObject.SetActive(false);

            var overlay = UIKit.Rect("Overlay", safeRoot); UIKit.Stretch(overlay);
            var modalRoot = UIKit.Rect("ModalHost", overlay); UIKit.Stretch(modalRoot);
            UIKit.Img(modalRoot, new Color(.04f,.08f,.14f,.76f), true);
            var modal = modalRoot.gameObject.AddComponent<ModalHost>();
            var dialog = UIKit.Framed(modalRoot, "Dialog", UIKit.Panel, UIKit.Selected, out _, out _);
            dialog.anchorMin = dialog.anchorMax = new Vector2(.5f,.5f); dialog.sizeDelta = new Vector2(900,640);
            modal.dialog = dialog;
            modal.title = UIKit.Text(dialog, "", 34, UIKit.TitleC, true);
            UIKit.TopLeft((RectTransform)modal.title.transform, 24,18,852,48);
            var sr = UIKit.Scroll(dialog, "ModalScroll", out var modalBody);
            UIKit.Stretch((RectTransform)sr.transform, 24,84,24,112); modal.body = modalBody;
            modal.buttons = UIKit.Rect("DialogButtons", dialog);
            modal.buttons.anchorMin = Vector2.zero; modal.buttons.anchorMax = new Vector2(1,0);
            modal.buttons.offsetMin = new Vector2(24,16); modal.buttons.offsetMax = new Vector2(-24,100);
            UIKit.HStack(modal.buttons, 16, 0, TextAnchor.MiddleRight);
            modal.shellGroup = flow.shellGroup; flow.modal = modal; modalRoot.gameObject.SetActive(false);

            var toastRoot = UIKit.Framed(safeRoot, "Toast", UIKit.TitleC, UIKit.TitleC, out _, out _);
            toastRoot.anchorMin = toastRoot.anchorMax = new Vector2(.5f,1); toastRoot.pivot = new Vector2(.5f,1);
            toastRoot.anchoredPosition = new Vector2(0,-108); toastRoot.sizeDelta = new Vector2(800,66);
            var toast = toastRoot.gameObject.AddComponent<Toast>();
            toast.label = UIKit.Text(toastRoot, "", 26, Color.white, false, TextAlignmentOptions.Center);
            UIKit.Stretch((RectTransform)toast.label.transform, 16,8,16,8);
            toast.group = toastRoot.gameObject.AddComponent<CanvasGroup>(); toast.group.blocksRaycasts = false;
            flow.toast = toast; toastRoot.gameObject.SetActive(false);
            Apply(flow);
        }

        static RectTransform layoutRoot;
        static Rect lastSafe;
        static Vector2Int lastScreen;
        static Vector2 lastSize;

        public static void Apply(GameFlow flow, bool force = true)
        {
            if (!safeRoot) return;
            var safe = Screen.safeArea;
#if UNITY_EDITOR
            if (PreviewSafeArea.HasValue) safe = PreviewSafeArea.Value;
#endif
            var screen = new Vector2Int(Screen.width, Screen.height);
            if (screen.x <= 0 || screen.y <= 0) return;
            // CanvasScaler can resize the canvas a frame after the display changes.
            if (!force && layoutRoot == safeRoot && lastScreen == screen &&
                lastSafe.Equals(safe) && lastSize.Equals(safeRoot.rect.size)) return;
            layoutRoot = safeRoot;
            lastScreen = screen;
            lastSafe = safe;
            safeRoot.anchorMin = new Vector2(safe.xMin/screen.x, safe.yMin/screen.y);
            safeRoot.anchorMax = new Vector2(safe.xMax/screen.x, safe.yMax/screen.y);
            safeRoot.offsetMin = safeRoot.offsetMax = Vector2.zero;
            lastSize = safeRoot.rect.size;
            Anchor(flow.headerRect, new Vector2(0,1), Vector2.one, new Vector2(16,-112), new Vector2(-292,-12));
            Anchor(rightHeader, new Vector2(1,1), Vector2.one, new Vector2(-276,-112), new Vector2(-16,-12));
            Anchor(flow.navRect, Vector2.zero, new Vector2(1,0), new Vector2(16,12), new Vector2(-16,124));
            Anchor(flow.contentRect, Vector2.zero, Vector2.one, new Vector2(16,136), new Vector2(-292,-124));
            Anchor(flow.activityRect, new Vector2(1,0), Vector2.one, new Vector2(-276,136), new Vector2(-16,-124));
            if (flow.modal) flow.modal.dialog.sizeDelta = new Vector2(Mathf.Min(900,safeRoot.rect.width-32), Mathf.Min(640,safeRoot.rect.height-32));
        }
        static void Anchor(RectTransform r, Vector2 min, Vector2 max, Vector2 low, Vector2 high)
        { r.anchorMin=min; r.anchorMax=max; r.offsetMin=low; r.offsetMax=high; }
    }
}
