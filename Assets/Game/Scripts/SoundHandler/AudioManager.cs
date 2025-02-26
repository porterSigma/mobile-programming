using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource m_MusicSource;
    public AudioSource m_SFXSource;

    private bool isPaused = false;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void PlayMusic(AudioClip clip)
    {
        m_MusicSource.clip = clip;
        m_MusicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        m_SFXSource.PlayOneShot(clip);
    }

    public void PauseMusic()
    {
        if(!isPaused)
        {
            m_MusicSource.Pause();
            isPaused = true;
        }
    }

    public void ResumeMusic()
    {
        if(isPaused)
        {
            m_MusicSource.Play();
            isPaused = false;
        }
    }
}
