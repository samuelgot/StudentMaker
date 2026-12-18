using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>Keep texture native dimensions out of content-driven layout calculations.</summary>
    public sealed class PixelFrameProxy : MonoBehaviour
    {
        Image state;
        Image drawing;
        public void Bind(Image source)
        {
            state=source;
            if (!drawing)
            {
                var rect=UIKit.Rect("PixelBorderArt",transform); UIKit.Stretch(rect); rect.SetAsFirstSibling();
                rect.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
                drawing=rect.gameObject.AddComponent<Image>();
            }
            drawing.sprite=source.sprite; drawing.type=Image.Type.Sliced; drawing.fillCenter=false;
            drawing.pixelsPerUnitMultiplier=source.pixelsPerUnitMultiplier; drawing.raycastTarget=source.raycastTarget;
            drawing.color=source.color;
            // Disabled Image contributes no preferred width/height; child artwork ignores layout.
            source.enabled=false;
        }
        public void RefreshNow() { if(state && drawing) drawing.color=state.color; }
        void LateUpdate() => RefreshNow();
    }
}
