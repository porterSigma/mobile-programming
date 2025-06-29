using UnityEngine;
using UnityEngine.UI;

public class DifficultyText : MonoBehaviour
{
    private Text m_DifficultyText;
    void Start()
    {
        m_DifficultyText = GetComponent<Text>();
        string alpha = PlayerPrefs.GetString("Difficulty", "Normal");

        if (m_DifficultyText != null)
        {
            m_DifficultyText.text = alpha;
        }
    }
}
