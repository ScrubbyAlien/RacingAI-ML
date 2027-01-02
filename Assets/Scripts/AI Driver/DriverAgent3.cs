using System;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.InputSystem;

public class DriverAgent3 : Agent
{
    [SerializeField]
    private bool logRewards;
    [SerializeField]
    private Camera carCamera;
    InputAction accelerate;
    InputAction brake;
    InputAction turn;


    public Corners corners;
    public CarLogic car;
    public Rigidbody rb;
    public int upcomingCornerIndex;

    [SerializeField] private TrainHandler trainHandler;
    [SerializeField] private PCGTrainHandler pCGTrainHandler;
    private int nrOfCars = 8;

    private int followingCornerIndex => corners.GetOffsetIndex(upcomingCornerIndex, 1);
    private int previousCornerIndex => corners.GetOffsetIndex(upcomingCornerIndex, -1);
    private Vector3 upcommingCornerPos => corners.cornerPoints[upcomingCornerIndex];
    private Vector3 followingCornerPos => corners.cornerPoints[followingCornerIndex];
    private Vector3 previousCornerPosition => corners.cornerPoints[previousCornerIndex];
    private bool takingCorner;

    private float distanceToNextCorner => (upcommingCornerPos - transform.position).magnitude;
    private float previousDistanceToCorner;
    private bool passedThroughPreviousCorner;
    private bool scrubbingWall;
    private int passedCornersWithoutMistake;

    private void Start()
    {
        previousDistanceToCorner = distanceToNextCorner;
        BehaviorParameters behaviorParameters = GetComponent<BehaviorParameters>();
        if (behaviorParameters.BehaviorType == BehaviorType.HeuristicOnly) carCamera.gameObject.SetActive(true);

        accelerate = InputSystem.actions.FindAction("Accelerate");
        brake = InputSystem.actions.FindAction("Brake");
        turn = InputSystem.actions.FindAction("Turn");
    }

    //Inputs here
    public override void CollectObservations(VectorSensor sensor)
    {
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        sensor.AddObservation(localVelocity);

        //Add corner logic

        Vector3 localUpcomingCorner = transform.InverseTransformPoint(upcommingCornerPos);
        Vector3 localFollowingCorner = transform.InverseTransformPoint(followingCornerPos);

        sensor.AddObservation(localUpcomingCorner);
        sensor.AddObservation(localFollowingCorner);
        for(int i = 0; i < nrOfCars; i++)
        {
            Vector3 carPos;
            if (trainHandler.AICars3[i] != null)
            {
                carPos = transform.InverseTransformPoint(trainHandler.AICars3[i].transform.position);
            }
            else
            {
                carPos = new Vector3(0, 0, -1000);
            }
            sensor.AddObservation(carPos);
        }
    }

    //On reset on agent aka when it spawns
    public override void OnEpisodeBegin()
    {
        car.ResetCarState();
        takingCorner = false;
        passedThroughPreviousCorner = false;
        scrubbingWall = false;
        passedCornersWithoutMistake = 0;
        previousDistanceToCorner = distanceToNextCorner;
    }

    //Outputs here
    public override void OnActionReceived(ActionBuffers actions)
    {
        if (!car.canDrive)
        {
            return;
        }
        int accelerate = actions.DiscreteActions[0];
        int brake = actions.DiscreteActions[1];
        int turn = actions.DiscreteActions[2];


        //Debug.Log($"turn: {turn}");

        car.SetAccelerate(accelerate > 0);
        car.SetBrake(brake > 0);

        if (turn == 0)
        {
            car.Turn(-1);
        }
        else if (turn == 1)
        {
            car.Turn(0);
        }
        else if (turn == 2)
        {
            car.Turn(1);
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<int> discrete = actionsOut.DiscreteActions;
        discrete[0] = accelerate.IsPressed() ? 1 : 0;
        discrete[1] = brake.IsPressed() ? 1 : 0;
        float turnValue = turn.ReadValue<float>();

        if (turnValue > 0.1)
        {
            discrete[2] = 2;
        }
        else if (turnValue < -0.1)
        {
            discrete[2] = 0;
        }
        else
        {
            discrete[2] = 1;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            GiveRewardConstant(-1, logRewards, "collide wall");
            passedCornersWithoutMistake = 0;

            if (trainHandler != null)
            {
                // trainHandler.ResetMePlease(this);
            }

            /*
            if (pCGTrainHandler != null)
            {
                pCGTrainHandler.ResetMePlease(this);
            }
            */

        }
        else if (collision.gameObject.CompareTag("Car"))
        {
            GiveRewardConstant(-0.2f, logRewards, "collide car");
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            scrubbingWall = true;
            passedCornersWithoutMistake = 0;
        }
    }

    private void FixedUpdate()
    {
        if (!takingCorner && corners.PositionInCornerRadius(transform.position, upcomingCornerIndex))
        {
            upcomingCornerIndex = followingCornerIndex;
            previousDistanceToCorner = distanceToNextCorner;
            passedCornersWithoutMistake++;
            GiveRewardDynamic(passedCornersWithoutMistake, 0.1f, logRewards, "consistency");
            takingCorner = true;
        }
        else if (!takingCorner && corners.PositionInCornerRadius(transform.position, previousCornerIndex))
        {
            /*
            upcomingCornerIndex = previousCornerIndex;
            previousDistanceToCorner = distanceToNextCorner;
            passedThroughPreviousCorner = true;
            passedCornersWithoutMistake = 0;
            takingCorner = true;
            */
        }
        else if (takingCorner &&
                 !corners.PositionInCornerRadius(transform.position, previousCornerIndex) &&
                 !corners.PositionInCornerRadius(transform.position, upcomingCornerIndex))
        {
            takingCorner = false;
        }

        GiveRewards();
    }



    private void GiveRewards()
    {
        float distanceToCorner = distanceToNextCorner;
        float progress = previousDistanceToCorner - distanceToCorner;
        previousDistanceToCorner = distanceToCorner;
        GiveRewardDynamic(progress, 0.1f, logRewards, "progress");
        //GiveRewardDynamic(car.currentSpeed, 0.001f, logRewards, "speed"); 

        if (passedThroughPreviousCorner)
        {
            GiveRewardConstant(-1, logRewards, "wrong way");
            passedThroughPreviousCorner = false;
        }

        if (scrubbingWall)
        {
            GiveRewardConstant(-0.1f, logRewards, "scrubbing wall");
            scrubbingWall = false;
        }

        //If the car is facing away from the upcomming corner gives negative reward.
        Vector3 diretion = (upcommingCornerPos - transform.position).normalized;

        float dotProduct = Vector3.Dot(transform.forward, diretion);

        if (dotProduct < 0.2f)
        {
            GiveRewardConstant(-0.001f, logRewards, "facingCorner");
        }

    }

    private void GiveRewardDynamic(float raw, float modifier = 1f, bool log = false, string name = "")
    {
        float reward = raw * modifier;
        AddReward(reward);
        if (log) Debug.Log($"Reward for {name}. raw: {raw} | mod: {modifier} | reward: {reward}");
    }

    private void GiveRewardConstant(float reward, bool log, string name)
    {
        AddReward(reward);
        if (log) Debug.Log($"Reward for {name}: {reward}");
    }

}
