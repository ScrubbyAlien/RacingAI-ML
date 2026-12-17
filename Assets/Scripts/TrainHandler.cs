using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class TrainHandler : MonoBehaviour
{
    [SerializeField] private List<DriverAgent1> AICars;
    [SerializeField] private SpawnPoints spawnPoints;
    [SerializeField] private Corners corners;
    //private List<DriverAgent1> agents;
    float timer;
    [SerializeField] private int trainLenght = 120;
    [SerializeField] private float carSize = 0.5f;

    private void Start()
    {
        timer = trainLenght;
    }
 
    private void ResetCars()
    {
        int spawnPointIndex = spawnPoints.GetSpawnPoint();

        Vector3[] carSpawnPoints = spawnPoints.GetSpawnPoints(spawnPointIndex, AICars.Count, carSize);

        for(int i = 0; i < AICars.Count; i++)
        {
            AICars[i].rb.Move(carSpawnPoints[i], Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0));

            AICars[i].upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;

            AICars[i].car.turnStrength = 0;

            AICars[i].EpisodeInterrupted();
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            ResetCars();

            timer = trainLenght;
        }
    }
}
