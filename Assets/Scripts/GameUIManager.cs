using UnityEngine;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    [Header("TIMER SETTINGS")]
    public TextMeshProUGUI timerText;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("VOICE SETTINGS")] 
    public AudioClip winSound;
    public AudioClip loseSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        if (GameModel.Instance != null)
        {
            GameModel.Instance.OnTimeChanged += UpdateTimerUI;
            GameModel.Instance.OnGameEnd += ShowEndGameUI;
        }
        
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    void OnDestroy()
    {
        if (GameModel.Instance != null)
        {
            GameModel.Instance.OnTimeChanged -= UpdateTimerUI;
            GameModel.Instance.OnGameEnd -= ShowEndGameUI;
        }
    }

    void UpdateTimerUI(float timeRemaining)
    {
        timerText.text = $"TIME: {Mathf.CeilToInt(timeRemaining)}";
    }

    void ShowEndGameUI(bool isWin)
    {
        if (isWin)
        {

            winPanel.SetActive(true);

            if (winSound != null) audioSource.PlayOneShot(winSound);
        }
        else
        {
            losePanel.SetActive(true);
            if (loseSound != null) audioSource.PlayOneShot(loseSound);
        }
    }
}