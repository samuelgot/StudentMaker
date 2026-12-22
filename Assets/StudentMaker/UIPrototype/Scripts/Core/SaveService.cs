using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace StudentMaker.Core
{
    /// <summary>
    /// persistentDataPath 아래 버전이 있는 JSON 저장. 임시 파일 기록 → 이전 정상본 백업 → 교체.
    /// </summary>
    public class SaveService : MonoBehaviour
    {
        public const int SchemaVersion = 1;
#if UNITY_EDITOR
        // Editor demonstrations and regression checks use an isolated profile, never the player's files.
        public static string EditorFolderOverride;
        public static string Folder => string.IsNullOrEmpty(EditorFolderOverride)
            ? Path.Combine(Application.persistentDataPath, "StudentMakerUI") : EditorFolderOverride;
#elif UNITY_STANDALONE_WIN
        public static string Folder => GraduationCheck.Enabled
            ? GraduationCheck.Profile : Path.Combine(Application.persistentDataPath, "StudentMakerUI");
#else
        public static string Folder => Path.Combine(Application.persistentDataPath, "StudentMakerUI");
#endif
        public static string SavePath => Path.Combine(Folder, "save_v1.json");
        public static string SettingsPath => Path.Combine(Folder, "settings_v1.json");

        /// <summary>테스트용: true면 다음 저장을 강제로 실패시킨다.</summary>
        public static bool SimulateFailureOnce;

        public static string LastError { get; private set; }

        static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public static bool WriteAtomic(string path, string json)
        {
            try
            {
                if (SimulateFailureOnce) { SimulateFailureOnce = false; throw new IOException("시뮬레이션된 저장 실패"); }
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string tmp = path + ".tmp";
                string bak = path + ".bak";
                File.WriteAllText(tmp, json, Utf8NoBom);
                if (File.Exists(path))
                {
                    File.Copy(path, bak, true);
                    File.Delete(path);
                }
                File.Move(tmp, path);
                LastError = null;
                return true;
            }
            catch (Exception e)
            {
                LastError = e.Message;
                Debug.LogWarning("[SaveService] 저장 실패: " + e.Message);
                return false;
            }
        }

        static T ReadJson<T>(string path) where T : class
        {
            try
            {
                if (!File.Exists(path)) return null;
                var text = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(text)) return null;
                return JsonUtility.FromJson<T>(text);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveService] {Path.GetFileName(path)} 읽기 실패: {e.Message}");
                return null;
            }
        }

        public static SaveRoot LoadRoot()
        {
            var root = ReadJson<SaveRoot>(SavePath) ?? ReadJson<SaveRoot>(SavePath + ".bak");
            if (root == null) return new SaveRoot();
            if (root.schemaVersion != SchemaVersion)
                Debug.LogWarning($"[SaveService] 저장 버전 {root.schemaVersion} → {SchemaVersion}");
            root.schemaVersion = SchemaVersion;
            return root;
        }

        public static bool SaveData(SaveRoot root)
        {
            root.schemaVersion = SchemaVersion;
            root.savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            return WriteAtomic(SavePath, JsonUtility.ToJson(root, true));
        }

        public static AppSettings LoadSettings() => ReadJson<AppSettings>(SettingsPath) ?? new AppSettings();
        public static bool SaveSettings(AppSettings s) => WriteAtomic(SettingsPath, JsonUtility.ToJson(s, true));

        /// <summary>테스트용 전체 초기화.</summary>
        public static void DeleteAll()
        {
            foreach (var p in new[] { SavePath, SavePath + ".bak", SavePath + ".tmp", SettingsPath, SettingsPath + ".bak" })
                if (File.Exists(p)) File.Delete(p);
        }
    }
}
