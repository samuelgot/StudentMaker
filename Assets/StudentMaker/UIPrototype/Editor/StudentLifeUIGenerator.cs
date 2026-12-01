#if UNITY_EDITOR
using System.IO;
using System.Linq;
using StudentMaker.Core;
using StudentMaker.UI;
using TMPro;
using UnityEngine.TextCore.LowLevel;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StudentMaker.UIPrototype.Editor
{
    /// <summary>
    /// Assets/Scenes/StudentLifeUI.unity 생성. 기존 씬은 건드리지 않는다.
    /// 두 번 실행해도 AppRoot·EventSystem이 중복되지 않는다.
    /// </summary>
    public static class StudentLifeUIGenerator
    {
        public const string ScenePath = "Assets/StudentMaker/UIPrototype/Scenes/StudentLifeUI.unity";

        [MenuItem("StudentMaker/UI Prototype/Generate StudentLifeUI Scene")]
        public static void Generate()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Scene scene = File.Exists(ScenePath)
                ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == "AppRoot" || root.name == "EventSystem" || root.name == "Canvas" || root.name == "Main Camera") Object.DestroyImmediate(root);
            }

            // 카메라: Game 창의 "No cameras rendering" 경고 방지 + 배경색 고정 (Canvas는 Overlay라 카메라 렌더링에 의존하지 않음)
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0xF3, 0xF5, 0xF8, 0xFF);
            cam.orthographic = true;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 10f;
            camGo.transform.position = new Vector3(0, 0, -10);

            // 한글 폰트: OS 한글 폰트로 만든 TMP 에셋을 프로젝트에 저장해 씬이 재로드돼도 유지되게 한다.
            var font = CreatePersistentKoreanFont();

            var app = new GameObject("AppRoot");
            var store = app.AddComponent<RunStore>();
            var catalog = app.AddComponent<QuestCatalog>();
            var lib = app.AddComponent<UIPrefabLibrary>();
            lib.font = font;
            var flow = app.AddComponent<GameFlow>();
            flow.store = store;
            flow.catalog = catalog;
            flow.library = lib;
            UIKit.Font = font;
            UIKit.Scale = 1f;

            var es = new GameObject("EventSystem", typeof(EventSystem));
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // 셸·화면·모달 생성 (런타임 빌더와 동일 코드 경로)
            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            ShellBuilder.Build(flow, canvasGo.transform);
            flow.canvas = canvasGo.GetComponent<Canvas>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("[StudentLifeUIGenerator] 씬 생성 완료: " + ScenePath);
        }

        public const string FontPath = "Assets/StudentMaker/UIPrototype/Fonts/KoreanUI SDF v3.asset";

        static readonly string[] FontFiles =
        {
            @"C:\Windows\Fonts\malgun.ttf", @"C:\Windows\Fonts\malgunbd.ttf", @"C:\Windows\Fonts\gulim.ttc"
        };

        /// <summary>
        /// 한글 TMP 에셋을 만든다. 실제 UI 소스에 쓰인 글자 + ASCII + 기호를 미리 넣어
        /// 런타임에 글자가 빠지지 않게 한다. 기존 에셋이 있으면 그대로 쓴다.
        /// </summary>
        public static TMP_FontAsset CreatePersistentKoreanFont()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (existing != null && existing.HasCharacters("대학생 키우기 학점 체력 스트레스 돈 0123456789", out _, true, false)) return existing;
            if (existing != null) AssetDatabase.DeleteAsset(FontPath);
            Directory.CreateDirectory(Path.GetDirectoryName(FontPath));

            string charset = BuildCharset();
            foreach (var file in FontFiles)
            {
                if (!File.Exists(file)) continue;
                var fa = TMP_FontAsset.CreateFontAsset(file, 0, 36, 4, GlyphRenderMode.SDFAA, 2048, 2048);
                if (fa == null) continue;
                fa.TryAddCharacters(charset, out string missing);
                AssetDatabase.CreateAsset(fa, FontPath);
                // 아틀라스 텍스처·머티리얼을 에셋 하위 항목으로 저장 (없으면 글자가 비어 보인다)
                foreach (var tex in fa.atlasTextures)
                    if (tex != null && !AssetDatabase.IsSubAsset(tex)) AssetDatabase.AddObjectToAsset(tex, fa);
                if (fa.material != null && !AssetDatabase.IsSubAsset(fa.material)) AssetDatabase.AddObjectToAsset(fa.material, fa);
                EditorUtility.SetDirty(fa);
                AssetDatabase.SaveAssets();
                Debug.Log($"[StudentLifeUIGenerator] 한글 폰트 에셋 생성: {Path.GetFileName(file)}, 누락 글자 {missing?.Length ?? 0}개");
                return fa;
            }
            Debug.LogWarning("[StudentLifeUIGenerator] 한글 폰트 파일을 찾지 못했습니다. TMP 기본 폰트로 진행합니다.");
            return TMP_Settings.defaultFontAsset;
        }

        /// <summary>UI 소스(Scripts 폴더)에 들어 있는 비ASCII 글자 + ASCII 출력 가능 문자 + 기호.</summary>
        static string BuildCharset()
        {
            var set = new System.Collections.Generic.HashSet<char>();
            for (int c = 0x20; c <= 0x7E; c++) set.Add((char)c);
            foreach (var path in Directory.GetFiles("Assets/StudentMaker/UIPrototype/Scripts", "*.cs", SearchOption.AllDirectories))
                foreach (char ch in File.ReadAllText(path, System.Text.Encoding.UTF8))
                    if (ch >= 0x80 && !char.IsWhiteSpace(ch) && !char.IsControl(ch)) set.Add(ch);
            foreach (char ch in "●○▼▲↑↓←→—–·±×÷‘’“”…％％%₩원") set.Add(ch);
            return new string(set.ToArray());
        }
    }
}
#endif
