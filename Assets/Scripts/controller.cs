using UnityEngine;

public class Controller : MonoBehaviour
{
    public WheelCollider[] wheels = new WheelCollider[4];
    public GameObject[] wheelMesh = new GameObject[4];

    [Header("Movement")]
    public float baseTorque;
    public float steeringMax;
    public float jumpForce;

    [HideInInspector] public float currentTorque;

    private Rigidbody rb;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentTorque = baseTorque;
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Lower the center of mass
        rb.centerOfMass = new Vector3(0f, -0.8f, 0f);
        foreach (WheelCollider wheel in wheels)
        {
            WheelFrictionCurve sideways = wheel.sidewaysFriction;
            sideways.stiffness = 2.5f;   // default is 1
            wheel.sidewaysFriction = sideways;

            WheelFrictionCurve forward = wheel.forwardFriction;
            forward.stiffness = 2f;
            wheel.forwardFriction = forward;
            
        }
    }


    private void FixedUpdate()
    {
        animateWheels();

        float input = Input.GetAxis("Vertical");

        foreach (WheelCollider wheel in wheels)
        {
            wheel.motorTorque = input * currentTorque;
        }

        float steer = Input.GetAxis("Horizontal");
        for (int i = 0; i < 2; i++)
        {
            wheels[i].steerAngle = steer * steeringMax;
        }
        
        //ApplyAntiRoll(wheels[0], wheels[1]); // front axle
        //ApplyAntiRoll(wheels[2], wheels[3]); // rear axle
    }

    public void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void animateWheels()
    {
        Vector3 pos;
        Quaternion rot;

        for (int i = 0; i < wheels.Length; i++)
        {
            wheels[i].GetWorldPose(out pos, out rot);
            wheelMesh[i].transform.position = pos;
            wheelMesh[i].transform.rotation = rot;
        }
    }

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
