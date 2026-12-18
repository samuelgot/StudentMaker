using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>텍스트와 입력 요소 아래에 활동 환경을 표시한다. 기존 씬에도 런타임 설치.</summary>
    public class ActivityBackdrop : MonoBehaviour
    {
        RawImage picture;
        AspectRatioFitter aspect;
        Image wash;
        Image contentFill, contentBorder;
        string current;
        public string Current => current;
        public bool ResultPresentation { get; private set; }

        public static ActivityBackdrop Install(GameFlow flow)
        {
            var root = UIKit.Rect("ActivityBackdrop", flow.canvas.transform);
            UIKit.Stretch(root);
            root.SetAsFirstSibling();
            var art = UIKit.Rect("Environment", root);
            UIKit.Stretch(art);
            var image = art.gameObject.AddComponent<RawImage>();
            image.raycastTarget = false;
            var fitter = art.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            var wash = UIKit.Rect("ReadabilityWash", root);
            UIKit.Stretch(wash);
            UIKit.Img(wash, new Color(1, 1, 1, 0.30f));
            var oldBg = flow.canvas.transform.Find("Background");
            if (oldBg) oldBg.gameObject.SetActive(false);
            // 기존 씬에 저장된 불투명 패널에도 같은 투명도를 적용한다.
            foreach (var panel in new[] { flow.headerRect, flow.navRect, flow.contentRect, flow.contextRect, flow.activityRect })
            {
                if (!panel) continue;
                var fill = panel.Find("Fill");
                if (fill && fill.TryGetComponent<Image>(out var face)) face.color = new Color(1, 1, 1, 0.78f);
                if (panel.TryGetComponent<Image>(out var border)) { var c = border.color; c.a = 0.28f; border.color = c; }
            }
            foreach (var header in new[] { flow.headerRect, MobileShellBuilder.rightHeader })
            {
                if (!header) continue;
                header.Find("Fill").GetComponent<Image>().color = Color.white;
                header.GetComponent<Image>().color = UIKit.BorderC;
            }
            var backdrop = root.gameObject.AddComponent<ActivityBackdrop>();
            backdrop.picture = image;
            backdrop.aspect = fitter;
            backdrop.wash = wash.GetComponent<Image>();
            backdrop.contentFill = flow.contentRect.Find("Fill").GetComponent<Image>();
            backdrop.contentBorder = flow.contentRect.GetComponent<Image>();
            backdrop.SetResultPresentation(false);
            return backdrop;
        }

        /// <summary>선택 결과에서만 중앙 패널을 걷고, 다음 선택/메뉴 진입 시 흰 면을 복원한다.</summary>
        public void SetResultPresentation(bool enabled)
        {
            ResultPresentation = enabled;
            contentFill.color = new Color(1, 1, 1, enabled ? 0 : 1);
            var border = UIKit.BorderC; border.a = enabled ? 0 : 1;
            contentBorder.color = border;
            wash.color = new Color(1, 1, 1, enabled ? 0.08f : 0.30f);
        }

        public void Show(string key)
        {
            if (current == key) return;
            var texture = Resources.Load<Texture2D>("ActivityBackgrounds/" + key)
                          ?? Resources.Load<Texture2D>("ActivityBackgrounds/idle");
            current = key;
            picture.texture = texture;
            picture.enabled = texture != null;
            if (texture) aspect.aspectRatio = (float)texture.width / texture.height;
        }
    }
}
