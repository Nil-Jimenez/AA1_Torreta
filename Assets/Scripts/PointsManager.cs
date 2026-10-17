using TMPro;
using UnityEngine;

public class PointsManager : MonoBehaviour
{

    private int totalScore;
    public TMP_Text pointsText;


    //añade score a los puntos totales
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
