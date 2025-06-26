using UnityEngine;

public class SpellBloomEffect : MonoBehaviour
{
    [SerializeField]
    private float pulseSpeed = 3f;

    private float timer = 0f;

    private Material m_Mat;

    private Color m_OriginalColor;

    void Start()
    {
        m_Mat = GetComponent<SpriteRenderer>().material;
        m_OriginalColor = m_Mat.GetColor("_EmissionColor");
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (m_Mat != null)
        {
            float intensity = Mathf.Lerp(0.5f, 1.5f, Mathf.PingPong(timer * pulseSpeed, 1f));
            m_Mat.SetColor("_EmissionColor", m_OriginalColor * intensity);
        }
    }
}