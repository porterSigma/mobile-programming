using UnityEngine;

public class EnemyDyingSound : MonoBehaviour
{
    [SerializeField]
    public AudioClip m_DyingEffect;

    private AudioManager m_AudioManager = null;

    private void Awake()
    {
        m_AudioManager = FindFirstObjectByType<AudioManager>();
    }

    public void DyingEffect()
    {
        if (m_AudioManager != null)
        {
            m_AudioManager.PlaySFX(m_DyingEffect);
        }
    }
}
