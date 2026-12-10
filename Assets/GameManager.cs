using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] int scoredPoints, maxLives, livesRemaining;
    [SerializeField] TMP_Text pointsText, endText, livesText;
    [SerializeField] GameObject GameStartPanel, GameOverPanel, player, audioPlayer, Player;
    bool isPlaying;
    [SerializeField] Spawner sp;
    //[SerializeField] AudioSource audioSource;
    //[SerializeField] AudioClip audioClip, audioClip2, audioClip3;

    void Start()
    {
        isPlaying = true;
        GameStartPanel.SetActive(true);
        GameOverPanel.SetActive(false);
        livesRemaining = maxLives;
        livesText.text = $"Trenutni broj zivota: {livesRemaining}/{maxLives}";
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

    public void RestartGame()
    {
        isPlaying = true;
        Player.SetActive(true);
        livesRemaining = maxLives;
        GameOverPanel.SetActive(false);
        GameStartPanel.SetActive(true);
        sp.RestartSpawning();
        player.transform.position = new Vector3(0, 0.2f, 0);
        scoredPoints = 0;
    }

    public void AddOnePoint()
    {
        scoredPoints++;
        RefreshText();
        //audioSource.PlayOneShot(audioClip);
    }

    public void AddTenPoints()
    {
        scoredPoints += 10;
        RefreshText();
        //audioSource.PlayOneShot(audioClip2);
    }

    public void SubtractOneLife()
    {
        livesRemaining--;
        RefreshLivesText();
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
            if (livesRemaining == 0)
            {
                GameOver();
            }
    }
}
