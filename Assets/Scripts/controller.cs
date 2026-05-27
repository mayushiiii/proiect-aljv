using UnityEngine;

public class Controller : MonoBehaviour
{
    public WheelCollider[] wheels = new WheelCollider[4];
    public Transform[] wheelMeshes = new Transform[4];

    [Header("Movement")]
    public float motorTorque = 1500f;
    public float maxSteerAngle = 30f;
    public float brakeForce = 3000f;

    [Header("Stability")]
    public float downforce = 80f;
    public float maxAngularVelocity = 2f;
    public float lateralGrip = 2.5f;

    [Header("Jump")]
    public float jumpForce = 7f;

    private Rigidbody rb;

    // ML / external input
    private float externalInputForward = 0f;
    private float externalInputTurn = 0f;
    private bool useExternalInput = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // MASS SETTINGS
        rb.centerOfMass = new Vector3(0, -0.5f, 0);

        // Prevent crazy spinning
        rb.maxAngularVelocity = maxAngularVelocity;

        SetupWheelFriction();
    }

    void FixedUpdate()
    {
        float throttle;
        float steer;

        if (useExternalInput)
        {
            throttle = externalInputForward;
            steer = externalInputTurn;
        }
        else
        {
            throttle = Input.GetAxis("Vertical");
            steer = Input.GetAxis("Horizontal");
        }

        // SPEED-SENSITIVE STEERING
        float speed = rb.linearVelocity.magnitude;
        float steerLimit = Mathf.Lerp(maxSteerAngle, maxSteerAngle * 0.35f, speed / 40f);

        // FRONT WHEELS STEER
        wheels[0].steerAngle = steer * steerLimit;
        wheels[1].steerAngle = steer * steerLimit;

        // REAR WHEELS DRIVE
        wheels[2].motorTorque = throttle * motorTorque;
        wheels[3].motorTorque = throttle * motorTorque;

        // BRAKE WHEN NO INPUT
        bool braking = Mathf.Abs(throttle) < 0.1f;

        foreach (WheelCollider wheel in wheels)
        {
            wheel.brakeTorque = braking ? brakeForce : 0f;
        }

        // EXTRA DOWNFORCE
        rb.AddForce(-transform.up * downforce * speed);

        // ANTI-SPIN ASSIST
        StabilizeCar();

        // OPTIONAL
        // AnimateWheels();
    }

    void StabilizeCar()
    {
        // Reduce sideways sliding
        Vector3 localVel = transform.InverseTransformDirection(rb.linearVelocity);

        localVel.x *= 0.92f;

        rb.linearVelocity = transform.TransformDirection(localVel);

        // Reduce excessive spinning
        Vector3 angVel = rb.angularVelocity;
        angVel.y *= 0.9f;

        rb.angularVelocity = angVel;
    }

    void SetupWheelFriction()
    {
        foreach (WheelCollider wheel in wheels)
        {
            WheelFrictionCurve sideways = wheel.sidewaysFriction;

            sideways.extremumSlip = 0.2f;
            sideways.extremumValue = lateralGrip;

            sideways.asymptoteSlip = 0.5f;
            sideways.asymptoteValue = lateralGrip * 0.75f;

            sideways.stiffness = 2.5f;

            wheel.sidewaysFriction = sideways;

            WheelFrictionCurve forward = wheel.forwardFriction;
            forward.stiffness = 1.8f;
            wheel.forwardFriction = forward;
        }
    }

    public void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    public void SetInput(float forward, float turn)
    {
        externalInputForward = Mathf.Clamp(forward, -1f, 1f);
        externalInputTurn = Mathf.Clamp(turn, -1f, 1f);
        // Debug.Log($"Forward: {forward} Turn: {turn}");
    }

    public void SetUseExternalInput(bool enabled)
    {
        useExternalInput = enabled;
    }

    void AnimateWheels()
    {
        Vector3 pos;
        Quaternion rot;

        for (int i = 0; i < wheels.Length; i++)
        {
            wheels[i].GetWorldPose(out pos, out rot);

            wheelMeshes[i].position = pos;
            wheelMeshes[i].rotation = rot;
        }
    }
}