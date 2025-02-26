using UnityEngine;

public class CharacterHurtingSound : MonoBehaviour
{
    [SerializeField]
    private AudioClip m_CryingEffect;

    [SerializeField]
    private AudioClip m_LoosingEffect;

    private AudioManager m_AudioManager = null;

    private void Awake()
    {
        m_AudioManager = FindFirstObjectByType<AudioManager>();
    }

    public void CryingEffect()
    {
        if (m_AudioManager != null && m_CryingEffect != null)
        {
            m_AudioManager.PlaySFX(m_CryingEffect);
        }
    }

    public void LoosingEffect()
    {
        if (m_AudioManager != null && m_LoosingEffect != null)
        {
            m_AudioManager.PlaySFX(m_LoosingEffect);
        }
    }
}
