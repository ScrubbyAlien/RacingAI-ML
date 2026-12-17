using System;
using System.Runtime.ConstrainedExecution;
using UnityEngine;

public class CarLogic : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    [SerializeField] public float topSpeed;
    [SerializeField] public float acceleration;
    [SerializeField] private float baseAcceleration;
    [SerializeField] private float slipstreamAcceleration;
    [SerializeField] public float steeringPower;
    [SerializeField] public float handling;
    [SerializeField] public float damping;
    [SerializeField] public float brakePower;
    [SerializeField] public float currentSpeed;
    [SerializeField] public bool canDrive = false;

    [Header("Animations")]
    [SerializeField, Range(0f, 90f)] private float maxWheelRotation;
    [SerializeField] private Transform leftWheel;
    [SerializeField] private Transform rightWheel;

    private bool isAccelerating;
    private bool isBraking;
    private float turnInput;
    public float turnStrength;

    public void SetAccelerate(bool state)
    {
        isAccelerating = state;
    }
    public void SetBrake(bool state) 
    {
       isBraking = state;
    }

    public void Turn(float input)
    {
        turnInput = input; 
        if (Mathf.Abs(turnInput) > 0.01f) {
            turnStrength += turnInput * Time.fixedDeltaTime * handling;
            turnStrength = Mathf.Clamp(turnStrength,-1, 1);
        }
        else if (Mathf.Abs(turnStrength) > 0.001f) {
            turnStrength *= (1 - damping * Time.deltaTime);
        }
        else {
            turnStrength = 0;
        }
    }

    private void AlignVelocityToFacing()
    {
        float speed = rb.linearVelocity.magnitude;
        if (speed < 0.1f) return;

        float moveDirection = Mathf.Sign(Vector3.Dot(rb.linearVelocity, transform.forward));
        rb.linearVelocity = transform.forward * (speed * moveDirection);
    }

    private void Update() {
        Quaternion wheelRotation = Quaternion.Euler(0f, turnStrength * maxWheelRotation, 0f);
        leftWheel.localRotation = wheelRotation;
        rightWheel.localRotation = wheelRotation;
    }

    private void FixedUpdate()
    {
        if (canDrive)
        {
            currentSpeed = rb.linearVelocity.magnitude;



            //Acceleration
            if (isAccelerating)
            {
                float normalizedSpeedOfTopSpeed = (topSpeed - currentSpeed) / topSpeed;
                float t = Mathf.Clamp01(normalizedSpeedOfTopSpeed);
                float accelerationPower = 1f - (1f - t) * (1f - t);

                rb.AddForce(transform.forward * (accelerationPower + 0.1f) * acceleration, ForceMode.Force);

                if (rb.linearVelocity.magnitude > topSpeed)
                {
                    rb.linearVelocity = rb.linearVelocity.normalized * topSpeed;
                }
            }

            //Braking
            if (isBraking)
            {
                rb.linearVelocity = Vector3.MoveTowards(rb.linearVelocity, Vector3.zero, brakePower * Time.fixedDeltaTime);
            }

            //Handle Steering
            if (Mathf.Abs(turnStrength) > 0.01f) {
                float turnAmount = turnStrength * steeringPower * Time.fixedDeltaTime;
                transform.Rotate(0f, turnAmount, 0f);
                AlignVelocityToFacing();

            }



        }

        //Reset Input
        isAccelerating = false;
        isBraking = false;
        turnInput = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Slipstream"))
        {
            acceleration = slipstreamAcceleration;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Slipstream"))
        {
            acceleration = baseAcceleration;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Barrier"))
        {
            rb.linearVelocity = rb.linearVelocity * 0.7f;
        }

        if (collision.gameObject.CompareTag("Car"))
        {
            rb.linearVelocity = rb.linearVelocity * 0.9f;
        }
    }

    public void ResetCarState()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        turnStrength = 0;
        currentSpeed = 0;
        isAccelerating = false;
        isBraking = false;
        turnInput = 0;
        acceleration = baseAcceleration;
    }

}
