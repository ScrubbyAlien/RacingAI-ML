using Unity.VisualScripting;
using UnityEngine;

public class SpawnPoints : MonoBehaviour
{
    public SpawnPoint[] spawnPoints;


    public int GetSpawnPoint()
    {
        int random = Random.Range(0, spawnPoints.Length);

        return random;
    }
}

[System.Serializable]
public struct SpawnPoint
{
    public Vector3 pos1;
    public Vector3 pos2;
    public int cornerID;
    public float angle;
}
