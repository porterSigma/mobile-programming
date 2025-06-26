using UnityEngine;
using UnityEngine.UI;

public class RightDifficultyButton : MonoBehaviour
{
    [SerializeField]
    private GameObject m_Difficulty;

    private Text m_DifficultyText = null;

    private void Awake()
    {
        m_DifficultyText = m_Difficulty.GetComponent<Text>();
    }

    public void UIDifficultyActivation()
    {
        if(m_DifficultyText != null)
        {
            if (m_DifficultyText.text == "Normal")
            {
                m_DifficultyText.text = "Hard";
                DifficultyManager.Instance.SetDifficulty(DifficultyLevel.Hard);
            }
            else if (m_DifficultyText.text == "Easy")
            {
                m_DifficultyText.text = "Normal";
                DifficultyManager.Instance.SetDifficulty(DifficultyLevel.Normal);
            }
        }
    }
}
