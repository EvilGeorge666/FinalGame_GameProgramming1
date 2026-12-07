using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIHandler : MonoBehaviour
{
    public TimeManager timeManager;
    public GameObject GameOverUI;
    public GameObject WinUI;
    public TMP_Text TimeText;

    public void Start()
    {
        GameOverUI.SetActive(false);
        WinUI.SetActive(false);
        GameStateManager.state = GameState.Playing;
    }
    public void GameOver()
    {
        GameStateManager.state = GameState.GameOver;
        GameOverUI.SetActive(true);
    }

    public void Win()
    {
        GameStateManager.state = GameState.Win;
        WinUI.SetActive(true);

        TimeSpan time = TimeSpan.FromSeconds(timeManager.elapsedTime);
        TimeText.text = string.Format("Time: {0:00}:{1:00}.{2:00}",
            time.Minutes, time.Seconds, time.Milliseconds / 10);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
