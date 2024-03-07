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
        GUIStyle yellowStyle = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.yellow } };
        GUIStyle magentaStyle = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.magenta } };
        GUIStyle cyanStyle = new GUIStyle(GUI.skin.label) { normal = { textColor = Color.cyan } };

        // create header
        EditorGUILayout.LabelField("Gizmo Key", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Red: Edge Threshold", redStyle);
        EditorGUILayout.LabelField("Blue: NavMesh Radius", blueStyle);
        EditorGUILayout.LabelField("Green: Wander Radius", greenStyle);
        EditorGUILayout.LabelField("Yellow: Chase Range", yellowStyle);
        EditorGUILayout.LabelField("Magenta: Chase Stop Distance", magentaStyle);
        EditorGUILayout.LabelField("Cyan: Attack Distance", cyanStyle);
    }
}
