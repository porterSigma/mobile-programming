using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private AudioManager m_AudioManager = null;

    [SerializeField]
    private AudioClip m_AudioClip;

    [SerializeField]
    private float winFadingDuration = 3f;

    [SerializeField]
    private GameObject m_WinUIContainter;

    [SerializeField]
    private int m_EnemyNumber;

    private UnityEngine.UI.Image m_Win = null;

    private void Awake()
    {
        m_AudioManager = FindFirstObjectByType<AudioManager>();

        if (m_WinUIContainter != null)
        {
            m_Win = m_WinUIContainter.GetComponent<UnityEngine.UI.Image>();
        }

        if (m_AudioManager != null && m_AudioClip != null)
        {
            m_AudioManager.PlayMusic(m_AudioClip);
        }
        else
        {
            Debug.Log("You have to start from the 'start' scene and add a OST to the GmaeManager script");
        }

        if (DifficultyManager.Instance != null)
        {
            if (SceneManager.GetActiveScene().name == "main")
            {
                m_EnemyNumber = DifficultyManager.Instance.GetEnemyNumberMain();
            }
            else if (SceneManager.GetActiveScene().name == "platforms")
            {
                m_EnemyNumber = DifficultyManager.Instance.GetEnemyNumberPlatforms();
            }
        }

        EnemyMovement.diedcount = 0;
        Debug.Log("diedcount initialization");
    }

    private void Update()
    {
        if (EnemyMovement.diedcount == m_EnemyNumber * 4)
        {
            if (SceneManager.GetActiveScene().name == "main")
            {
                SceneManager.LoadScene("platforms");
            }
            else
            {
                StartCoroutine(FadeInWin());
            }
        }
    }

    public int getEnemyNumber()
    {
        return m_EnemyNumber;
    }

    private IEnumerator FadeInWin()
    {
        if (m_Win != null)
        {
            float elapsedTime = 0f;
            Color startColor = m_Win.color;
            Color targetColor = new Color(m_Win.color.r, m_Win.color.g, m_Win.color.b, 1);

            while (elapsedTime < winFadingDuration)
            {
                m_Win.color = Color.Lerp(startColor, targetColor, elapsedTime / winFadingDuration);
                elapsedTime += Time.unscaledDeltaTime;
                yield return null;
            }
            m_Win.color = targetColor;

            SceneManager.LoadScene("start");
        }
    }
}
