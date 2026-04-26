using UnityEngine;

public class Score : MonoBehaviour
{
    public int currentScore = 0;
    public int currentLap = 0;
    public TMPro.TextMeshProUGUI scoreText;
    public TMPro.TextMeshProUGUI lapText;
    
    public void AddPoints(int points)
    {
        currentScore += points;
        Debug.Log("Score updated: " + currentScore);
    }
    
    public void NextLap()
    {
        currentLap += 1;
        Debug.Log("Lap " + currentLap + " completed!");
    }
    
    void Update()
    {
        scoreText.text = currentScore.ToString();
        lapText.text = currentLap.ToString() + "/3";
    }
}
