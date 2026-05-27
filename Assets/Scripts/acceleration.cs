using UnityEngine;

public class Acceleration : MonoBehaviour
{
    private Controller car;

    [Header("Boost Settings")]
    public float speedBoostTorque = 3000f;
    public float jumpBoostForce = 12f;

    private float defaultTorque;
    private float defaultJumpForce;

    private void Awake()
    {
        car = GetComponent<Controller>();

        defaultTorque = car.motorTorque;
        defaultJumpForce = car.jumpForce;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);

        switch (other.tag)
        {
            case "SpeedBoost":

                // Increase engine power
                car.motorTorque = speedBoostTorque;

                break;

            case "JumpBoost":

                // Temporary jump boost
                car.jumpForce = jumpBoostForce;

                // Trigger jump immediately
                car.Jump();

                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SpeedBoost"))
        {
            car.motorTorque = defaultTorque;
        }

        if (other.CompareTag("JumpBoost"))
        {
            car.jumpForce = defaultJumpForce;
        }
    }
}