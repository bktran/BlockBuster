
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {get; private set; }

    public GameObject gameOverPanel;
    public TextMeshProUGUI scoreText;
    public GameObject scoreTextInGame;
    public TextMeshProUGUI gameOverScoreText;
    private int score = 0;

    public static string savePath = @"D:\MSSA\Mini Project\blockbusterhighscore.txt";

    //private int blockCount = 0;
    //private int currentLevel = 1;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void SaveScore(int newScore)
    {
        List<int> scores = LoadScores(savePath);
        scores.Add(newScore);
        scores.Sort((a,b) => b.CompareTo(a));

        if (scores.Count > 10)
        {
            scores = scores.GetRange(0, 10);
        }
        File.WriteAllLines(savePath, scores.ConvertAll(a => a.ToString()));
        
    }

    public static List<int> LoadScores(string path)
    {
        List<int> scores = new List<int>();
        if (!File.Exists(path)) return scores;

        string[] lines = File.ReadAllLines(path);
        foreach (string line in lines)
        {
            if (int.TryParse(line, out int score))
            {
                scores.Add(score);
            }
        }
        return scores;
    }

    public void AddScore()
    {
        score++;
        scoreText.text = "Score: " + score;
    }

    public void ShowGameOver()
    {
        SaveScore(score);

        //destroy all objects
        GameObject[] powerups = GameObject.FindGameObjectsWithTag("Powerup");
        foreach (GameObject powerup in powerups)
        {
            Destroy(powerup);
        }

        GameObject[] blocks = GameObject.FindGameObjectsWithTag("block"); 
        foreach (GameObject block in blocks)
        {
            Destroy(block); 
        }

        gameOverPanel.SetActive(true);
        gameOverScoreText.text = "Score: " + score;
        scoreTextInGame.SetActive(false) ;
        Time.timeScale = 0f; //pauses game
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadStartMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }

    //future addition
    //public void BlockDestroyed()
    //{
    //    blockCount--;
    //    if (blockCount <= 0)
    //    {
    //        TriggerWin();
    //    }
    //}
    
    //public void TriggerWin()
    //{
        
    //}
}
