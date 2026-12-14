using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] TMP_Text scoreBoardText;
    public static ScoreBoard Instance { get; private set; }

    int score = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void IncreaseScore(int amount)
    {
        score += amount;
        // Debug.Log(score);
        scoreBoardText.text=score.ToString();
    }
}