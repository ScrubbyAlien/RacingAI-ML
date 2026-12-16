using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class TrainHandler : MonoBehaviour
{
    [SerializeField] private List<DriverAgent1> AICars;
    [SerializeField] private int nrOfCars = 8;
    [SerializeField] private SpawnPoints spawnPoints;
    [SerializeField] private Corners corners;
    //private List<DriverAgent1> agents;
    float timer;
    [SerializeField] private int trainLenght = 120;

    private void Start()
    {
        timer = trainLenght;
    }
 
    private void ResetCars()
    {
        int spawnPointIndex = spawnPoints.GetSpawnPoint();
        
        foreach(DriverAgent1 car  in AICars)
        {
            car.rb.Move(spawnPoints.spawnPoints[spawnPointIndex].pos1, Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0));

            car.upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;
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
