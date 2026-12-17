using System;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DriverAgent1 : Agent
{
    [SerializeField]
    private bool manualControl;
    [SerializeField]
    private bool logRewards;
    [SerializeField]
    private Camera carCamera;
    InputAction accelerate;
    InputAction brake;
    InputAction turn;
    
    
    public Corners corners;
    [SerializeField]
    CarLogic car;
    public Rigidbody rb;
    public int upcomingCornerIndex;
    private int followingCornerIndex => (upcomingCornerIndex + 1) % corners.cornerPoints.Length;
    private int previousCornerIndex => (upcomingCornerIndex - 1) % corners.cornerPoints.Length;
    private Vector3 upcommingCornerPos => corners.cornerPoints[upcomingCornerIndex];
    private Vector3 followingCornerPos => corners.cornerPoints[followingCornerIndex];
    private Vector3 previousCornerPosition => corners.cornerPoints[previousCornerIndex];

    private float distanceToNextCorner => (upcommingCornerPos - transform.position).magnitude;
    private float previousDistanceToCorner;
    private bool passedThroughPreviousCorner;
    private bool scrubbingWall;

    private void Start() {
        previousDistanceToCorner = distanceToNextCorner;
        if (!manualControl) carCamera.gameObject.SetActive(false);
        
        accelerate = InputSystem.actions.FindAction("Accelerate");
        brake = InputSystem.actions.FindAction("Brake");
        turn = InputSystem.actions.FindAction("Turn");
    }

    //Inputs here
    public override void CollectObservations(VectorSensor sensor) {;
        Vector3 localVelocity = transform.InverseTransformDirection(rb.linearVelocity);
        sensor.AddObservation(localVelocity);

        //Add corner logic
        
        Vector3 localUpcomingCorner = transform.InverseTransformPoint(upcommingCornerPos);
        Vector3 localFollowingCorner = transform.InverseTransformPoint(followingCornerPos);

        sensor.AddObservation(localUpcomingCorner);
        sensor.AddObservation(localFollowingCorner);

    }

    //On reset on agent aka when it spawns
    public override void OnEpisodeBegin() {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    //Outputs here
    public override void OnActionReceived(ActionBuffers actions) {
        if (!car.canDrive) {
            return;
        }
        int accelerate = actions.DiscreteActions[0];
        int brake = actions.DiscreteActions[1];
        int turn = actions.DiscreteActions[2];
        

        //Debug.Log($"turn: {turn}");

        car.SetAccelerate(accelerate > 0);
        car.SetBrake(brake > 0);

        if(turn == 0)
        {
            car.Turn(-1);
        }
        else if(turn == 1)
        {
            car.Turn(0);
        }
        else if(turn == 2)
        {
            car.Turn(1);
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut) {
        if (manualControl) {
            ActionSegment<int> discrete = actionsOut.DiscreteActions;
            discrete[0] = accelerate.IsPressed() ? 1 : 0;
            discrete[1] = brake.IsPressed() ? 1 : 0;
            float turnValue = turn.ReadValue<float>();

            if(turnValue > 0.1)
            {
                discrete[2] = 2;
            }
            else if(turnValue < -0.1)
            {
                discrete[2] = 0;
            }
            else
            {
                discrete[2] = 1;
            }

        }
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Barrier")) {
            GiveRewardConstant(-1, logRewards, "collide wall");

        }
        else if (collision.gameObject.CompareTag("Car")) {
            GiveRewardConstant(-0.1f, logRewards, "collide car");
        }
    }

    private void OnCollisionStay(Collision collision) {
        if (collision.gameObject.CompareTag("Barrier")) {
            scrubbingWall = true;
        }
    }

    private void FixedUpdate() {
        if (corners.PositionInCornerRadius(transform.position, upcomingCornerIndex)) {
            upcomingCornerIndex = (upcomingCornerIndex + 1) % corners.cornerPoints.Length;
            previousDistanceToCorner = distanceToNextCorner;
        } else if (corners.PositionInCornerRadius(transform.position, previousCornerIndex)) {
            upcomingCornerIndex = (upcomingCornerIndex - 1) % corners.cornerPoints.Length;
            previousDistanceToCorner = distanceToNextCorner;
            passedThroughPreviousCorner = true;
        }
        
        GiveRewards();
    }



    private void GiveRewards() {
        float distanceToCorner = distanceToNextCorner;
        float progress = previousDistanceToCorner - distanceToCorner;
        previousDistanceToCorner = distanceToCorner;
        GiveRewardDynamic(progress, 0.01f, logRewards, "progress");

        if (passedThroughPreviousCorner) {
            GiveRewardConstant(-1, logRewards, "wrong way");
            passedThroughPreviousCorner = false;
        }

        if (scrubbingWall) {
            GiveRewardConstant(-0.1f, logRewards, "wrong way");
            scrubbingWall = false;
        }
        
        // no speed reward because progress is more representative of desirable behaviour
        // GiveReward(car.currentSpeed, 0.001f, logRewards, "speed"); 
    }

    private void GiveRewardDynamic(float raw, float modifier = 1f, bool log = false, string name = "") {
        float reward = raw * modifier;
        AddReward(reward);
        if (log) Debug.Log($"Reward for {name}. raw: {raw} | mod: {modifier} | reward: {reward}");
    }

    private void GiveRewardConstant(float reward, bool log, string name) {
        AddReward(reward);
        if (log) Debug.Log($"Reward for {name}: {reward}");
    }

}
