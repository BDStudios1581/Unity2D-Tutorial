#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

public class AutoAttachWindow : EditorWindow
{
    private const string PendingQueueKey = "AutoAttach_PendingQueueJson";

    [Serializable]
    private class PendingAttachment
    {
        public string objectId;
        public string scriptPath;
    }

    [Serializable]
    private class PendingQueueData
    {
        public List<PendingAttachment> items = new List<PendingAttachment>();
    }

    private GameObject targetObject;
    private MonoScript scriptAsset;
    private List<PendingAttachment> pendingQueue = new List<PendingAttachment>();

    [MenuItem("Tools/Auto Attach Script Window")]
    public static void ShowWindow()
    {
        GetWindow<AutoAttachWindow>("Auto Attach Script");
    }

    private void OnEnable()
    {
        LoadQueue();
    }

    private void OnGUI()
    {
        GUILayout.Label("Queue Script Attachment", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        targetObject = (GameObject)EditorGUILayout.ObjectField(
            "Target GameObject",
            targetObject,
            typeof(GameObject),
            true
        );

        scriptAsset = (MonoScript)EditorGUILayout.ObjectField(
            "C# Script (.cs)",
            scriptAsset,
            typeof(MonoScript),
            false
        );

        EditorGUILayout.Space(8);

        GUI.enabled = targetObject != null && scriptAsset != null;
        if (GUILayout.Button("Compile & Attach Script", GUILayout.Height(30)))
        {
            QueueAttachment(targetObject, scriptAsset);
        }
        GUI.enabled = true;

        EditorGUILayout.Space(8);
        GUILayout.Label($"Queued Items: {pendingQueue.Count}", EditorStyles.miniBoldLabel);

        if (pendingQueue.Count > 0)
        {
            EditorGUILayout.HelpBox("Waiting for compilation to finish before attaching...", MessageType.Info);
            if (GUILayout.Button("Clear Queue Now"))
            {
                ClearQueueAndFields();
            }
        }
    }

    private void QueueAttachment(GameObject target, MonoScript script)
    {
        string scriptPath = AssetDatabase.GetAssetPath(script);
        string globalObjectId = GlobalObjectId.GetGlobalObjectIdSlow(target).ToString();

        // Prevent duplicate identical entry in the queue
        bool alreadyQueued = pendingQueue.Exists(x =>
            x.objectId == globalObjectId &&
            string.Equals(x.scriptPath, scriptPath, StringComparison.OrdinalIgnoreCase));

        if (alreadyQueued)
        {
            Debug.LogWarning($"AutoAttach: '{script.name}' is already queued for '{target.name}'.");
            return;
        }

        // If already compiled, prevent attaching a second copy onto the GameObject
        Type existingType = script.GetClass();
        if (existingType != null && target.GetComponent(existingType) != null)
        {
            Debug.LogWarning($"AutoAttach: '{existingType.Name}' is already attached to '{target.name}'. Duplicate skipped.");
            return;
        }

        pendingQueue.Add(new PendingAttachment
        {
            objectId = globalObjectId,
            scriptPath = scriptPath
        });

        SaveQueue();
        AssetDatabase.Refresh();
        TryAttachQueued();
        LoadQueue();
        Repaint();
    }

    private static void ClearQueueAndFields()
    {
        EditorPrefs.DeleteKey(PendingQueueKey);
        AutoAttachWindow[] windows = Resources.FindObjectsOfTypeAll<AutoAttachWindow>();
        foreach (AutoAttachWindow win in windows)
        {
            win.pendingQueue.Clear();
            win.targetObject = null;
            win.scriptAsset = null;
            win.Repaint();
        }
    }

    private void LoadQueue()
    {
        string json = EditorPrefs.GetString(PendingQueueKey, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            pendingQueue.Clear();
            return;
        }

        PendingQueueData data = JsonUtility.FromJson<PendingQueueData>(json);
        pendingQueue = data?.items ?? new List<PendingAttachment>();
    }

    private void SaveQueue()
    {
        PendingQueueData data = new PendingQueueData { items = pendingQueue };
        EditorPrefs.SetString(PendingQueueKey, JsonUtility.ToJson(data));
    }

    [InitializeOnLoadMethod]
    private static void RegisterCallback()
    {
        // Reset the queued list back to zero whenever Ctrl+R / Refresh / domain reload occurs
        CompilationPipeline.compilationStarted -= OnCompilationStarted;
        CompilationPipeline.compilationStarted += OnCompilationStarted;
        EditorApplication.update -= TryAttachQueued;
        EditorApplication.update += TryAttachQueued;
    }

    private static void OnCompilationStarted(object _)
    {
        ClearQueueAndFields();
    }

    private static void TryAttachQueued()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            return;
        }

        string json = EditorPrefs.GetString(PendingQueueKey, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return;
        }

        PendingQueueData data = JsonUtility.FromJson<PendingQueueData>(json);
        EditorPrefs.DeleteKey(PendingQueueKey);

        if (data?.items == null || data.items.Count == 0)
        {
            ClearQueueAndFields();
            return;
        }

        foreach (PendingAttachment entry in data.items)
        {
            MonoScript loadedScript = AssetDatabase.LoadAssetAtPath<MonoScript>(entry.scriptPath);
            if (loadedScript == null)
            {
                Debug.LogWarning($"AutoAttach: Could not find script at {entry.scriptPath}");
                continue;
            }

            Type componentType = loadedScript.GetClass();
            if (componentType == null || !typeof(Component).IsAssignableFrom(componentType))
            {
                Debug.LogWarning($"AutoAttach: '{loadedScript.name}' is not a valid Component.");
                continue;
            }

            if (GlobalObjectId.TryParse(entry.objectId, out GlobalObjectId globalId))
            {
                GameObject target = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(globalId) as GameObject;
                if (target == null)
                {
                    continue;
                }

                // Final safety check so the same component is never attached twice
                if (target.GetComponent(componentType) != null)
                {
                    Debug.LogWarning($"AutoAttach: '{componentType.Name}' is already on '{target.name}'. Duplicate skipped.");
                    continue;
                }

                Undo.AddComponent(target, componentType);
                EditorUtility.SetDirty(target);
                Debug.Log($"AutoAttach: Attached '{componentType.Name}' to '{target.name}'.");
            }
        }

        ClearQueueAndFields();
    }
}
#endif