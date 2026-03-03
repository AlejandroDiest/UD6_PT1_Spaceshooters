using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("JuegoScene");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("JuegoScene");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("StartScene");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}