using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public TMP_Text scoreText;

    private int score = 0;

    void Awake()
    {
        instance = this;
    }

    private void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }
    public void RemoveScore(int points)
    {
        score -= points;
        if (score < 0)
        {
            score = 0;
            SceneManager.LoadScene("GameOverScene");
        }
        UpdateScoreUI();
    }
    public int GetScore()
    {
        return score;
    }
}