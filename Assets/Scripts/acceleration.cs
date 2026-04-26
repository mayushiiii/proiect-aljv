using UnityEngine;

public class acceleration : MonoBehaviour
{
    private Controller car;

    public float speedBoostTorque;
    public float jumpBoostForce;

    private float defaultTorque;
    private float defaultJumpForce;

    private void Awake()
    {
        car = GetComponent<Controller>();
        defaultTorque = car.baseTorque;
        defaultJumpForce = car.jumpForce;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
        switch (other.tag)
        {
            case "SpeedBoost":
                car.currentTorque = speedBoostTorque;
                break;

            case "JumpBoost":
                car.jumpForce = jumpBoostForce;
                car.Jump();
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SpeedBoost") || other.CompareTag("JumpBoost"))
        {
            car.currentTorque = defaultTorque;
            car.jumpForce = defaultJumpForce;
        }
    }
}