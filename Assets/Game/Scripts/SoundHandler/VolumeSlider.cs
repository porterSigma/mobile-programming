using UnityEngine;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Slider m_VolumeSlider;

    private const string VolumeKey = "Volume";

    private void Awake()
    {
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);

        AudioListener.volume = savedVolume;

        if (m_VolumeSlider != null)
        {
            m_VolumeSlider.value = savedVolume;

            m_VolumeSlider.onValueChanged.AddListener(ChangeVolume);
        }
    }

    public void ChangeVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();
    }
}
