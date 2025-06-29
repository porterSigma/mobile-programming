using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class CharcterLife : MonoBehaviour
{
    [SerializeField]
    private int m_Life;

    [SerializeField]
    private float invulnerabilityDuration = 2f;

    [SerializeField]
    private float gameOverFadingDuration = 3f;

    private Animator m_Animator = null;

    private BoxCollider m_BoxCollider = null;

    [SerializeField]
    private GameObject m_HitPointsUIContainter;

    [SerializeField]
    private GameObject m_GameOverUIContainter;

    [SerializeField]
    private GameObject m_MainMenuShortcutUI;
    [SerializeField]
    private GameObject m_JoystickShortcutUI;

    private GameObject m_HP = null;

    private UnityEngine.UI.Image m_GameOver = null;

    private static int Animator_Hit = Animator.StringToHash("HIT");
    private static int Animator_Life = Animator.StringToHash("LIFE");
    private static int Animator_Hurt = Animator.StringToHash("IsHurt");
    private static int Animator_Dead = Animator.StringToHash("IsDead");

    private bool isInvulnerable = false;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_BoxCollider = GetComponent<BoxCollider>();
        m_GameOver = m_GameOverUIContainter.GetComponent<UnityEngine.UI.Image>();

        if (DifficultyManager.Instance != null)
        {
            m_Life = DifficultyManager.Instance.GetCharacterLifes();
        }
    }

    void Start()
    {
        if (m_Animator != null)
        {
            m_Animator.SetInteger("LIFE", m_Life);
        }

        int totalIcons = m_HitPointsUIContainter.transform.childCount;

        for (int i = 0; i < totalIcons; i++)
        {
            GameObject icon = m_HitPointsUIContainter.transform.GetChild(i).gameObject;
            icon.GetComponent<UnityEngine.UI.Image>().enabled = (i < m_Life);
        }

        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !isInvulnerable)
        {
            m_Life--;
            m_Animator.SetInteger("LIFE", m_Life);
            m_Animator.SetTrigger("HIT");

            if (m_Life == 0)
            {
                GetComponent<CharacterHurtingSound>().LoosingEffect();

                m_Animator.SetBool("IsDead", true);
            }
            else
            {
                GetComponent<CharacterHurtingSound>().CryingEffect();

                m_Animator.SetBool("IsHurt", true);
            }

            isInvulnerable = true;
            if(m_BoxCollider != null)
            {
                m_BoxCollider.enabled = false;
            }
            StartCoroutine(InvulnerabilityTimer(invulnerabilityDuration));

            m_HP = m_HitPointsUIContainter.transform.GetChild(m_Life).gameObject;
            if (m_HP != null)
            {
                m_HP.GetComponent<UnityEngine.UI.Image>().enabled = false;
            }
        }
    }

    private IEnumerator InvulnerabilityTimer(float timer)
    {
        yield return new WaitForSeconds(timer);

        m_BoxCollider.enabled = true;
        isInvulnerable = false;
    }

    public void ResetHurtState()
    {
        m_Animator.SetBool("IsHurt", false);
    }

    public void EndGame()
    {
        if(m_MainMenuShortcutUI != null)
        {
            m_MainMenuShortcutUI.SetActive(false);
        }

        if (m_JoystickShortcutUI != null)
        {
            m_JoystickShortcutUI.SetActive(false);
        }

        Time.timeScale = 0f;

        m_Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    public void GameOver()
    {
        m_Animator.enabled = false;
        StartCoroutine(FadeInGameOver());
    }

    private IEnumerator FadeInGameOver()
    {
        if (m_GameOver != null)
        {
            float elapsedTime = 0f;
            Color startColor = m_GameOver.color;
            Color targetColor = new Color(m_GameOver.color.r, m_GameOver.color.g, m_GameOver.color.b, 1);

            while (elapsedTime < gameOverFadingDuration)
            {
                m_GameOver.color = Color.Lerp(startColor, targetColor, elapsedTime / gameOverFadingDuration);
                elapsedTime += Time.unscaledDeltaTime;
                yield return null;
            }
            m_GameOver.color = targetColor;
            
            SceneManager.LoadScene("start");
        }
    }
}
