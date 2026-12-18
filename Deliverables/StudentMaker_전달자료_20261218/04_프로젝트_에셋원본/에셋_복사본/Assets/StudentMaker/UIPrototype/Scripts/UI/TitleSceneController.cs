using UnityEngine;
using UnityEngine.SceneManagement;

namespace StudentMaker.UI
{
    public class TitleSceneController : MonoBehaviour
    {
        public const string GameScenePath = "Assets/StudentMaker/UIPrototype/Scenes/StudentLifeUI.unity";
        public static bool StartRequested { get; private set; }
        bool starting;

        void Start()
        {
            // Use the same landscape-safe title/menu instead of the legacy desktop splash layout.
            if (!starting) SceneManager.LoadScene(GameScenePath);
        }

        public void StartGame()
        {
            if (starting) return;
            starting = true;
            StartRequested = true;
            SceneManager.LoadScene(GameScenePath);
        }

        public static bool ConsumeStartRequest()
        {
            bool requested = StartRequested;
            StartRequested = false;
            return requested;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState() => StartRequested = false;

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
