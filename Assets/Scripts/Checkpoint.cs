using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private CheckpointsTracker checkpoints;

    private void OnTriggerEnter(Collider other)
    {
        // Try to find a CarAgent or player on the colliding object
        if ((other.CompareTag("Player") || other.GetComponent<CarAgent>() != null) && checkpoints != null)
        {
            checkpoints.CarThroughCheckpoint(this, other.transform);
        }
    }


    public void SetTrackCheckpoints(CheckpointsTracker trackCheckpoints)
    {
        this.checkpoints = trackCheckpoints;
    }
}