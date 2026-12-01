#if UNITY_EDITOR
using System.IO;
using StudentMaker.Core;
using StudentMaker.UI;
using TMPro;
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
                if (root.name == "AppRoot" || root.name == "EventSystem" || root.name == "Canvas") Object.DestroyImmediate(root);
            }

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

        public const string FontPath = "Assets/StudentMaker/UIPrototype/Fonts/KoreanUI SDF.asset";

        static TMP_FontAsset CreatePersistentKoreanFont()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (existing != null) return existing;
            Directory.CreateDirectory(Path.GetDirectoryName(FontPath));
            string[] families = { "Malgun Gothic", "NanumGothic", "Noto Sans KR", "Gulim" };
            foreach (var f in families)
            {
                var fa = TMP_FontAsset.CreateFontAsset(f, "Regular", 72);
                if (fa == null) continue;
                AssetDatabase.CreateAsset(fa, FontPath);
                Debug.Log($"[StudentLifeUIGenerator] 한글 폰트 에셋 생성: {f}");
                return fa;
            }
            Debug.LogWarning("[StudentLifeUIGenerator] 한글 OS 폰트를 찾지 못했습니다. TMP 기본 폰트로 진행합니다.");
            return TMP_Settings.defaultFontAsset;
        }
    }
}
#endif
