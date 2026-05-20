using UnityEngine;
using TMPro;

public class ScoreView : MonoBehaviour
{
    public TextMeshProUGUI uiText;
    void Start()
    {
        GameModel.Instance.OnScoreChanged += UpdateScoreUI;
        UpdateScoreUI(0);
    }
    void OnDestroy()
    {
        if (GameModel.Instance != null)
            GameModel.Instance.OnScoreChanged -= UpdateScoreUI;
    }
    void UpdateScoreUI(int newScore)
    {
        uiText.text = "Score: " + newScore;
    }
}