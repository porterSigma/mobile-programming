using UnityEngine;
using UnityEngine.EventSystems;

public class ContinueButtonSound : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private AudioClip m_ButtonClicked;

    private AudioManager m_AudioManager = null;

    private void Awake()
    {
        m_AudioManager = FindFirstObjectByType<AudioManager>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(m_ButtonClicked != null && m_AudioManager != null)
        {
            m_AudioManager.PlaySFX(m_ButtonClicked);
            m_AudioManager.ResumeMusic();
        }
        else
        {
            Debug.Log("You have to start from the 'start' scene and add a SFX to the ButtonSound script");
        }
    }
}
