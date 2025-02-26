using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShortcutButton : MonoBehaviour
{
    [SerializeField]
    private GameObject m_UI;

    public void UIActivation()
    {
        if (m_UI != null)
        {
            Time.timeScale = 0f;

            m_UI.SetActive(true);

            this.gameObject.SetActive(false);
        }
    }
}
