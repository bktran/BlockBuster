using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class StartMenuHighScoreHandler : MonoBehaviour 
{
    public TextMeshProUGUI highScoreText;

    private string savePath = ScoreManager.savePath;

    void Start()
    {
        if (highScoreText == null)
        {
            Debug.Log("highScoreText not assigned!");
            return;
        }

        Debug.Log("Looking for file at: " + savePath);
        Debug.Log("File exists: " + File.Exists(savePath));

        List<int> highscores = ScoreManager.LoadScores(savePath);

        Debug.Log("Scores found: " + highscores.Count);

        if (highscores.Count > 0)
            highScoreText.text = "High Score: " + highscores[0].ToString();
        else
            highScoreText.text = "High Score: 0";
    }

}