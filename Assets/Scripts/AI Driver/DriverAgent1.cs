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
    private Vector3 upcommingCornerPos => corners.cornerPoints[upcomingCornerIndex];
    private Vector3 followingCornerPos => corners.cornerPoints[followingCornerIndex];

    private float previousDistanceToCorner;

    private void Start() {
        previousDistanceToCorner = DistanceToNextCorner();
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

        sensor.AddObservation(upcommingCornerPos - transform.position);
        sensor.AddObservation(followingCornerPos - transform.position);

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
        float turn = actions.ContinuousActions[0];

        Debug.Log($"turn: {turn}");

        car.SetAccelerate(accelerate > 0);
        car.SetBrake(brake > 0);

        if (turn > 0.3f) {
            car.Turn(1);
        }
        else if (turn < -0.3f) {
            car.Turn(-1);
        }
        else {
            car.Turn(0);
        }

    }

    public override void Heuristic(in ActionBuffers actionsOut) {
        if (manualControl) {
            ActionSegment<int> discrete = actionsOut.DiscreteActions;
            discrete[0] = accelerate.IsPressed() ? 1 : 0;
            discrete[1] = brake.IsPressed() ? 1 : 0;

            ActionSegment<float> continuous = actionsOut.ContinuousActions;
            continuous[0] = turn.ReadValue<float>();
        }
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Barrier")) {
            AddReward(-1);

        }
        else if (collision.gameObject.CompareTag("Car")) {
            AddReward(-1);
        }
    }

    private void FixedUpdate() {
        if (corners.PositionInCornerRadius(transform.position, upcomingCornerIndex)) {
            upcomingCornerIndex = (upcomingCornerIndex + 1) % corners.cornerPoints.Length;
            //Debug.Log($"Next corner {upcomingCornerIndex}");
            previousDistanceToCorner = DistanceToNextCorner();
        }
        
        GiveRewards();
    }

    private float DistanceToNextCorner() => (upcommingCornerPos - transform.position).magnitude;


    private void GiveRewards() {
        float distanceToCorner = DistanceToNextCorner();
        float progress = previousDistanceToCorner - distanceToCorner;
        previousDistanceToCorner = distanceToCorner;
        GiveReward(progress, 0.01f, logRewards, "progress");
        
        // no speed reward because progress is more representative of desirable behaviour
        GiveReward(car.currentSpeed, 0.0001f, logRewards, "speed"); 
    }

    private void GiveReward(float raw, float modifier = 1f, bool log = false, string name = "") {
        float reward = raw * modifier;
        AddReward(reward);
        if (log) Debug.Log($"Reward for {name}. raw: {raw} | mod: {modifier} | reward: {reward}");
    }

}
