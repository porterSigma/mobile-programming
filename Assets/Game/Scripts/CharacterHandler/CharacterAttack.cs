using UnityEngine;

#if UNITY_EDITOR
using UnityEditor.Experimental.GraphView;
#endif

public class CharacterAttack : MonoBehaviour
{
    private Animator m_Animator = null;

    private static int Animator_Attack = Animator.StringToHash("ATTACK");

    [SerializeField]
    private SpellPool m_SpellPool;

    [SerializeField]
    private float m_SpellForce = 4f;

    [SerializeField]
    private float m_AttackCooldown;

    private float m_LastAttackTime;

    private Rigidbody m_SpellRigidbody = null;

    void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_LastAttackTime = Time.time;

        if (DifficultyManager.Instance != null)
        {
            m_AttackCooldown = DifficultyManager.Instance.GetAttackCooldown();
        }
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase == TouchPhase.Began)
                {
                    float x = touch.position.x;
                    if (x > Screen.width * 0.15f && x < Screen.width * 0.85f || touch.position.y > Screen.height * 0.33f)
                    {
                        TryAttack();
                        break;
                    }
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        if (Time.time - m_LastAttackTime < m_AttackCooldown)
            return;

        m_LastAttackTime = Time.time;

        if (m_Animator != null)
        {
            AnimatorStateInfo m_StateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);

            if (m_StateInfo.IsName("Attacking"))
            {
                m_Animator.ResetTrigger(Animator_Attack);
                m_Animator.Play("Attacking", 0, 0.5f);
            }
            else
            {
                m_Animator.SetTrigger(Animator_Attack);
            }

            LaunchSpell();
        }
    }

    private void LaunchSpell()
    {
        GameObject spell = m_SpellPool.GetSpell();

        if (spell != null)
        {
            m_SpellRigidbody = spell.GetComponent<Rigidbody>();

            spell.transform.position = transform.position;

            if (m_SpellRigidbody != null)
            {
                m_SpellRigidbody.linearVelocity = Vector3.zero;
                m_SpellRigidbody.angularVelocity = Vector3.zero;

                m_SpellRigidbody.AddForce(Vector3.up * m_SpellForce, ForceMode.Impulse);
            }
        }
    }
}
