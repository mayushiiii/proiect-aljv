using UnityEngine;

public class Controller2 : MonoBehaviour
{
    // Public properties updated to match CarControl-style API
    [Header("Car Properties")]
    public float motorTorque = 2000f;
    public float brakeTorque = 2000f;
    public float maxSpeed = 20f;
    public float steeringRange = 30f;
    public float steeringRangeAtMaxSpeed = 10f;
    public float centreOfGravityOffset = -1f;

    // Backwards-compatible fields (previous file)
    public WheelCollider[] wheels = new WheelCollider[4];
    public GameObject[] wheelMesh = new GameObject[4];

    [Header("Movement")]
    // kept for compatibility but motorTorque is authoritative
    public float baseTorque;
    // steeringMax not used anymore, kept for compatibility
    public float steeringMax;
    public float jumpForce;

    [HideInInspector] public float currentTorque;

    private Rigidbody rb;

    // New: external input support for ML control
    private float externalInputForward = 0f;
    private float externalInputTurn = 0f;
    private bool useExternalInput = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // prefer explicit motorTorque; fallback to baseTorque if set in inspector
        if (motorTorque <= 0f && baseTorque > 0f) motorTorque = baseTorque;
        currentTorque = motorTorque;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Adjust center of mass to improve stability and prevent rolling
        Vector3 centerOfMass = rb.centerOfMass;
        centerOfMass.y += centreOfGravityOffset;
        rb.centerOfMass = centerOfMass;

        // If wheels array is empty, try to auto-populate
        if (wheels == null || wheels.Length == 0)
        {
            wheels = GetComponentsInChildren<WheelCollider>();
        }
    }

    private void FixedUpdate()
    {
        //animateWheels();

        float input = 0f;
        float steer = 0f;

        if (useExternalInput)
        {
            input = externalInputForward;
            steer = externalInputTurn;
        }
        else
        {
            input = Input.GetAxis("Vertical");
            steer = Input.GetAxis("Horizontal");
        }

        // Compute forward speed along car's forward axis
        float forwardSpeed = Vector3.Dot(transform.forward, rb.linearVelocity);
        float speedFactor = Mathf.InverseLerp(0f, maxSpeed, Mathf.Abs(forwardSpeed));

        // Interpolate torque and steering range depending on speed
        float currentMotorTorque = Mathf.Lerp(motorTorque, 0f, speedFactor);
        float currentSteerRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        // Determine if the driver is accelerating in the current forward direction
        bool isAccelerating = Mathf.Approximately(forwardSpeed, 0f) || Mathf.Sign(input) == Mathf.Sign(forwardSpeed);

        // Apply per-wheel control
        for (int i = 0; i < wheels.Length; i++)
        {
            var wheel = wheels[i];
            if (wheel == null) continue;

            // Steering: assume first two wheels are steerable (indices 0 and 1)
            if (i < 2)
            {
                wheel.steerAngle = steer * currentSteerRange;
            }

            if (isAccelerating)
            {
                // Apply motor torque and release brakes
                wheel.motorTorque = input * currentMotorTorque;
                wheel.brakeTorque = 0f;
            }
            else
            {
                // Stop motor and apply brake when reversing direction
                wheel.motorTorque = 0f;
                wheel.brakeTorque = Mathf.Abs(input) * brakeTorque;
            }
        }

        // Optional: animate wheel meshes if provided (kept commented for performance)
        /*
        Vector3 pos;
        Quaternion rot;
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] == null || wheelMesh.Length <= i || wheelMesh[i] == null) continue;
            wheels[i].GetWorldPose(out pos, out rot);
            wheelMesh[i].transform.position = pos;
            wheelMesh[i].transform.rotation = rot;
        }
        */
    }

    public void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    // Allow external controller (agent) to provide inputs
    public void SetInput(float forward, float turn)
    {
        externalInputForward = Mathf.Clamp(forward, -1f, 1f);
        externalInputTurn = Mathf.Clamp(turn, -1f, 1f);
    }

    public void SetUseExternalInput(bool enabled)
    {
        useExternalInput = enabled;
    }

    /*void animateWheels()
    {
        Vector3 pos;
        Quaternion rot;

        for (int i = 0; i < wheels.Length; i++)
        {
            wheels[i].GetWorldPose(out pos, out rot);
            wheelMesh[i].transform.position = pos;
            wheelMesh[i].transform.rotation = rot;
        }
    }*/

    void ApplyAntiRoll(WheelCollider left, WheelCollider right)
    {
        WheelHit hit;
        float travelL = 1.0f;
        float travelR = 1.0f;

        bool groundedL = left.GetGroundHit(out hit);
        if (groundedL)
            travelL = (-left.transform.InverseTransformPoint(hit.point).y - left.radius) / left.suspensionDistance;

        bool groundedR = right.GetGroundHit(out hit);
        if (groundedR)
            travelR = (-right.transform.InverseTransformPoint(hit.point).y - right.radius) / right.suspensionDistance;

        float antiRollForce = (travelL - travelR) * 5000f;

        if (groundedL)
            GetComponent<Rigidbody>().AddForceAtPosition(
                left.transform.up * -antiRollForce,
                left.transform.position
            );

        if (groundedR)
            GetComponent<Rigidbody>().AddForceAtPosition(
                right.transform.up * antiRollForce,
                right.transform.position
            );
    }

}
