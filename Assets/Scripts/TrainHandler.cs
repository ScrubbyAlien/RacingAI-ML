using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class TrainHandler : MonoBehaviour
{
    [SerializeField] private GameObject AICarPrefab;
    [SerializeField] private int nrOfCars = 8;
    [SerializeField] private SpawnPoints spawnPoints;
    [SerializeField] private Corners corners;
    private List<DriverAgent1> agents;
    float timer;
    [SerializeField] private int trainLenght = 120;

    private void Start()
    {
        SetUpCars();
    }

    private void SetUpCars()
    {
        agents = new List<DriverAgent1>();

        int spawnPointIndex = spawnPoints.GetSpawnPoint();


        for (int i = 0; i < nrOfCars; i++)
        {
            GameObject car = Instantiate(AICarPrefab, spawnPoints.spawnPoints[spawnPointIndex].pos1, Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0));

            DriverAgent1 agent = car.GetComponent<DriverAgent1>();
            agent.corners = corners;
            agent.upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;
            agents.Add(agent);

        }

        timer = trainLenght;
    }


    private void ResetetCars()
    {
        foreach (DriverAgent1 agent in agents)
        {
            agent.EpisodeInterrupted();
            Destroy(agent.gameObject);
        }

        agents = new List<DriverAgent1>();

        int spawnPointIndex = spawnPoints.GetSpawnPoint();

        
        for(int i = 0; i < nrOfCars; i++)
        {
            GameObject car = Instantiate(AICarPrefab, spawnPoints.spawnPoints[spawnPointIndex].pos1, Quaternion.Euler(0, spawnPoints.spawnPoints[spawnPointIndex].angle, 0));

            DriverAgent1 agent = car.GetComponent<DriverAgent1>();
            agent.corners = corners;
            agent.upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;
            agents.Add(agent);
           
        }
    }

    private void FixedUpdate()
    {
        
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            ResetetCars();

            timer = trainLenght;
        }
    }
}
