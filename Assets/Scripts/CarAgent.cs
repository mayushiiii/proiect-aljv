using System;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using UnityEngine.Accessibility;
using Random = UnityEngine.Random;

public class CarAgent : Agent
{
    [SerializeField] private CheckpointsTracker trackCheckpoints;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Controller carController;
    
    private float idleTimer = 0f;
    public float idleSpeedThreshold = 0.5f;   // how slow counts as "not moving"
    public float maxIdleTime = 2.0f;          // seconds before punishment starts
    public float idlePenaltyPerSecond = 0.1f; // strength of punishment

    private Rigidbody rb;
    private Transform lastCheckpoint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (carController == null) carController = GetComponent<Controller>();
    }

    private void Start()
    {
        // Subscribe to tracker events
        if (trackCheckpoints != null)
        {
            trackCheckpoints.onCorrectCheckpointPassed += TrackCheckpoints_onCorrectCheckpointPassed;
            trackCheckpoints.onWrongCheckpointPassed += TrackCheckpoints_onWrongCheckpointPassed;
            trackCheckpoints.onLapCompleted += TrackCheckpoints_onLapCompleted;
        }
    }

    private void OnDestroy()
    {
        if (trackCheckpoints != null)
        {
            trackCheckpoints.onCorrectCheckpointPassed -= TrackCheckpoints_onCorrectCheckpointPassed;
            trackCheckpoints.onWrongCheckpointPassed -= TrackCheckpoints_onWrongCheckpointPassed;
            trackCheckpoints.onLapCompleted -= TrackCheckpoints_onLapCompleted;
        }
    }

    private void TrackCheckpoints_onCorrectCheckpointPassed(object sender, CheckpointsTracker.CarCheckpointEventArgs e)
    {
        if (e.carTransform == this.transform)
        {
            // log the fact we are about to reward for clarity
            //Debug.Log($"[CarAgent] Correct checkpoint reached: {e.checkpointTransform.name} -> granting +1.0 reward");
            ReachedCheckpoint(e.checkpointTransform, reward: 5f, endEpisode: false);
        }
    }
    private void TrackCheckpoints_onWrongCheckpointPassed(object sender, CheckpointsTracker.CarCheckpointEventArgs e)
    {
        if (e.carTransform == this.transform)
        {
            //Debug.Log($"[CarAgent] Wrong checkpoint reached: {e.checkpointTransform.name} -> applying -1.0 reward");
            ReachedCheckpoint(e.checkpointTransform, reward: -1f, endEpisode: false);
        }
    }
    
    private void TrackCheckpoints_onLapCompleted(object sender, CheckpointsTracker.CarCheckpointEventArgs e)
    {
        if (e.carTransform != this.transform) return;

        Debug.Log("LAP COMPLETED!");

        AddReward(10f);

        EndEpisode();
    }
    
    private void FixedUpdate()
    {
        if (rb == null) return;

        float speed = rb.linearVelocity.magnitude;

        if (speed < idleSpeedThreshold)
        {
            idleTimer += Time.fixedDeltaTime;

            if (idleTimer > maxIdleTime)
            {
                float penalty = idlePenaltyPerSecond * Time.fixedDeltaTime;
                AddReward(-penalty);
            }
        }
        else
        {
            idleTimer = 0f;
        }
    }

    public override void OnEpisodeBegin()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        // Reset position/rotation to spawn
        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position + new  Vector3(Random.Range(-5f, +5f), 0f, Random.Range(-5f, +5f));
            transform.forward = spawnPoint.forward;
            if (trackCheckpoints != null) trackCheckpoints.ResetCheckpoints(transform);
        }

        if (rb != null)
        {
            // fixed: use correct Rigidbody property name
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (carController != null)
        {
            carController.SetUseExternalInput(true);
            carController.SetInput(0f, 0f);
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        if (trackCheckpoints == null)
        {
            sensor.AddObservation(0f);
            sensor.AddObservation(0f);
            return;
        }

        Transform nextCp = trackCheckpoints.GetNextCheckpoint(transform);
        if (nextCp == null)
        {
            sensor.AddObservation(0f); // no checkpoint info
            sensor.AddObservation(0f);
            return;
        }

        Vector3 checkpointForward = nextCp.forward;
        float directionDot = Vector3.Dot(transform.forward, checkpointForward);
        float distance = Vector3.Distance(transform.position, nextCp.position);

        sensor.AddObservation(directionDot);             // orientation relative to checkpoint direction
        sensor.AddObservation(distance / 50f);           // normalized distance (example scaling)
    }

    public override void OnActionReceived(ActionBuffers actionBuffers)
    {
        float forwardAmount = 0f;
        float turnAmount = 0f;

        ActionSegment<int> discrete = actionBuffers.DiscreteActions;

        switch (discrete[0])
        {
            case 0: forwardAmount = 0f; break;
            case 1: forwardAmount = 1f; break;
            case 2: forwardAmount = -1f; break;
        }

        switch (discrete[1])
        {
            case 0: turnAmount = 0f; break;
            case 1: turnAmount = 1f; break;
            case 2: turnAmount = -1f; break;
        }

        if (carController != null)
        {
            carController.SetInput(forwardAmount, turnAmount);
        }
        
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        AddReward(forwardSpeed * 0.001f);
        
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        int forwardAction = 0;
        if (Input.GetKey(KeyCode.W)) forwardAction = 1;
        if (Input.GetKey(KeyCode.S)) forwardAction = 2;

        int turnAction = 0;
        if (Input.GetKey(KeyCode.D)) turnAction = 1;
        if (Input.GetKey(KeyCode.A)) turnAction = 2;

        ActionSegment<int> discreteActions = actionsOut.DiscreteActions;
        discreteActions[0] = forwardAction;
        discreteActions[1] = turnAction;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Border")
        {
            //Debug.Log("Hit a wall, current reward: " + GetCumulativeReward());
            AddReward(-0.5f);
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag == "Border")
        {
           //Debug.Log("Stayed on wall");
            AddReward(-0.05f);
        }
    }

    // Called by `Checkpoints` when this agent reaches a checkpoint
    public void ReachedCheckpoint(Transform checkpoint, float reward = 1f, bool endEpisode = false)
    {
        lastCheckpoint = checkpoint;
        AddReward(reward);

        // EXPLANATION LOG: shows that AddReward was called and current cumulative reward
        Debug.Log($"[CarAgent] AddReward({reward}) called for checkpoint {checkpoint?.name ?? "null"}. Cumulative reward: {GetCumulativeReward():F3}");
        
    }
}
