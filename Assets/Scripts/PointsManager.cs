using TMPro;
using UnityEngine;

public class PointsManager : MonoBehaviour
{

    private int totalScore;
    public TMP_Text pointsText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void AddPoints(int score)
    {
        totalScore += score;
        if (totalScore < 0)
        {
            totalScore = 0;
        }
        pointsText.text = totalScore.ToString();

    }


}
