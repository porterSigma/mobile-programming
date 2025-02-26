using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameButton : MonoBehaviour
{
    public void NewGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("main");
    }
}
