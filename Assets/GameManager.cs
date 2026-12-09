using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] int scoredPoints, maxLives, livesRemaining;
    [SerializeField] TMP_Text pointsText, endText, livesText;
    [SerializeField] GameObject GameStartPanel, GameOverPanel;
    bool isPlaying;
    void Start()
    {
        isPlaying = true;
        GameStartPanel.SetActive(true);
        GameOverPanel.SetActive(false);
        livesRemaining = maxLives;
        livesText.text = $"Trenutni broj zivota: {livesRemaining}/{maxLives}";
    }

    void GameOver()
    {
        isPlaying = false;
        endText.text = $"Kraj igre.\nOstvarili ste {pointsText} bodova.";
        GameStartPanel.SetActive(false);
        GameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        isPlaying = true;
        livesRemaining = maxLives;
        GameOverPanel.SetActive(false);
    }

    public void AddOnePoint()
    {
        scoredPoints++;
        //RefreshText();
    }

    public void SubtractOneLife()
    {
        livesRemaining--;
        RefreshLivesText();
    }

    /*void RefreshText()
    {
        pointsText.text = $"Trenutni broj bodova: {scoredPoints}.";
    } */

    void RefreshLivesText()
    {
        livesText.text = $"Trenutni broj zivota: {livesRemaining}/{maxLives}.";
    }

    // Update is called once per frame
    void Update()
    {
        if(livesRemaining == 0)
        {
            GameOver();
        }
    }
}
