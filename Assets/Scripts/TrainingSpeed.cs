using UnityEngine;
using Unity.MLAgents;

public class TrainingSpeed : MonoBehaviour
{
    [Header("Training")]
    public bool enableTrainingSpeed = true;

    [Range(1f, 100f)]
    public float timeScale = 20f;

    private void Awake()
    {
        if (!enableTrainingSpeed)
            return;

        // Only apply during ML training
        if (Academy.IsInitialized)
        {
            Time.timeScale = timeScale;

            // IMPORTANT for physics stability
            Time.fixedDeltaTime = 0.02f / timeScale;

            Debug.Log("Training Time Scale Applied: " + timeScale);
        }
    }
}