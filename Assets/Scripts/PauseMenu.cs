using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public void PauseGame() {
        gameObject.SetActive(true);
        Time.timeScale = 0.0f;
    }

    public void UnpauseGame() {
        gameObject.SetActive(false);
        Time.timeScale = 1.0f;
    }

    public void RestartGame() {
        GameStatMgr.ResetStats();
        Timer.ResetTime();
        gameObject.SetActive(false);
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu() {
        GameStatMgr.ResetStats();
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(0);
    }

    public void QuitGame() {
        GameStatMgr.ResetStats();
        Application.Quit();
    }
}
