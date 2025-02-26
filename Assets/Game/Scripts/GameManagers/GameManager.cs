using UnityEngine;

public class GameManager : MonoBehaviour
{
    private AudioManager m_AudioManager = null;

    [SerializeField]
    private AudioClip m_AudioClip;

    private void Awake()
    {
        m_AudioManager = FindFirstObjectByType<AudioManager>();
        if(m_AudioManager != null && m_AudioClip != null)
        {
            m_AudioManager.PlayMusic(m_AudioClip);
        }
        else
        {
            Debug.Log("You have to start from the 'start' scene and add a OST to the GmaeManager script");
        }
    }
}
