using UnityEngine;

public class SpellSound : MonoBehaviour
{
    [SerializeField]
    private AudioClip m_SpellEffect;

    private AudioManager m_AudioManager = null;

    private bool isBeenCreated= false;

    private void Awake()
    {
        m_AudioManager = FindFirstObjectByType<AudioManager>();
    }

    private void Start()
    {
        if (m_AudioManager != null)
        {
            m_AudioManager.PlaySFX(m_SpellEffect);
            isBeenCreated = true;
        }
    }

    private void OnEnable()
    {
        if(isBeenCreated && m_AudioManager != null)
        {
            m_AudioManager.PlaySFX(m_SpellEffect);
        }
    }
}
