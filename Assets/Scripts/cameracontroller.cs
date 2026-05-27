using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;

    [Header("Follow Settings")]
    public float followDistance = 6f;
    public float height = 2.5f;

    [Header("Smoothing")]
    public float positionSmoothSpeed = 8f;
    public float rotationSmoothSpeed = 5f;

    [Header("Look Settings")]
    public float lookAheadDistance = 4f;

    private Rigidbody playerRb;

    private void Awake()
    {
        if (player == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");

            if (obj != null)
                player = obj.transform;
        }

        if (player != null)
            playerRb = player.GetComponent<Rigidbody>();
    }

    void LateUpdate()
    {
        if (player == null)
            return;

        FollowCamera();
    }

    void FollowCamera()
    {
        // Use velocity direction when moving
        Vector3 moveDirection = player.forward;

        if (playerRb != null && playerRb.linearVelocity.magnitude > 2f)
        {
            moveDirection = playerRb.linearVelocity.normalized;
        }

        // Ignore vertical movement
        moveDirection.y = 0f;
        moveDirection.Normalize();

        // Desired camera position
        Vector3 desiredPosition =
            player.position
            - moveDirection * followDistance
            + Vector3.up * height;

        // Smooth movement
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            positionSmoothSpeed * Time.deltaTime
        );

        // Look slightly ahead of the car
        Vector3 lookTarget =
            player.position
            + moveDirection * lookAheadDistance
            + Vector3.up * 1.5f;

        Quaternion targetRotation =
            Quaternion.LookRotation(lookTarget - transform.position);

        // Smooth rotation
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSmoothSpeed * Time.deltaTime
        );
    }
}