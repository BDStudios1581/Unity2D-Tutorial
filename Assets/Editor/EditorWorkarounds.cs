using System;
using UnityEditor;
using UnityEngine;

namespace EditorWorkarounds
{
    [InitializeOnLoad]
    public static class InspectorStylesReloadGuard
    {
        private static UnityEngine.Object[] _cachedSelection;

        static InspectorStylesReloadGuard()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;
            AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;

            AssemblyReloadEvents.afterAssemblyReload -= OnAfterAssemblyReload;
            AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
        }

        private static void OnBeforeAssemblyReload()
        {
            // Temporarily clear selection before reload so Inspector/PropertyEditor
            // avoids triggering PropertyEditor+Styles.<cctor> during reload.
            if (Selection.objects != null && Selection.objects.Length > 0)
            {
                _cachedSelection = Selection.objects;
                Selection.objects = Array.Empty<UnityEngine.Object>();
            }
        }

        private static void OnAfterAssemblyReload()
        {
            if (_cachedSelection != null && _cachedSelection.Length > 0)
            {
                var toRestore = _cachedSelection;
                _cachedSelection = null;

                // Restore on next editor tick once GUI/EditorStyles are ready
                EditorApplication.delayCall += () =>
                {
                    Selection.objects = toRestore;
                    RepaintInspectors();
                };
            }
        }

        [MenuItem("Tools/Editor Fixes/Refresh Inspector Windows")]
        public static void RefreshInspectors()
        {
            var inspectorType = typeof(EditorWindow).Assembly.GetType("UnityEditor.InspectorWindow");
            if (inspectorType == null) return;

            var windows = Resources.FindObjectsOfTypeAll(inspectorType) as EditorWindow[];
            if (windows == null || windows.Length == 0)
            {
                EditorWindow.GetWindow(inspectorType);
                return;
            }

            foreach (var window in windows)
            {
                if (window == null) continue;
                window.Close();
            }

            EditorWindow.GetWindow(inspectorType);
        }

        private static void RepaintInspectors()
        {
            var inspectorType = typeof(EditorWindow).Assembly.GetType("UnityEditor.InspectorWindow");
            if (inspectorType == null) return;

            var windows = Resources.FindObjectsOfTypeAll(inspectorType) as EditorWindow[];
            if (windows == null) return;

            foreach (var window in windows)
            {
                if (window != null)
                    window.Repaint();
            }
        }
    }
}