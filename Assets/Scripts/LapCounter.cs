using UnityEngine;

public class LapCounter : MonoBehaviour
{
    public int totalLaps = 3;
    public int currentLap = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Score score = other.GetComponent<Score>(); 
            currentLap++;
            score.NextLap();

            if (currentLap >= totalLaps)
            {
                Debug.Log("Race over! You completed all laps.");
            }
        }
    }
}
