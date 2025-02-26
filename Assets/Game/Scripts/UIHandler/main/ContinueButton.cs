using UnityEngine;

public class ContinueButton : MonoBehaviour
{
    [SerializeField]
    private GameObject m_UIShortcut;

    [SerializeField]
    private GameObject m_MainMenu;

    public void UIActivation()
    {
        if (m_UIShortcut != null && m_MainMenu != null)
        {
            m_UIShortcut.SetActive(true);

            m_MainMenu.SetActive(false);

            Time.timeScale = 1f;
        }
    }
}
