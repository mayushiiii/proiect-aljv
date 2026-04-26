using UnityEngine;

public class StarPoints : MonoBehaviour
{
    public int starValue = 20;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Here you would typically add code to update the player's score.
            Score score = other.GetComponent<Score>(); 
            score.AddPoints(starValue);
            Debug.Log("Star collected!");
            Destroy(gameObject);
        }
    }


}
