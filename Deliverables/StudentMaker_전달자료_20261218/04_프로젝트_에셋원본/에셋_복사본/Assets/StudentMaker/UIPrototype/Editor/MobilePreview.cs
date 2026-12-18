using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace StudentMaker.Editor
{
    /// <summary>Editor-only exact viewport presets for repeatable mobile layout review.</summary>
    public static class MobilePreview
    {
        public static void SetSize(int width, int height)
        {
            var assembly = typeof(EditorWindow).Assembly;
            var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
            var singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            var sizes = singleton.GetProperty("instance").GetValue(null);
            var groupType = assembly.GetType("UnityEditor.GameViewSizeGroupType");
            var group = sizesType.GetMethod("GetGroup").Invoke(sizes, new[] { Enum.Parse(groupType, "Standalone") });
            var groupClass = group.GetType();
            var sizeType = assembly.GetType("UnityEditor.GameViewSize");
            var sizeEnum = assembly.GetType("UnityEditor.GameViewSizeType");
            string label = $"StudentMaker Mobile {width}x{height}";
            var size = Activator.CreateInstance(sizeType, new[] { Enum.Parse(sizeEnum,"FixedResolution"), (object)width, height, label });
            groupClass.GetMethod("AddCustomSize").Invoke(group, new[] { size });
            int builtIn = (int)groupClass.GetMethod("GetBuiltinCount").Invoke(group,null);
            int custom = (int)groupClass.GetMethod("GetCustomCount").Invoke(group,null);
            var viewType = assembly.GetType("UnityEditor.GameView");
            var view = EditorWindow.GetWindow(viewType);
            viewType.GetProperty("selectedSizeIndex", BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,builtIn+custom-1);
            view.Focus(); view.Repaint();
        }
    }
}
