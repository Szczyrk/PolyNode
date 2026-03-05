using PolyNode.Models;
using PolyNode.Views;
using UnityEditor;
using UnityEngine;

namespace PolyNode.Editor
{
    [CustomEditor(typeof(GraphViewController))]
    public class GraphViewControllerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var view = (GraphViewController)target;

            GUILayout.Space(15);
            GUILayout.Label("🛠️ Node Tools", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Add: Create Object"))
            {
                view.currentGraph.nodes.Add(new CreateObjectNode());
                EditorUtility.SetDirty(view);
            }

            if (GUILayout.Button("Add: Transform Object"))
            {
                view.currentGraph.nodes.Add(new TransformObjectNode());
                EditorUtility.SetDirty(view);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Add: Set Variable"))
            {
                view.currentGraph.nodes.Add(new SetVariableNode());
                EditorUtility.SetDirty(view);
            }

            if (GUILayout.Button("Add: Compare Logic"))
            {
                view.currentGraph.nodes.Add(new CompareNode());
                EditorUtility.SetDirty(view);
            }

            EditorGUILayout.EndHorizontal();

            GUILayout.Space(15);
            GUILayout.Label("👁️ Visualization", EditorStyles.boldLabel);
            if (GUILayout.Button("Open Visual Graph", GUILayout.Height(30))) PolyNodeWindow.OpenWindow(view);
        }
    }
}