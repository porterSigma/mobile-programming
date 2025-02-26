using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    [SerializeField]
    private GameObject[] m_UI;

    public void UIActivation()
    {
        if(m_UI != null)
        {

            for (int i = 0; i < m_UI.Count(); ++i)
            {
                m_UI[i].SetActive(!m_UI[i].activeSelf);
            }

            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(GetComponent<GameObject>());
        }
    }
}
