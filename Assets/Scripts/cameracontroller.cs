using System;
using UnityEngine;

public class cameracontroller : MonoBehaviour
{
    public GameObject Player;
    public float speed;
    public float cameraXOffset;
    public float cameraYOffset;
    public float cameraAngle;
    
    private void Awake()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    private void FixedUpdate()
    {
        followPlayer();
    }

    void followPlayer()
    {
        // Offset relative to the player's facing direction
        Vector3 offset = Player.transform.rotation *
                         new Vector3(0f, cameraYOffset, cameraXOffset);

        Vector3 desiredPosition = Player.transform.position + offset;

        // Smooth follow
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            speed * Time.deltaTime
        );

        // X = camera tilt, Y = player direction
        Quaternion desiredRotation = Quaternion.Euler(
            cameraAngle,                          // X axis (pitch)
            Player.transform.eulerAngles.y,       // Y axis (yaw)
            0f
        );

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            desiredRotation,
            speed * Time.deltaTime
        );
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
