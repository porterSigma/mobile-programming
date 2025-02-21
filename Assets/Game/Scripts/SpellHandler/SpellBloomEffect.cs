using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class SpellBloomEffect : MonoBehaviour
{
    private PostProcessVolume m_PostProcessVolume = null;
    private Bloom m_Bloom = null;

    [SerializeField]
    private float pulseSpeed = 45f;

    private void Awake()
    {
        m_PostProcessVolume = GetComponent<PostProcessVolume>();
        m_PostProcessVolume.enabled = false;
    }

    private void OnEnable()
    {
        m_PostProcessVolume.enabled = true;
    }

    void Start()
    {
        if (m_PostProcessVolume != null)
        {
            m_PostProcessVolume.profile.TryGetSettings(out m_Bloom);
        }
    }

    void Update()
    {
        if (m_Bloom != null)
        {
            float newIntensity = 65f + Mathf.PingPong(Time.time * pulseSpeed, 20f);
            m_Bloom.intensity.value = newIntensity;
        }
    }

    private void OnDisable()
    {
        m_PostProcessVolume.enabled = false;
    }
}