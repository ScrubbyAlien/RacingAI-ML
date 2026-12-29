using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using System.Linq;

public class PCGTrainHandler : MonoBehaviour
{
    [Header("Car Setup")]
    [SerializeField] private List<DriverAgent1> AICars;
    [SerializeField] private SpawnPoints spawnPoints;
    [SerializeField] private Corners corners;
    float timer;
    [SerializeField] private int trainLenght = 120;
    [SerializeField] private float carSize = 0.5f;

    private int spawnPointIndex;
    private List<DriverAgent1> carCrashed = new List<DriverAgent1>();


    [Header("Track Setup")]
    public List<TrackCorner> trackCorners = new List<TrackCorner>();
    public List<TrackStraight> trackStraights = new List<TrackStraight>();
    [SerializeField] private GameObject trackStart;
    private List<GameObject> trackComponents = new List<GameObject>();

    [Header("Track Variables")]
    [SerializeField] public int MaxStraightsInARow;
    [SerializeField] private int trackLenght;
    private Vector3 currentPos;
    private int turnCount;



    private void Awake()
    {
        timer = trainLenght;
        GenerateTrack();
        ResetCars();
    }

    private void GenerateTrack()
    {
        corners.cornerPoints = System.Array.Empty<Vector3>();

        currentPos = trackStart.transform.position;
        Quaternion baseRot = trackStart.transform.rotation;
        turnCount = 0; // -1 = left, 0 = straight (start heading), 1 = right
        int currentTrackLenght = trackLenght;

        while (currentTrackLenght > 0)
        {

            // Only allow skew straights when heading straight from the start (turnCount == 0)
            List<TrackStraight> allowedStraights;

            if (turnCount == 0)
            {
                allowedStraights = trackStraights;
            }
            else
            {
                allowedStraights = trackStraights.Where(s => !IsSkewStraight(s)).ToList();
            }

            if (allowedStraights.Count == 0)
                allowedStraights = trackStraights;

            TrackStraight straight = allowedStraights[Random.Range(0, allowedStraights.Count)];

            Quaternion straightRot = baseRot * Quaternion.Euler(0f, turnCount * 90f, 0f);
            int nrOfStraights = Random.Range(1, MaxStraightsInARow + 1);

            Vector3 rawCenter = new Vector3(straight.lenght / 2f, 0f, straight.startOffset);
            Vector3 rawEnd = straight.endPosition != Vector3.zero
                ? new Vector3(straight.endPosition.x, 0f, straight.endPosition.z)
                : new Vector3(straight.lenght, 0f, 0f);

            for (int i = 0; i < nrOfStraights && currentTrackLenght > 0; i++)
            {
                Vector3 spawnPos = currentPos + straightRot * rawCenter;
                GameObject track = Instantiate(straight.trackPrefab, spawnPos, straightRot);
                trackComponents.Add(track);

                currentPos += straightRot * rawEnd;
                currentTrackLenght--;
            }

            //Corner
            bool turnRight;
            if (turnCount >= 1)
                turnRight = false;
            else if (turnCount <= -1)
                turnRight = true;
            else
                turnRight = Random.value > 0.5f;

            //Place CornerCheckPoint
            corners.cornerPoints = corners.cornerPoints.Append(currentPos).ToArray();

            // Place Corner
            TrackCorner corner = trackCorners[Random.Range(0, trackCorners.Count)];
            rawCenter = new Vector3(corner.lenght.x / 2f, 0f, corner.lenght.z / 2f + corner.startOffset);
            rawEnd = new Vector3(corner.endPosition.x, 0f, corner.endPosition.z);

            if (turnRight)
            {
                Quaternion cornerRot = baseRot * Quaternion.Euler(0f, turnCount * 90f, 0f);
                Vector3 cornerSpawnPos = currentPos + cornerRot * rawCenter;
                GameObject track = Instantiate(corner.trackPrefab, cornerSpawnPos, cornerRot);
                trackComponents.Add(track);
                currentPos += cornerRot * rawEnd;
                turnCount++;
            }
            else
            {
                Quaternion cornerRot = baseRot * Quaternion.Euler(0f, (turnCount + 1) * 90f, 0f);
                Vector3 cornerSpawnPos = currentPos + cornerRot * (rawCenter - rawEnd);
                GameObject track = Instantiate(corner.trackPrefab, cornerSpawnPos, cornerRot);
                trackComponents.Add(track);
                currentPos += cornerRot * -rawEnd;
                turnCount--;
            }

            currentTrackLenght--;
        }
    }

    private void ResetCars()
    {
        spawnPointIndex = spawnPoints.GetSpawnPoint();

        Vector3[] carSpawnPoints = spawnPoints.GetSpawnPoints(spawnPointIndex, AICars.Count, carSize);

        for (int i = 0; i < AICars.Count; i++)
        {
            AICars[i].transform.position = carSpawnPoints[i];
            int randomRotation = Random.Range(0, 380);
            AICars[i].transform.rotation = Quaternion.Euler(0, randomRotation, 0);

            AICars[i].upcomingCornerIndex = spawnPoints.spawnPoints[spawnPointIndex].cornerID;

            AICars[i].car.ResetCarState();
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            DestoryTrack();
            trackComponents.Clear();
            GenerateTrack();
            ResetCars();
            EpisodeInterrupted();
            carCrashed.Clear();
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
        /*
        if (!carCrashed.Contains(car))
        {
            carCrashed.Add(car);

            Debug.Log(carCrashed.Count);

            if(carCrashed.Count > AICars.Count / 1.5f)
            {
                carCrashed.Clear();
                ResetCars();
                EpisodeInterrupted();
            }
        }
        */
    }

    private void DestoryTrack()
    {
        foreach(GameObject trackPiece in trackComponents)
        {
            Destroy(trackPiece);
            
        }
    }
    private bool IsSkewStraight(TrackStraight straight)
    {
        return !Mathf.Approximately(straight.endPosition.z, 0f)
            || !Mathf.Approximately(straight.startOffset, 0f);
    }   

}
