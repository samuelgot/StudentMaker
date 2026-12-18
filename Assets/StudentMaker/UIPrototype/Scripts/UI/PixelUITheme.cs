using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>Generated pixel frames, kept sharp and sliced rather than stretched.</summary>
    public static class PixelUITheme
    {
        static Sprite panel, button;
        static Sprite Frame(bool touch)
        {
            if (touch && button) return button;
            if (!touch && panel) return panel;
            var texture = Resources.Load<Texture2D>("PixelUI/" + (touch ? "button" : "panel"));
            if (!texture) return null;
            texture.filterMode = FilterMode.Point;
            var margin = Mathf.Round(Mathf.Min(texture.width,texture.height) * .14f);
            var frame = Sprite.Create(texture, new Rect(0,0,texture.width,texture.height), new Vector2(.5f,.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(margin,margin,margin,margin));
            if (touch) button=frame; else panel=frame;
            return frame;
        }
        public static void Apply(Image image, bool touch = false)
        {
            if (!image) return;
            var sprite = Frame(touch);
            if (!sprite) return;
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            // Texture pixels are larger than design pixels; border stays a small fixed pixel step.
            image.pixelsPerUnitMultiplier = Mathf.Max(1, sprite.rect.height / 72f);
        }
        public static void ApplyWidget(WidgetRefs refs, bool touch = true)
        {
            if (!refs) return;
            ApplyFrame(refs.border, refs.fill, touch);
        }
        public static void ApplyFrame(Image border, Image fill, bool touch = false)
        {
            Apply(border, touch);
            if (border && border.sprite)
            {
                border.fillCenter = false;
                var proxy=border.GetComponent<PixelFrameProxy>() ?? border.gameObject.AddComponent<PixelFrameProxy>();
                proxy.Bind(border);
            }
            // Opaque, flat reading surface; generated frame's transparent center never reduces legibility.
            if (fill) { fill.sprite = null; fill.type = Image.Type.Simple; UIKit.Stretch(fill.rectTransform, 8,8,8,8); }
        }
    }
}
