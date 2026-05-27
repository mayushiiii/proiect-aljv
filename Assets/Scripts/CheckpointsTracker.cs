// csharp
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class CheckpointsTracker : MonoBehaviour
{
    // Provide the agent-specific checkpoint event args
    public class CarCheckpointEventArgs : EventArgs
    {
        public Transform carTransform;
        public Transform checkpointTransform;
        public CarCheckpointEventArgs(Transform car, Transform checkpoint)
        {
            carTransform = car;
            checkpointTransform = checkpoint;
        }
    }

    public event EventHandler<CarCheckpointEventArgs> onCorrectCheckpointPassed;
    public event EventHandler<CarCheckpointEventArgs> onWrongCheckpointPassed;
    public event EventHandler<CarCheckpointEventArgs> onLapCompleted;

    [SerializeField] List<Transform> carTransforms;

    private List<Checkpoint> checkpointList;
    private List<Checkpoint> wrongCheckpointList;
    private List<int> nextCheckpointIndexList;

    private void Awake()
    {
        Transform checkpointsTransform = transform.Find("Checkpoints");
        if (checkpointsTransform == null)
        {
            Debug.LogWarning("No child named 'Checkpoints' found.");
            return;
        }

        wrongCheckpointList = new List<Checkpoint>();
        checkpointList = new List<Checkpoint>();
        nextCheckpointIndexList = new List<int>();

        foreach (Transform checkpointTransform in checkpointsTransform)
        {
            Checkpoint checkpointSingle = checkpointTransform.GetComponent<Checkpoint>();
            if (checkpointSingle == null)
            {
                Debug.LogWarning("Child under 'Checkpoints' has no Checkpoint component: " + checkpointTransform.name);
                continue;
            }

            // Always register tracker on the checkpoint
            checkpointSingle.SetTrackCheckpoints(this);

            bool isWrongFlag = false;

            // Treat explicit tag "Border" as always wrong
            if (checkpointTransform.CompareTag("Border"))
            {
                isWrongFlag = true;
            }
            else if (checkpointTransform.CompareTag("Checkpoint"))
            {
                // Check common boolean field/property names via reflection to allow a Checkpoint boolean marker
                Type cpType = checkpointSingle.GetType();
                FieldInfo fi = cpType.GetField("isBorder") ?? cpType.GetField("isWrong") ?? cpType.GetField("alwaysWrong") ?? cpType.GetField("wrongCheckpoint");
                if (fi != null && fi.FieldType == typeof(bool))
                {
                    isWrongFlag = (bool)fi.GetValue(checkpointSingle);
                }
                else
                {
                    PropertyInfo pi = cpType.GetProperty("isBorder") ?? cpType.GetProperty("isWrong") ?? cpType.GetProperty("alwaysWrong") ?? cpType.GetProperty("wrongCheckpoint");
                    if (pi != null && pi.PropertyType == typeof(bool))
                    {
                        isWrongFlag = (bool)pi.GetValue(checkpointSingle);
                    }
                }
            }
            else
            {
                // Preserve previous behavior: non-"Checkpoint" tag considered wrong
                isWrongFlag = true;
            }

            if (isWrongFlag)
            {
                wrongCheckpointList.Add(checkpointSingle);
            }
            else
            {
                checkpointList.Add(checkpointSingle);
            }
        }

        foreach (Transform carTransform in carTransforms)
        {
            nextCheckpointIndexList.Add(0); // Initialize all cars to start at the first checkpoint
            //Debug.Log("Registered car in tracker: " + (carTransform ? carTransform.name : "null"));
        }
    }

    public void CarThroughCheckpoint(Checkpoint checkpointSingle, Transform carTransform)
    {
        int carIndex = carTransforms.IndexOf(carTransform);
        if (carIndex < 0)
        {
            //Debug.LogWarning($"Car not registered: {carTransform.name}");
            return;
        }
        if (carIndex >= nextCheckpointIndexList.Count)
        {
            //Debug.LogError($"Checkpoint index list mismatch for car {carTransform.name}");
            return;
        }
        int checkpointIndex = checkpointList.IndexOf(checkpointSingle);
        if (checkpointIndex < 0)
        {
            // Not found in normal checkpoints -> treat as wrong for safety
            Debug.Log(carTransform.name + " hit an unknown checkpoint (treated as wrong): " + checkpointSingle.transform.name);
            onWrongCheckpointPassed?.Invoke(this, new CarCheckpointEventArgs(carTransform, checkpointSingle.transform));
            return;
        }

        int nextCheckpointIndex = nextCheckpointIndexList[carIndex];
        if (checkpointIndex == nextCheckpointIndex)
        {
            bool completedLap = (nextCheckpointIndex == checkpointList.Count - 1);

            nextCheckpointIndexList[carIndex] =
                (nextCheckpointIndex + 1) % checkpointList.Count;

            onCorrectCheckpointPassed?.Invoke(this,
                new CarCheckpointEventArgs(carTransform, checkpointSingle.transform));

            if (completedLap)
            {
                Debug.Log($"{carTransform.name} completed a lap!");

                onLapCompleted?.Invoke(this,
                    new CarCheckpointEventArgs(carTransform, checkpointSingle.transform));
            }
        }
        else
        {
            //Debug.Log(carTransform.name + " wrong checkpoint! Expected: " + nextCheckpointIndex + " but got: " + checkpointIndex);
            onWrongCheckpointPassed?.Invoke(this, new CarCheckpointEventArgs(carTransform, checkpointSingle.transform));
        }
    }

    public void CarThroughWrongCheckpoint(Checkpoint checkpointSingle, Transform carTransform)
    {
        int carIndex = carTransforms.IndexOf(carTransform);
        if (carIndex < 0)
        {
            //Debug.LogWarning("Car not registered in tracker: " + (carTransform ? carTransform.name : "null"));
            return;
        }

        if (wrongCheckpointList.Contains(checkpointSingle))
        {
            Debug.Log(carTransform.name + " passed through wrong checkpoint: " + checkpointSingle.transform.name);
            onWrongCheckpointPassed?.Invoke(this, new CarCheckpointEventArgs(carTransform, checkpointSingle.transform));
        }
        else
        {
            Debug.Log(carTransform.name + " passed through unknown checkpoint (treated as wrong): " + checkpointSingle.transform.name);
            onWrongCheckpointPassed?.Invoke(this, new CarCheckpointEventArgs(carTransform, checkpointSingle.transform));
        }
    }

    // New utility: get the Transform of the next checkpoint for the given car
    public Transform GetNextCheckpoint(Transform carTransform)
    {
        int carIndex = carTransforms.IndexOf(carTransform);
        if (carIndex < 0 || checkpointList.Count == 0) return null;
        int idx = nextCheckpointIndexList[carIndex] % checkpointList.Count;
        return checkpointList[idx].transform;
    }

    // Reset progress for a specific car
    public void ResetCheckpoints(Transform carTransform)
    {
        int carIndex = carTransforms.IndexOf(carTransform);
        if (carIndex < 0) return;
        nextCheckpointIndexList[carIndex] = 0;
    }
}
