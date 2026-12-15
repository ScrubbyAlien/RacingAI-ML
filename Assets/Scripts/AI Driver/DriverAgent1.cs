using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;
using UnityEngine.InputSystem;

public class DriverAgent1 : Agent
{
    [SerializeField] private Corners corners;
    [SerializeField] CarLogic car;
    [SerializeField] Rigidbody rb;
    public int upcomingCornerIndex;
    private int followingCornerIndex => (upcomingCornerIndex + 1) % corners.cornerPoints.Length; 
    private Vector3 upcommingCornerPos => corners.cornerPoints[upcomingCornerIndex];
    private Vector3 followingCornerPos => corners.cornerPoints[followingCornerIndex];

    //Inputs here
    public override void CollectObservations(VectorSensor sensor)
    {
        float speed = car.currentSpeed;
        sensor.AddObservation(speed);

        //Add corner logic
        sensor.AddObservation(upcommingCornerPos);
        sensor.AddObservation(followingCornerPos);

    }

    //On reset on agent aka when it spawns
    public override void OnEpisodeBegin()
    {
       rb.linearVelocity = Vector3.zero;
       rb.angularVelocity = Vector3.zero;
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
        float turn = actions.ContinuousActions[0];

        car.SetAccelerate(accelerate > 0);
        car.SetBrake(brake > 0);

        if (turn > 0.3f)
        {
            car.Turn(1);
        }
        else if(turn < -0.3f)
        {
             car.Turn(-1);
        }
        else
        {
            car.Turn(0);
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            AddReward(-100);

            EndEpisode();
        }
        else if (collision.gameObject.CompareTag("Car"))
        {
            AddReward(-1);
        }
    }

    private void FixedUpdate()
    {
        AddReward(car.currentSpeed * 0.01f);
        if (corners.PositionInCornerRadius(transform.position, upcomingCornerIndex)) {
            upcomingCornerIndex++;
            Debug.Log($"Next corner {upcomingCornerIndex}");
        }
    }
}
