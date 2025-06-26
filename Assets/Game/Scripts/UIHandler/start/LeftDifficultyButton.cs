using UnityEngine;

public class LeftDifficultyButton : MonoBehaviour
{
    [SerializeField]
    private GameObject m_Difficulty;

    private UnityEngine.UI.Text m_DifficultyText = null;

    private void Awake()
    {
        m_DifficultyText = m_Difficulty.GetComponent<UnityEngine.UI.Text>();
    }

    public void UIDifficultyActivation()
    {
        if (m_DifficultyText != null)
        {
            if (m_DifficultyText.text == "Normal")
            {
                m_DifficultyText.text = "Easy";
                DifficultyManager.Instance.SetDifficulty(DifficultyLevel.Easy);
            }
            else if (m_DifficultyText.text == "Hard")
            {
                m_DifficultyText.text = "Normal";
                DifficultyManager.Instance.SetDifficulty(DifficultyLevel.Normal);
            }
        }
    }
}
