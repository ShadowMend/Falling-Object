using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] int scoredPoints, maxLives, livesRemaining;
    [SerializeField] TMP_Text pointsText, endText, livesText;
    [SerializeField] GameObject GameStartPanel, GameOverPanel, MainMenuPanel, audioPlayer, Player;
    bool isPlaying;
    [SerializeField] Spawner sp;
    //[SerializeField] AudioSource audioSource;
    //[SerializeField] AudioClip audioClip, audioClip2, audioClip3;

    void Start()
    {
        MainMenuPanel.SetActive(true);
        GameStartPanel.SetActive(false);
        GameOverPanel.SetActive(false);
        Player.SetActive(false);
        isPlaying = false;
        //audioSource = GetComponent<AudioSource>();
    }

    void GameOver()
    {
        isPlaying = false;
        endText.text = $"Kraj igre. Ostvarili ste {scoredPoints} bodova.";
        GameStartPanel.SetActive(false);
        GameOverPanel.SetActive(true);
        sp.StopSpawning();
        Player.SetActive(false);
    }

    public void QuitToMainMenu()
    {
        GameStartPanel.SetActive(false);
        GameOverPanel.SetActive(false);
        MainMenuPanel.SetActive(true);   
    }

    public void RestartGame()
    {
        MainMenuPanel.SetActive(false);
        isPlaying = true;
        Player.SetActive(true);
        livesRemaining = maxLives;
        GameOverPanel.SetActive(false);
        GameStartPanel.SetActive(true);
        sp.RestartSpawning();
        Player.transform.position = new Vector3(0, 0.2f, 1f);
        scoredPoints = 0;
        livesText.text = $"Trenutni broj zivota: {livesRemaining}/{maxLives}";
        pointsText.text = $"Trenutni broj bodova: {scoredPoints}";
    }

    public void AddOnePoint()
    {
        scoredPoints++;
        RefreshText();
        //audioSource.PlayOneShot(audioClip);
        Debug.Log($"Trenutni broj bodova: {scoredPoints}");
    }

    public void SubtractOneLife()
    {
        livesRemaining--;
        RefreshLivesText();
        if (livesRemaining == 0)
            GameOver();
        //audioSource.PlayOneShot(audioClip3);
    }

    void RefreshText()
    {
        pointsText.text = $"Trenutni broj bodova: {scoredPoints}.";
    }

    void RefreshLivesText()
    {
        livesText.text = $"Trenutni broj zivota: {livesRemaining}/{maxLives}.";
    }

    void Update()
    {
            /*if (livesRemaining == 0)
            {
                GameOver();
            }
            */
    }
}
