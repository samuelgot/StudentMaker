using System;
using System.IO;
using StudentMaker.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StudentMaker.Editor
{
    public static class MobileSceneInstaller
    {
        public static string LastBackup { get; private set; }
        [MenuItem("StudentMaker/Mobile/Install Mobile UI In Current Scene")]
        public static void InstallCurrentScene()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Exit Play Mode before installing a scene preview.");
            var scene = SceneManager.GetActiveScene();
            if (scene.path != TitleSceneController.GameScenePath) throw new InvalidOperationException("Open StudentLifeUI scene first.");
            var flow = UnityEngine.Object.FindAnyObjectByType<GameFlow>();
            if (!flow) throw new InvalidOperationException("No GameFlow in the current scene.");
            const string backupDir = "Assets/StudentMaker/UIPrototype/Scenes/Backups";
            Directory.CreateDirectory(backupDir);
            LastBackup = backupDir + "/StudentLifeUI_before_mobile_install_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".unity";
            // Save-as-copy captures current UNSAVED edits too, before replacing the authorized UI hierarchy.
            if (!EditorSceneManager.SaveScene(scene, LastBackup, true)) throw new IOException("Could not preserve the existing scene.");
            Undo.RegisterFullObjectHierarchyUndo(flow.gameObject, "Install mobile UI scene");
            flow.RebuildMobileEditorPreview();
            PersistPreviewSprites(flow.canvas);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Could not save the mobile scene.");
            Debug.Log("Mobile UI installed in saved edit-mode scene. Backup: " + LastBackup);
        }

        static void PersistPreviewSprites(Canvas canvas)
        {
            const string folder = "Assets/StudentMaker/UIPrototype/Art/ScenePreviewSprites";
            Directory.CreateDirectory(folder);
            foreach (var image in canvas.GetComponentsInChildren<Image>(true))
            {
                var sprite = image.sprite;
                if (!sprite || EditorUtility.IsPersistent(sprite)) continue;
                string texturePath = AssetDatabase.GetAssetPath(sprite.texture);
                string key = AssetDatabase.AssetPathToGUID(texturePath) + sprite.rect + sprite.border + sprite.pixelsPerUnit;
                string path = folder + "/preview_" + Hash128.Compute(key) + ".asset";
                var saved = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (!saved)
                {
                    sprite.name = "Preview_" + sprite.texture.name;
                    AssetDatabase.CreateAsset(sprite, path);
                    saved = sprite;
                    AssetDatabase.SaveAssetIfDirty(saved);
                }
                image.sprite = saved;
            }
        }
    }
}
