using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class GammaEffect : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Slider m_GammaSlider;

    private PostProcessVolume m_PostProcessVolume = null;

    private AutoExposure m_AutoExposure = null;

    private const string GammaKey = "Gamma";

    private void Awake()
    {
        m_PostProcessVolume = GetComponent<PostProcessVolume>();
        if(m_PostProcessVolume != null)
        {
            m_PostProcessVolume.profile.TryGetSettings(out m_AutoExposure);
        }
    }

    void Start()
    {
        float savedGamma = PlayerPrefs.GetFloat(GammaKey, 1.0f);
        ChangeGamma(savedGamma);

        m_GammaSlider.value = savedGamma;
        m_GammaSlider.onValueChanged.AddListener(ChangeGamma);
    }

    void ChangeGamma(float value)
    {
        m_AutoExposure.keyValue.value = value;

        PlayerPrefs.SetFloat(GammaKey, value);
        PlayerPrefs.Save();
    }
}
