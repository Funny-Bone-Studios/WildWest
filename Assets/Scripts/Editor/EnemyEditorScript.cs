using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Enemy))]
public class EnemyEditorScript : Editor
{
    public override void OnInspectorGUI()
    {
        var enemy = (Enemy)target;

        // Draw default inspector properties
        DrawDefaultInspector();
        // Add buffer
        EditorGUILayout.Space();

        // Draw colored labels
        GUIStyle redStyle = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.red } };
        GUIStyle blueStyle = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.blue } };
        GUIStyle greenStyle = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.green } };

        EditorGUILayout.LabelField("Red: Edge Threshold", redStyle);
        EditorGUILayout.LabelField("Blue: NavMesh Radius", blueStyle);
        EditorGUILayout.LabelField("Green: Wander Radius", greenStyle);
    }
}
