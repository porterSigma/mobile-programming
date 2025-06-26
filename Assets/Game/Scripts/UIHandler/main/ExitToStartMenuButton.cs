using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToStartMenuButton : MonoBehaviour
{
    public void ExitToStartMenu()
    {
        Destroy(GameObject.Find("AudioManager"));
        Destroy(GameObject.Find("DifficultyManager"));
        SceneManager.LoadScene("start");
    }
}
