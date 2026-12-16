using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

[CustomEditor(typeof(SpawnPoints))]
public class SpawnPointEditor : Editor
{
    public void OnSceneGUI()
    {
        SpawnPoints spawns = target as SpawnPoints;

        if (spawns == null || spawns.spawnPoints == null)
        {
            return;
        }

        Color color = Color.red;

        for (int i = 0; i < spawns.spawnPoints.Length; i++)
        {
            Vector3 pos1 = spawns.spawnPoints[i].pos1;
            Vector3 pos2 = spawns.spawnPoints[i].pos2;

            EditorGUI.BeginChangeCheck();
            Vector3 newPointPosition1 = Handles.PositionHandle(spawns.spawnPoints[i].pos1, Quaternion.identity);
            Vector3 newPointPosition2 = Handles.PositionHandle(spawns.spawnPoints[i].pos2, Quaternion.identity);

            if (EditorGUI.EndChangeCheck())
            {
                spawns.spawnPoints[i].pos1 = newPointPosition1;
                spawns.spawnPoints[i].pos2 = newPointPosition2;
            }


            Vector3[] verts = new Vector3[]
            {
                pos1,
                new Vector3(pos2.x, pos1.y, pos1.z),
                pos2,
                new Vector3(pos1.x, pos1.y, pos2.z)
            };

            Handles.DrawSolidRectangleWithOutline(verts, color, color);
        }
    }
}
