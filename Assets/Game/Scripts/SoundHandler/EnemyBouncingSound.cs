using UnityEngine;

public class EnemyBouncingSound : MonoBehaviour
{
    [SerializeField]
    private AudioClip m_GroundBouncingEffect;

    [SerializeField]
    private AudioClip m_HorizontalBouncingEffect;

    private AudioManager m_AudioManager = null;

    private void Awake()
    {
        m_AudioManager = FindFirstObjectByType<AudioManager>();
    }

    public void GroundBouncingEffect()
    {
        if (m_AudioManager != null && m_GroundBouncingEffect != null)
        {
            m_AudioManager.PlaySFX(m_GroundBouncingEffect);
        }
    }

    public void HorizontalBouncingEffect()
    {
        if (m_AudioManager != null && m_HorizontalBouncingEffect != null)
        {
            m_AudioManager.PlaySFX(m_HorizontalBouncingEffect);
        }
    }
}
