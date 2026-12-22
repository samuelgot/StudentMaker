using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    public static class UIKit
    {
        // ── 색상 (실행서 2장) ──
        public static readonly Color Bg = Hex("#E9E5D0");
        public static readonly Color Panel = Hex("#FFF4DC");
        public static readonly Color TitleC = Hex("#233B3E");
        public static readonly Color BodyC = Hex("#273B3B");
        public static readonly Color Selected = Hex("#286457");
        public static readonly Color BorderC = Hex("#768B80");
        public static readonly Color Muted = Hex("#445665");
        public static readonly Color Good = Hex("#1F7A4D");
        public static readonly Color Bad = Hex("#B3261E");
        public static readonly Color SoftBlue = Hex("#E0ECD6");
        public static readonly Color Disabled = Hex("#E3E8EE");

        public const float TitleSize = 36, BodySize = 28, SubSize = 24;
        public const float RowH = 88, RowGap = 12;

        public static float Scale = 1f;
        public static TMP_FontAsset Font;
        public static UIPrefabLibrary Lib;

        public static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

        // ── 기본 ──
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static void Stretch(RectTransform rt, float l = 0, float t = 0, float r = 0, float b = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
        }

        /// <summary>좌상단 기준 (x,y,w,h) 고정 배치.</summary>
        public static void TopLeft(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
        }

        public static LayoutElement LE(Component c, float minH = -1, float prefH = -1, float minW = -1, float prefW = -1, float flexW = -1, float flexH = -1)
        {
            var le = c.GetComponent<LayoutElement>() ?? c.gameObject.AddComponent<LayoutElement>();
            le.minHeight = minH; le.preferredHeight = prefH; le.minWidth = minW; le.preferredWidth = prefW;
            le.flexibleWidth = flexW; le.flexibleHeight = flexH;
            return le;
        }

        public static Image Img(RectTransform rt, Color c, bool raycast = false)
        {
            var img = rt.gameObject.GetComponent<Image>() ?? rt.gameObject.AddComponent<Image>();
            img.color = c; img.raycastTarget = raycast;
            return img;
        }

        /// <summary>테두리(바깥) + 면(안쪽) 패널.</summary>
        /// <summary>테두리(루트 Image) + 레이아웃에서 제외된 면(Fill). 내용은 루트에 직접 추가.</summary>
        public static RectTransform Framed(Transform parent, string name, Color fill, Color border, out Image borderImg, out Image fillImg, float borderW = 2, bool raycast = false)
        {
            var outer = Rect(name, parent);
            borderImg = Img(outer, border, raycast);
            var inner = Rect("Fill", outer);
            Stretch(inner, borderW, borderW, borderW, borderW);
            fillImg = Img(inner, fill, raycast);
            inner.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            PixelUITheme.ApplyFrame(borderImg, fillImg);
            return outer;
        }

        public static VerticalLayoutGroup VStack(RectTransform rt, float spacing = RowGap, int pad = 0, TextAnchor align = TextAnchor.UpperLeft)
        {
            var v = rt.gameObject.GetComponent<VerticalLayoutGroup>() ?? rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing; v.padding = new RectOffset(pad, pad, pad, pad); v.childAlignment = align;
            v.childControlWidth = true; v.childControlHeight = true; v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup HStack(RectTransform rt, float spacing = RowGap, int pad = 0, TextAnchor align = TextAnchor.MiddleLeft, bool expandW = false)
        {
            var h = rt.gameObject.GetComponent<HorizontalLayoutGroup>() ?? rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing; h.padding = new RectOffset(pad, pad, pad, pad); h.childAlignment = align;
            h.childControlWidth = true; h.childControlHeight = true; h.childForceExpandWidth = expandW; h.childForceExpandHeight = false;
            return h;
        }

        public static TMP_Text Text(Transform parent, string text, float size = BodySize, Color? color = null, bool bold = false,
            TextAlignmentOptions align = TextAlignmentOptions.TopLeft, string name = "Text")
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (Font) t.font = Font;
            t.text = text;
            t.color = color ?? BodyC;
            t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            t.alignment = align;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            var tag = rt.gameObject.AddComponent<FontTag>();
            tag.baseSize = size;
            t.fontSize = MobileSize(size);
            return t;
        }

        static float MobileSize(float size) => Mathf.Max(24f, size) * Scale;

        public static void ApplyFontAndScale(Transform root)
        {
            foreach (var t in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (Font && t.font != Font) t.font = Font;
                var tag = t.GetComponent<FontTag>();
                if (tag == null) { tag = t.gameObject.AddComponent<FontTag>(); tag.baseSize = t.fontSize; }
                t.fontSize = MobileSize(tag.baseSize);
            }
        }

        public static void ClearChildren(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var c = t.GetChild(i).gameObject;
                c.SetActive(false);
                c.transform.SetParent(null, false);
                if (Application.isPlaying) UnityEngine.Object.Destroy(c); else UnityEngine.Object.DestroyImmediate(c);
            }
        }

        static void Colors(Selectable s, Graphic target, Color normal)
        {
            s.targetGraphic = target;
            var cb = s.colors;
            cb.normalColor = normal;
            cb.highlightedColor = Color.Lerp(normal, Selected, 0.15f);
            cb.selectedColor = Color.Lerp(normal, Selected, 0.22f);
            cb.pressedColor = Color.Lerp(normal, Selected, 0.35f);
            cb.disabledColor = Disabled;
            cb.colorMultiplier = 1; cb.fadeDuration = 0f;
            s.colors = cb;
        }

        // ── 버튼 ──
        public static Button RawButton(Transform parent, string label, bool primary)
        {
            var root = Rect("Button", parent);
            var border = Img(root, primary ? Selected : BorderC, true);
            var fill = Rect("Fill", root); Stretch(fill, 2, 2, 2, 2);
            var fillImg = Img(fill, primary ? Selected : Panel, true);
            var t = Text(root, label, BodySize, primary ? Color.white : TitleC, true, TextAlignmentOptions.Center, "Label");
            Stretch((RectTransform)t.transform, 16, 4, 16, 4);
            var b = root.gameObject.AddComponent<Button>();
            Colors(b, fillImg, primary ? Selected : Panel);
            var refs = root.gameObject.AddComponent<WidgetRefs>();
            refs.label = t; refs.border = border; refs.fill = fillImg;
            LE(b, 64, 64, 200, 200);
            return b;
        }

        public static Button ActionButton(Transform parent, string label, UnityAction onClick, bool primary = true, bool interactable = true, string name = null)
        {
            Button b;
            if (Lib && Lib.actionButton) { b = UnityEngine.Object.Instantiate(Lib.actionButton, parent, false).GetComponent<Button>(); }
            else b = RawButton(parent, label, true);
            var refs = b.GetComponent<WidgetRefs>();
            PixelUITheme.ApplyWidget(refs);
            refs.label.text = label;
            refs.label.textWrappingMode = TextWrappingModes.NoWrap;   // 버튼 글자는 줄바꿈하지 않는다
            StylePrimary(b, primary);
            b.name = name ?? "Btn_" + label;
            b.interactable = interactable;
            if (!interactable) refs.label.color = Muted;
            if (onClick != null) b.onClick.AddListener(onClick);
            refs.label.ForceMeshUpdate();
            float w = Mathf.Max(200, refs.label.preferredWidth + 48);
            LE(b, 84, 84, Mathf.Max(160,w), Mathf.Max(160,w));
            return b;
        }

        public static void StylePrimary(Button b, bool primary)
        {
            var refs = b.GetComponent<WidgetRefs>();
            refs.border.color = primary ? Selected : BorderC;
            refs.label.color = primary ? Color.white : TitleC;
            Colors(b, refs.fill, primary ? Selected : Panel);
            refs.fill.color = Color.white;
        }

        public static Button NavButton(Transform parent, string label)
        {
            Button b;
            if (Lib && Lib.navButton) b = UnityEngine.Object.Instantiate(Lib.navButton, parent, false).GetComponent<Button>();
            else
            {
                b = RawButton(parent, label, false);
                var r = b.GetComponent<WidgetRefs>();
                r.label.alignment = TextAlignmentOptions.MidlineLeft;
                r.border.color = Panel;
            }
            var refs = b.GetComponent<WidgetRefs>();
            PixelUITheme.ApplyWidget(refs);
            refs.label.text = label;
            b.name = "Nav_" + label;
            LE(b, 76, 76);
            return b;
        }

        // ── 선택 행 (ToggleGroup 단일 선택) ──
        public static Toggle RawChoiceRow(Transform parent)
        {
            var root = Framed(parent, "ChoiceRow", Panel, BorderC, out var border, out var fillImg, 2, true);
            var h = HStack(root, 12, 0, TextAnchor.MiddleLeft);
            h.padding = new RectOffset(16, 16, 14, 14);
            var mark = Text(root, "○", BodySize, Muted, true, TextAlignmentOptions.Center, "Mark");
            LE(mark, -1, -1, 40, 40, 0);
            var textCol = Rect("Texts", root);
            VStack(textCol, 4);
            LE(textCol, -1, -1, 100, -1, 1);
            var label = Text(textCol, "", BodySize, TitleC, true, TextAlignmentOptions.TopLeft, "Label");
            var sub = Text(textCol, "", SubSize, Muted, false, TextAlignmentOptions.TopLeft, "Sub");
            var tg = root.gameObject.AddComponent<Toggle>();
            Colors(tg, fillImg, Panel);
            tg.isOn = false;
            var refs = root.gameObject.AddComponent<WidgetRefs>();
            refs.label = label; refs.sub = sub; refs.mark = mark; refs.border = border; refs.fill = fillImg;
            LE(root, RowH);
            return tg;
        }

        public static Toggle ChoiceRow(Transform parent, ToggleGroup group, string key, string title, string desc, bool isOn, Action<bool> onChanged, bool interactable = true)
        {
            Toggle tg = (Lib && Lib.choiceRow) ? UnityEngine.Object.Instantiate(Lib.choiceRow, parent, false).GetComponent<Toggle>() : RawChoiceRow(parent);
            tg.name = "Choice_" + key;
            var refs = tg.GetComponent<WidgetRefs>();
            PixelUITheme.ApplyWidget(refs);
            refs.label.text = title;
            refs.sub.text = desc ?? "";
            refs.sub.gameObject.SetActive(!string.IsNullOrEmpty(desc));
            tg.group = group;
            tg.SetIsOnWithoutNotify(isOn);
            tg.interactable = interactable;
            ChoiceVisual(tg, isOn);
            tg.onValueChanged.AddListener(v => { ChoiceVisual(tg, v); onChanged?.Invoke(v); });
            return tg;
        }

        public static Toggle TouchActivity(Transform parent, ToggleGroup group, string key, string title, string description, bool selected, Action<bool> changed, bool enabled)
        {
            var root = Framed(parent, "Choice_" + key, Panel, BorderC, out var border, out var fill, 3, true);
            VStack(root, 6, 16);
            var mark = Text(root, "○", 24, Selected, true);
            var label = Text(root, title, 30, TitleC, true);
            var sub = Text(root, description, 22, BodyC);
            var refs = root.gameObject.AddComponent<WidgetRefs>();
            refs.mark = mark; refs.label = label; refs.sub = sub; refs.border = border; refs.fill = fill;
            PixelUITheme.ApplyWidget(refs);
            var toggle = root.gameObject.AddComponent<Toggle>();
            Colors(toggle, fill, Panel); toggle.group = group; toggle.SetIsOnWithoutNotify(selected); toggle.interactable = enabled;
            ChoiceVisual(toggle, selected);
            toggle.onValueChanged.AddListener(on => { ChoiceVisual(toggle, on); changed(on); });
            LE(root, 170, 170, 160, -1, 1);
            return toggle;
        }

        public static void ChoiceVisual(Toggle tg, bool on)
        {
            var refs = tg.GetComponent<WidgetRefs>();
            refs.mark.text = on ? "●" : "○";
            refs.mark.color = on ? Selected : Muted;
            refs.border.color = on ? Selected : BorderC;
            var rt = (RectTransform)refs.fill.transform;
            float w = on ? 10 : 8;
            rt.offsetMin = new Vector2(w, w); rt.offsetMax = new Vector2(-w, -w);
            refs.label.color = tg.interactable ? TitleC : Muted;
        }

        // ── 데이터 행 ──
        public static Button RawDataRow(Transform parent)
        {
            var root = Framed(parent, "DataRow", Panel, BorderC, out var border, out var fillImg, 2, true);
            var h = HStack(root, 8, 0, TextAnchor.MiddleLeft);
            h.padding = new RectOffset(10, 14, 12, 12);
            var mark = Text(root, "", SubSize, Selected, true, TextAlignmentOptions.Center, "Mark");
            LE(mark, -1, -1, 28, 28, 0);
            var cells = Rect("Cells", root);
            HStack(cells, 12, 0, TextAnchor.MiddleLeft, false);
            LE(cells, -1, -1, 100, -1, 1);
            var b = root.gameObject.AddComponent<Button>();
            Colors(b, fillImg, Panel);
            var refs = root.gameObject.AddComponent<WidgetRefs>();
            refs.mark = mark; refs.border = border; refs.fill = fillImg; refs.cells = cells;
            LE(root, 60);
            return b;
        }

        /// <summary>widths: 양수=고정 폭, 음수=가변 비율.</summary>
        public static Button DataRow(Transform parent, string key, string[] cells, float[] widths, UnityAction onClick, bool selected, bool header = false, Color? cellColor = null)
        {
            Button b = (Lib && Lib.dataRow) ? UnityEngine.Object.Instantiate(Lib.dataRow, parent, false).GetComponent<Button>() : RawDataRow(parent);
            if (onClick != null) LE(b, 88, 88);
            b.name = "Row_" + key;
            var refs = b.GetComponent<WidgetRefs>();
            PixelUITheme.ApplyWidget(refs, false);
            ClearChildren(refs.cells);
            for (int i = 0; i < cells.Length; i++)
            {
                var t = Text(refs.cells, cells[i], header ? SubSize : SubSize + 2, header ? Muted : (cellColor ?? BodyC), header || i == 0, TextAlignmentOptions.MidlineLeft, "Cell" + i);
                float w = widths != null && i < widths.Length ? widths[i] : -1;
                if (w > 0) LE(t, -1, -1, w, w, 0); else LE(t, -1, -1, 60, -1, -w > 0 ? -w : 1);
            }
            refs.mark.text = selected ? "●" : "";
            refs.border.color = selected ? Selected : BorderC;
            var frt = (RectTransform)refs.fill.transform;
            float bw = selected ? 10 : 8;
            frt.offsetMin = new Vector2(bw, bw); frt.offsetMax = new Vector2(-bw, -bw);
            if (header)
            {
                b.interactable = false; refs.fill.color = Bg; refs.border.color = Bg;
                var cb = b.colors; cb.disabledColor = Bg; b.colors = cb;
                b.navigation = new Navigation { mode = Navigation.Mode.None };
            }
            else if (onClick == null)
            {
                b.interactable = false;
                var cb = b.colors; cb.disabledColor = Color.white; b.colors = cb;
                b.navigation = new Navigation { mode = Navigation.Mode.None };
            }
            if (onClick != null) b.onClick.AddListener(onClick);
            return b;
        }

        // ── 수치 칸 ──
        public static WidgetRefs StatCell(Transform parent, string label, string value)
        {
            GameObject go;
            if (Lib && Lib.statCell) go = UnityEngine.Object.Instantiate(Lib.statCell, parent, false);
            else
            {
                var root = Rect("StatCell", parent);
                var refs0 = root.gameObject.AddComponent<WidgetRefs>();
                VStack(root, 2, 0, TextAnchor.MiddleLeft);
                refs0.label = Text(root, label, SubSize, Muted, false, TextAlignmentOptions.Left, "Label");
                refs0.sub = Text(root, value, 36, TitleC, true, TextAlignmentOptions.Left, "Value");
                go = root.gameObject;
            }
            var refs = go.GetComponent<WidgetRefs>();
            go.name = "Stat_" + label;
            refs.label.text = label; refs.sub.text = value;
            return refs;
        }

        // ── 빈 상태 ──
        public static RectTransform EmptyState(Transform parent, string message, string buttonLabel = null, UnityAction onClick = null)
        {
            RectTransform root;
            if (Lib && Lib.emptyState) root = (RectTransform)UnityEngine.Object.Instantiate(Lib.emptyState, parent, false).transform;
            else
            {
                root = Framed(parent, "EmptyState", Bg, BorderC, out _, out _);
                VStack(root, 12, 24, TextAnchor.MiddleCenter);
                var refs0 = root.gameObject.AddComponent<WidgetRefs>();
                refs0.label = Text(root, message, BodySize, Muted, false, TextAlignmentOptions.Center, "Message");
                refs0.cells = Rect("Actions", root);
                HStack(refs0.cells, 12, 0, TextAnchor.MiddleCenter);
            }
            var refs = root.GetComponent<WidgetRefs>();
            refs.label.text = message;
            ClearChildren(refs.cells);
            if (!string.IsNullOrEmpty(buttonLabel)) ActionButton(refs.cells, buttonLabel, onClick, false);
            refs.cells.gameObject.SetActive(!string.IsNullOrEmpty(buttonLabel));
            root.name = "EmptyState";
            return root;
        }

        // ── 입력 ──
        public static TMP_InputField Input(Transform parent, string name, string value, string placeholder, int charLimit, bool multiline = false, float height = 84)
        {
            var go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(parent, false);
            var f = go.GetComponent<TMP_InputField>();
            var bg = go.GetComponent<Image>(); bg.color = Panel; PixelUITheme.Apply(bg,true);
            go.AddComponent<Outline>().effectColor = BorderC;
            f.characterLimit = charLimit;
            f.lineType = multiline ? TMP_InputField.LineType.MultiLineNewline : TMP_InputField.LineType.SingleLine;
            f.pointSize = BodySize * Scale;
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true))
            {
                if (Font) t.font = Font;
                var tag = t.gameObject.AddComponent<FontTag>(); tag.baseSize = BodySize;
                t.fontSize = BodySize * Scale; t.color = BodyC;
                t.alignment = multiline ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.MidlineLeft;
            }
            ((TMP_Text)f.placeholder).text = placeholder;
            ((TMP_Text)f.placeholder).color = Muted;
            f.text = value ?? "";
            Colors(f, bg, Panel);
            var area = (RectTransform)go.transform.Find("Text Area");
            if (area) Stretch(area, 16, 8, 16, 8);
            LE(f, Mathf.Max(84,height), Mathf.Max(84,height));
            return f;
        }

        public static TMP_Dropdown Dropdown(Transform parent, string name, IList<string> options, int value, Action<int> onChanged)
        {
            var go = TMP_DefaultControls.CreateDropdown(new TMP_DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(parent, false);
            var d = go.GetComponent<TMP_Dropdown>();
            d.ClearOptions();
            d.AddOptions(new List<string>(options));
            d.SetValueWithoutNotify(value);
            d.RefreshShownValue();
            go.GetComponent<Image>().color = Panel; PixelUITheme.Apply(go.GetComponent<Image>(),true);
            go.AddComponent<Outline>().effectColor = BorderC;
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true))
            {
                if (Font) t.font = Font;
                var tag = t.gameObject.AddComponent<FontTag>(); tag.baseSize = BodySize - 2;
                t.fontSize = (BodySize - 2) * Scale; t.color = BodyC;
            }
            var template = (RectTransform)go.transform.Find("Template");
            if (template) template.sizeDelta = new Vector2(0, 320);
            var item = go.transform.Find("Template/Viewport/Content/Item") as RectTransform;
            if (item) item.sizeDelta = new Vector2(item.sizeDelta.x, 84);
            var content = go.transform.Find("Template/Viewport/Content") as RectTransform;
            if (content) content.sizeDelta = new Vector2(content.sizeDelta.x, 84);
            var arrow = go.transform.Find("Arrow");
            if (arrow) { var at = Text(arrow, "▼", SubSize - 4, Muted, false, TextAlignmentOptions.Center, "Glyph"); Stretch((RectTransform)at.transform); arrow.GetComponent<Image>().enabled = false; }
            d.onValueChanged.AddListener(v => onChanged?.Invoke(v));
            LE(d, 84, 84, 180, 260);
            return d;
        }

        // ── 스크롤 ──
        public static ScrollRect Scroll(Transform parent, string name, out RectTransform content, float spacing = RowGap, int pad = 0)
        {
            var root = Rect(name, parent);
            var sr = root.gameObject.AddComponent<ScrollRect>();
            Img(root, new Color(0, 0, 0, 0), true);
            var vp = Rect("Viewport", root);
            Stretch(vp, 0, 0, 14, 0);
            vp.gameObject.AddComponent<RectMask2D>();
            Img(vp, new Color(0, 0, 0, 0), true);
            content = Rect("Content", vp);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = Vector2.zero; content.offsetMax = Vector2.zero;
            var v = VStack(content, spacing, pad);
            v.padding = new RectOffset(pad, pad + 6, pad, pad + 8);
            var fit = content.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = vp; sr.content = content; sr.horizontal = false; sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped; sr.scrollSensitivity = 40;

            var bar = Rect("Scrollbar", root);
            bar.anchorMin = new Vector2(1, 0); bar.anchorMax = new Vector2(1, 1); bar.pivot = new Vector2(1, 0.5f);
            bar.offsetMin = new Vector2(-8, 0); bar.offsetMax = Vector2.zero;
            Img(bar, Bg, true);
            var area = Rect("Sliding Area", bar); Stretch(area);
            var handle = Rect("Handle", area); Stretch(handle);
            var hImg = Img(handle, BorderC, true);
            var sb = bar.gameObject.AddComponent<Scrollbar>();
            sb.handleRect = handle; sb.targetGraphic = hImg; sb.direction = Scrollbar.Direction.BottomToTop;
            sb.navigation = new Navigation { mode = Navigation.Mode.None };
            sr.verticalScrollbar = sb;
            sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return sr;
        }

        public static RectTransform HorizontalTabs(Transform parent, string name)
        {
            var root = Rect(name, parent); LE(root, 96, 96);
            var viewport = Rect("Viewport", root); Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>(); Img(viewport, new Color(0,0,0,0), true);
            var content = Rect("Tabs", viewport);
            content.anchorMin = Vector2.zero; content.anchorMax = new Vector2(0,1); content.pivot = new Vector2(0,.5f);
            content.sizeDelta = Vector2.zero;
            HStack(content, 12, 0, TextAnchor.MiddleLeft);
            content.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport; scroll.content = content; scroll.horizontal = true; scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            return content;
        }

        public static RectTransform Row(Transform parent, string name, float spacing = RowGap, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var r = Rect(name, parent);
            HStack(r, spacing, 0, align);
            return r;
        }

        public static RectTransform Card(Transform parent, string name, int pad = 20, float spacing = 8)
        {
            var outer = Framed(parent, name, Panel, BorderC, out _, out _);
            VStack(outer, spacing, pad);
            return outer;
        }

        public static TMP_Text Label(Transform parent, string text) => Text(parent, text, SubSize, Muted);
        public static TMP_Text Heading(Transform parent, string text) => Text(parent, text, 32, TitleC, true);

        public static string ColorTag(string s, Color c) => $"<color=#{ColorUtility.ToHtmlStringRGB(c)}>{s}</color>";
    }
}
