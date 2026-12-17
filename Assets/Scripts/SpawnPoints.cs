using System.Collections.Generic;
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

    public Vector3[] GetSpawnPoints(int spawnPointIndex, int nrOfCars, float carSize)
    {
        SpawnPoint area = spawnPoints[spawnPointIndex];

        float minX = Mathf.Min(area.pos1.x, area.pos2.x);
        float maxX = Mathf.Max(area.pos1.x, area.pos2.x);
        float minZ = Mathf.Min(area.pos1.z, area.pos2.z);
        float maxZ = Mathf.Max(area.pos1.z, area.pos2.z);

        float width = maxX - minX;
        float length = maxZ - minZ;

        int carsPerWidth = Mathf.FloorToInt(width / carSize);
        int carsPerLength = Mathf.FloorToInt(length / carSize);

        List<Vector3> availableSpots = new List<Vector3>();
        float halfCar = carSize * 0.5f;

        for (int w = 0; w < carsPerWidth; w++)
        {
            for (int l = 0; l < carsPerLength; l++)
            {
                float x = minX + (w * carSize) + halfCar;
                float z = minZ + (l * carSize) + halfCar;
                availableSpots.Add(new Vector3(x, area.pos1.y, z));
            }
        }

        int actualCount = Mathf.Min(nrOfCars, availableSpots.Count);
        Vector3[] carSpawnPoints = new Vector3[actualCount];

        for (int i = 0; i < actualCount; i++)
        {
            int randomIndex = Random.Range(0, availableSpots.Count);
            carSpawnPoints[i] = availableSpots[randomIndex];
            availableSpots.RemoveAt(randomIndex);
        }

        return carSpawnPoints;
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
