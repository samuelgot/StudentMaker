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
        static int cacheGeneration;
        int frameGeneration = -1;
        string current;
        bool currentFemale;
        public CharacterGender? PreviewGender { get; set; }
        string activity;
        Sprite[] frames;
        int index;
        float timer;
        bool animated = true;
        [System.Serializable] sealed class Registration { public Entry[] entries; }
        [System.Serializable] sealed class Entry { public string key; public Vector2[] offsets; }
        static Registration registration;
        Vector2 appliedOffset;
        WorkBrewingEffect brewing;
        public Vector2 FrameOffset => appliedOffset;

        public string Current => current;
        public bool IsAnimating => animated;
        public int FrameIndex => index;
        // Complete registered frames are displayed without cutting across the body.
        public bool UsesAnchoredMotion => false;
        public Rect MotionRegion => default;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetRuntimeCache()
        {
            cache.Clear();
            cacheGeneration++;
            registration = null;
        }

        internal static bool FramesAlive(Sprite[] sprites)
        {
            if (sprites == null || sprites.Length == 0) return false;
            foreach (var sprite in sprites) if (!sprite || !sprite.texture) return false;
            return true;
        }

        /// <summary>상태 키로 애니메이션을 바꾼다. 같은 키면 재생 위치를 유지한다.</summary>
        public void Show(string key)
        {
            if (image == null) return;
            var gender = PreviewGender;
            if (!gender.HasValue)
            {
                var store = GameFlow.Instance ? GameFlow.Instance.Store : FindAnyObjectByType<RunStore>();
                gender = store != null && store.Run != null ? store.Run.gender : CharacterGender.Male;
            }
            bool female = gender == CharacterGender.Female;
            if (activity == key && female == currentFemale && frameGeneration == cacheGeneration && FramesAlive(frames)) return;
            activity = key;
            currentFemale = female;
            current = female ? "female:" + key : key ?? "";
            frames = LoadFrames(current);
            frameGeneration = cacheGeneration;
            index = 0;
            timer = 0f;
            ApplyFrame();
        }

        public void SetAnimated(bool value)
        {
            if (animated == value) return;
            animated = value;
            timer = 0;
            if (!value) { index = 0; ApplyFrame(); }
        }

        void Update()
        {
            if (activity != null) Show(activity);
            if (!animated || frames == null || frames.Length == 0) return;
            timer += Time.unscaledDeltaTime;
            if (timer < FrameSeconds) return;
            timer -= FrameSeconds;
            index = (index + 1) % frames.Length;
            ApplyFrame();
        }

        void LateUpdate()
        {
            if (!image || current == null) return;
            if (activity == null || frameGeneration != cacheGeneration) Show(activity ?? ActivityKey.Idle);
            brewing?.RefreshLayout();
        }

        void ApplyFrame()
        {
            if (image == null) return;
            bool has = FramesAlive(frames);
            image.enabled = has;
            if (!has) return;
            image.sprite = frames[index];
            image.preserveAspect = true;
            image.color = Color.white;
            // Register the complete frame to its furniture/foot anchor. No body patches.
            var rect = image.rectTransform;
            var origin = rect.anchoredPosition - appliedOffset;
            appliedOffset = Vector2.zero;
            if (currentFemale && activity != ActivityKey.Work)
            {
                if (registration == null)
                {
                    var json = Resources.Load<TextAsset>(ResourceDir + "FemaleActivities/registration");
                    registration = json ? JsonUtility.FromJson<Registration>(json.text) : new Registration();
                }
                if (registration.entries != null)
                foreach (var entry in registration.entries)
                {
                    if (entry.key != activity || entry.offsets == null || index >= entry.offsets.Length) continue;
                    float fit = Mathf.Min(rect.rect.width / frames[index].rect.width, rect.rect.height / frames[index].rect.height);
                    appliedOffset = -entry.offsets[index] * fit;
                    break;
                }
            }
            rect.anchoredPosition = origin + appliedOffset;
            if (activity == ActivityKey.Work && brewing == null) brewing = new WorkBrewingEffect(image);
            brewing?.Show(activity == ActivityKey.Work && animated, index, currentFemale);
        }

        static Sprite[] LoadFrames(string key)
        {
            if (cache.TryGetValue(key, out var cached) && FramesAlive(cached)) return cached;
            cache.Remove(key);
            bool female = key.StartsWith("female:");
            string state = female ? key.Substring(7) : key;
            if (state == ActivityKey.Work)
            {
                var master = Resources.Load<Texture2D>(ResourceDir + "WorkStations/" + (female ? "female" : "male"));
                if (!master) return null;
                var pose = Sprite.Create(master,new Rect(0,0,master.width,master.height),new Vector2(.5f,.5f),master.width,0,SpriteMeshType.FullRect);
                // Geometry never changes. Four playback steps drive separate brewing effects.
                var workFrames = new[] { pose, pose, pose, pose };
                cache[key] = workFrames;
                return workFrames;
            }
            var tex = female
                ? Resources.Load<Texture2D>(ResourceDir + "FemaleActivities/" + state)
                : Resources.Load<Texture2D>(ResourceDir + SheetName(state));
            if (female && tex == null) return null;
            if (tex == null && key != ActivityKey.Idle) return LoadFrames(ActivityKey.Idle);   // 에셋이 없으면 대기 애니메이션
            if (tex == null) return null;

            float w = tex.width / 2f, h = tex.height / 2f;
            var rects = new[] { new Rect(0, h, w, h), new Rect(w, h, w, h), new Rect(0, 0, w, h), new Rect(w, 0, w, h) };
            tex.filterMode = FilterMode.Point;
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
