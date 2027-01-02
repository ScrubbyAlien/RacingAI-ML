using NUnit.Framework;
using System.Collections.Generic;
using Unity.MLAgents;
using UnityEngine;

public class TrainHandler : MonoBehaviour
{
    [SerializeField] private List<DriverAgent1> AICars;
    [SerializeField] private List<DriverAgent2> AICars2;
    [SerializeField] public  List<DriverAgent3> AICars3; 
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

        int carsCount = 8;

        Vector3[] carSpawnPoints = spawnPoints.GetSpawnPoints(spawnPointIndex, carsCount, carSize);

        for(int i = 0; i < AICars.Count; i++)
        {
            AICars[i].transform.position = carSpawnPoints[i];
            AICars[i].transform.rotation = Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0);

            AICars[i].upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;

            AICars[i].car.ResetCarState();
        }
        
        for(int i = 0; i < AICars2.Count; i++)
        {
            AICars2[i].transform.position = carSpawnPoints[i];
            AICars2[i].transform.rotation = Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0);
                  
            AICars2[i].upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;
                  
            AICars2[i].car.ResetCarState();
        }

        for (int i = 0; i < AICars3.Count; i++)
        {
            if (AICars3[i] != null)
            {
                AICars3[i].transform.position = carSpawnPoints[i];
                AICars3[i].transform.rotation = Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0);

                AICars3[i].upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;

                AICars3[i].car.ResetCarState();
            } 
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
        
        for (int i = 0; i < AICars2.Count; i++)
        {
            AICars2[i].EpisodeInterrupted();
        }

        for (int i = 0; i < AICars3.Count; i++)
        {
            if(AICars3[i] != null)
            {
                AICars3[i].EpisodeInterrupted();
            }
        }
    }

    public void ResetMePlease(DriverAgent1 car) {
        int carsCount = 8;
        Vector3[] carSpawnPoints = spawnPoints.GetSpawnPoints(spawnPointIndex, carsCount, carSize);

        car.transform.position = carSpawnPoints[0];
        car.transform.rotation = Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0);

        car.upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;

        car.car.ResetCarState();
        car.EndEpisode();
    }
}
