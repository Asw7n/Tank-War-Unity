using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    public Text scoreText;
    public GameObject winText;
    private int score = 0;
    private int totalEnemies;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        totalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length; 
        UpdateScore();
        winText.SetActive(false);
       
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScore();

        if (score >= totalEnemies * 10) 
        {
            WinGame();
        }
    }

    void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }

    void WinGame()
    {
      
        winText.SetActive(true);
        Debug.Log("YOU WIN!");
    }
}
