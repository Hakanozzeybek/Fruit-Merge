using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    public static Score instance;

    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestScoreText;


    private int currentScore;
    private int bestScore;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }
        UpdateUI();

    }

    private void UpdateUI()
    {
        bestScoreText.text = "Best: " + bestScore.ToString();
        scoreText.text = "Score: " + currentScore.ToString();
    }
}