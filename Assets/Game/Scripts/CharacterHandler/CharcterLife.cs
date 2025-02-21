using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Rendering.Universal;

public class CharcterLife : MonoBehaviour
{
    [SerializeField]
    private int m_Life = 3;

    [SerializeField]
    private float invulnerabilityDuration = 2f;

    private Animator m_Animator = null;

    private BoxCollider m_BoxCollider = null;

    private static int Animator_Hit = Animator.StringToHash("HIT");
    private static int Animator_Life = Animator.StringToHash("LIFE");
    private static int Animator_Hurt = Animator.StringToHash("IsHurt");
    private static int Animator_Dead = Animator.StringToHash("IsDead");

    private bool isInvulnerable = false;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_BoxCollider = GetComponent<BoxCollider>();
    }

    void Start()
    {
        if(m_Animator != null)
        {
            m_Animator.SetInteger("LIFE", m_Life);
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
                m_Animator.SetBool("IsDead", true);
            }
            else
            {
                m_Animator.SetBool("IsHurt", true);
            }

            isInvulnerable = true;
            if(m_BoxCollider != null)
            {
                m_BoxCollider.enabled = false;
            }
            StartCoroutine(InvulnerabilityTimer(invulnerabilityDuration));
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
        Time.timeScale = 0f;

        m_Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    public void GameOver()
    {
        m_Animator.enabled = false;
    }
}
