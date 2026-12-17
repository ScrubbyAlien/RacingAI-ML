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

    private int spawnPointIndex;

    private void Start()
    {
        timer = trainLenght;
    }
 
    private void ResetCars()
    {
        spawnPointIndex = spawnPoints.GetSpawnPoint();

        Vector3[] carSpawnPoints = spawnPoints.GetSpawnPoints(spawnPointIndex, AICars.Count, carSize);

        for(int i = 0; i < AICars.Count; i++)
        {
            AICars[i].transform.position = carSpawnPoints[i];
            AICars[i].transform.rotation = Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0);

            AICars[i].upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;

            AICars[i].car.ResetCarState();
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            ResetCars();
            EpisodeInterrupted();
            timer = trainLenght;
        }
    }

    private void EpisodeInterrupted()
    {
        for (int i = 0; i < AICars.Count; i++)
        {
            AICars[i].EpisodeInterrupted();
        }
    }

    public void ResetMePlease(DriverAgent1 car)
    {
        Vector3[] carSpawnPoints = spawnPoints.GetSpawnPoints(spawnPointIndex, AICars.Count, carSize);

        car.transform.position = carSpawnPoints[0];
        car.transform.rotation = Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0);

        car.upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;

        car.car.ResetCarState();
        car.EndEpisode();
    }
}
