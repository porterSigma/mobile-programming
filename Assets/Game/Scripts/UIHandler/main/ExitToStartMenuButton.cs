using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToStartMenuButton : MonoBehaviour
{
    public void ExitToStartMenu()
    {
        SceneManager.LoadScene("start");
    }
}
