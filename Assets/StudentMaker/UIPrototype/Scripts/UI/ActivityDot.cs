using System.Collections.Generic;
using StudentMaker.Core;
using UnityEngine;
using UnityEngine.UI;

namespace StudentMaker.UI
{
    /// <summary>활동 상태 키. 시트 파일명(Resources/ActivitySheets)과 1:1 대응.</summary>
    public static class ActivityKey
    {
        public const string Idle = "idle";
        public const string Study = "study";
        public const string Work = "work";
        public const string Rest = "rest";
        public const string Career = "career";
        public const string Class = "class";
        public const string Assignment = "assignment";

        public static string From(Activity a) => a switch
        {
            Activity.Study => Study,
            Activity.Work => Work,
            Activity.Rest => Rest,
            Activity.Career => Career,
            _ => Idle,
        };
    }

    /// <summary>
    /// 2×2 스프라이트 시트(4프레임)를 왼쪽 위 → 오른쪽 위 → 왼쪽 아래 → 오른쪽 아래 순으로 재생한다.
    /// 프레임마다 같은 크기·기준점을 쓰고, 픽셀 아트는 Point 필터로 출력한다.
    /// </summary>
    public class ActivityDot : MonoBehaviour
    {
        public const float FrameSeconds = 0.25f;
        const string ResourceDir = "ActivitySheets/";

        public Image image;

        static readonly Dictionary<string, Sprite[]> cache = new Dictionary<string, Sprite[]>();
        string current;
        Sprite[] frames;
        int index;
        float timer;

        public string Current => current;

        /// <summary>상태 키로 애니메이션을 바꾼다. 같은 키면 재생 위치를 유지한다.</summary>
        public void Show(string key)
        {
            if (image == null) return;
            if (key == current && frames != null) return;
            current = key;
            frames = LoadFrames(key);
            index = 0;
            timer = 0f;
            ApplyFrame();
        }

        void Update()
        {
            if (frames == null || frames.Length == 0) return;
            timer += Time.unscaledDeltaTime;
            if (timer < FrameSeconds) return;
            timer -= FrameSeconds;
            index = (index + 1) % frames.Length;
            ApplyFrame();
        }

        void ApplyFrame()
        {
            if (image == null) return;
            bool has = frames != null && frames.Length > 0;
            image.enabled = has;
            if (!has) return;
            image.sprite = frames[index];
            image.preserveAspect = true;
            image.color = Color.white;
        }

        static Sprite[] LoadFrames(string key)
        {
            if (cache.TryGetValue(key, out var cached)) return cached;
            var tex = Resources.Load<Texture2D>(ResourceDir + SheetName(key));
            if (tex == null && key != ActivityKey.Idle) return LoadFrames(ActivityKey.Idle);   // 에셋이 없으면 대기 애니메이션
            if (tex == null) return null;

            int w = tex.width / 2, h = tex.height / 2;
            var rects = new[] { new Rect(0, h, w, h), new Rect(w, h, w, h), new Rect(0, 0, w, h), new Rect(w, 0, w, h) };
            var sprites = new Sprite[4];
            for (int i = 0; i < 4; i++)
                sprites[i] = Sprite.Create(tex, rects[i], new Vector2(0.5f, 0.5f), w, 0, SpriteMeshType.FullRect);
            cache[key] = sprites;
            return sprites;
        }

        static string SheetName(string key) => key switch
        {
            ActivityKey.Study => "study",
            ActivityKey.Work => "work",
            ActivityKey.Rest => "rest",
            ActivityKey.Career => "career",
            ActivityKey.Class => "class",
            ActivityKey.Assignment => "assignment",
            _ => "idle_backpack",
        };
    }
}
