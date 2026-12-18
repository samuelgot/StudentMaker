using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>
    /// 몸·발·가구는 첫 프레임으로 고정하고 행동 영역만 교체한다.
    /// 투명 픽셀도 정확히 교체되도록 밑그림 위에 겹치지 않고 다섯 영역으로 나눠 그린다.
    /// </summary>
    public sealed class AnchoredSpriteMotion
    {
        readonly Image host;
        readonly RectTransform root;
        readonly Image[] pieces = new Image[5];
        readonly Rect[] areas = new Rect[5];
        sealed class SliceSet
        {
            public Sprite[] source;
            public Sprite[][] parts;
        }
        static readonly Dictionary<string, SliceSet> slices = new Dictionary<string, SliceSet>();
        SliceSet bound;
        string current;
        public Rect MotionRegion => areas[4];
        public bool IsUsable
        {
            get
            {
                if (!host || !root) return false;
                foreach (var piece in pieces) if (!piece) return false;
                return true;
            }
        }
        public bool Active => IsUsable && root.gameObject.activeSelf;
        public static void ResetCache() => slices.Clear();

        public AnchoredSpriteMotion(Image image)
        {
            host = image;
            root = UIKit.Rect("AnchoredFemaleMotion", image.transform);
            root.anchorMin = root.anchorMax = new Vector2(.5f, .5f);
            for (int i = 0; i < pieces.Length; i++)
            {
                var rect = UIKit.Rect(i == 4 ? "ActionRegion" : "FixedRegion_" + i, root);
                pieces[i] = rect.gameObject.AddComponent<Image>();
                pieces[i].raycastTarget = false;
            }
        }

        public void Hide() { if (root) root.gameObject.SetActive(false); }

        static bool Valid(SliceSet set, Sprite[] frames)
        {
            if (set == null || set.source.Length != frames.Length) return false;
            for (int i=0; i<frames.Length; i++) if (!ReferenceEquals(set.source[i],frames[i])) return false;
            foreach (var part in set.parts) if (!ActivityDot.FramesAlive(part)) return false;
            return true;
        }

        public void Show(Sprite[] frames, string key, int frame)
        {
            if (!IsUsable || !ActivityDot.FramesAlive(frames)) { Hide(); return; }
            root.gameObject.SetActive(true);
            host.enabled = false;
            if (current != key)
            {
                current = key;
                var motion = Region(key);
                areas[0] = Rect.MinMaxRect(0, motion.yMax, 1, 1);
                areas[1] = Rect.MinMaxRect(0, 0, 1, motion.yMin);
                areas[2] = Rect.MinMaxRect(0, motion.yMin, motion.xMin, motion.yMax);
                areas[3] = Rect.MinMaxRect(motion.xMax, motion.yMin, 1, motion.yMax);
                areas[4] = motion;
            }
            if (!slices.TryGetValue(key, out var set) || !Valid(set, frames))
            {
                    var parts = new Sprite[5][];
                    for (int i = 0; i < 5; i++)
                    {
                        parts[i] = new Sprite[i == 4 ? frames.Length : 1];
                        for (int j = 0; j < parts[i].Length; j++)
                        {
                            var source = frames[j]; var r = source.rect; var a = areas[i];
                            var crop = new Rect(r.x + a.x * r.width, r.y + a.y * r.height, a.width * r.width, a.height * r.height);
                            parts[i][j] = Sprite.Create(source.texture, crop, new Vector2(.5f, .5f), source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                        }
                    }
                    set = new SliceSet { source = (Sprite[])frames.Clone(), parts = parts };
                    slices[key] = set;
            }
            if (!ReferenceEquals(bound,set))
            {
                for (int i = 0; i < 4; i++) pieces[i].sprite = set.parts[i][0];
                bound = set;
            }
            pieces[4].sprite = set.parts[4][Mathf.Clamp(frame,0,frames.Length-1)];
            var bounds = host.rectTransform.rect;
            var cell = frames[0].rect;
            float fit = Mathf.Min(bounds.width / cell.width, bounds.height / cell.height);
            root.sizeDelta = cell.size * fit;
            root.anchoredPosition = bounds.center;
            for (int i = 0; i < 5; i++)
            {
                var rect = pieces[i].rectTransform; var a = areas[i];
                rect.anchorMin = a.min; rect.anchorMax = a.max;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
            }
        }

        // Normalized cell coordinates, bottom-left origin. No animated region includes feet or furniture supports.
        static Rect Region(string key)
        {
            string state = key.StartsWith("female:") ? key.Substring(7) : key;
            return state switch
            {
                ActivityKey.Study => Rect.MinMaxRect(.50f, .49f, .74f, .62f),
                ActivityKey.Work => Rect.MinMaxRect(.46f, .49f, .73f, .63f),
                ActivityKey.Rest => Rect.MinMaxRect(.43f, .70f, .58f, .79f),
                ActivityKey.Career => Rect.MinMaxRect(.57f, .44f, .82f, .61f),
                ActivityKey.Class => Rect.MinMaxRect(.49f, .49f, .76f, .62f),
                ActivityKey.Assignment => Rect.MinMaxRect(.40f, .43f, .59f, .51f),
                _ => Rect.MinMaxRect(.53f, .74f, .66f, .82f),
            };
        }
    }
}
