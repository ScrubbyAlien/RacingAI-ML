using System;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Corners))]
public class CornersEditor : Editor
{
    private SerializedProperty cornerPoints;
    
    public void OnEnable() {
        cornerPoints = serializedObject.FindProperty("cornerPoints");
    }

    public void OnSceneGUI() {
        
        Corners corners = target as Corners;
        
        for (int i = 0; i < cornerPoints.arraySize; i++) {
            SerializedProperty cornerPoint = cornerPoints.GetArrayElementAtIndex(i);
            Vector3 pointPosition = cornerPoint.vector3Value;
            EditorGUI.BeginChangeCheck();
            Vector3 newPointPosition = Handles.PositionHandle(pointPosition, Quaternion.identity);
            Handles.Label(pointPosition + Vector3.up, $"Corner {i}");
            if (EditorGUI.EndChangeCheck()) {
                Undo.RecordObject(corners, $"change corner point index {i}");
                corners.cornerPoints[i] = newPointPosition;
            }
            // cornerPoint.vector3Value = Handles.PositionHandle(cornerPoint.vector3Value, Quaternion.identity);
            // if (serializedObject.hasModifiedProperties) {
            //     serializedObject.ApplyModifiedProperties();
            // }
        }
    }
}
