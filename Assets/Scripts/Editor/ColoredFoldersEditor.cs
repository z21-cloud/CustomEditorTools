using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;


#if UNITY_EDITOR
using UnityEditor;

namespace Z21.CustomEditor
{
    [InitializeOnLoad]
    internal static class ColoredFoldersEditor
    {
        static ColoredFoldersEditor()
        {
            Debug.Log("Reload");

            EditorApplication.projectWindowItemOnGUI -= OnGUI;
            EditorApplication.projectWindowItemOnGUI += OnGUI;
        }

        private static void OnGUI(string guid, Rect selectionRect)
        {
            /*if (Selection.activeObject == null) return;

            string activeObjectPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            string activeObjectGuid = AssetDatabase.GUIDFromAssetPath(activeObjectPath).ToString();

            if (activeObjectGuid == guid) Debug.Log($"Rect : {selectionRect}");
            */

            if(selectionRect.x > 15)
            {

            }

            // EditorGUI.DrawRect(selectionRect, Color.red);
        }
    }
}

#endif
