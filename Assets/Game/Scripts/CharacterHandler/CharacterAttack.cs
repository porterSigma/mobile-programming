using System.Runtime.CompilerServices;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CharacterAttack : MonoBehaviour
{
    private Animator m_Animator = null;

    private static int Animator_Attack = Animator.StringToHash("ATTACK");

    [SerializeField]
    private SpellPool m_SpellPool;

    [SerializeField]
    private float m_SpellForce = 4f;

    private Rigidbody m_SpellRigidbody = null;

    void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    void Update()
    {
        bool attack = Input.GetKeyDown(KeyCode.Space);
        
        if(m_Animator != null && attack)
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

        if(spell != null)
        {
            m_SpellRigidbody = spell.GetComponent<Rigidbody>(); 

            spell.transform.position = transform.position;

            if(m_SpellRigidbody != null)
            {
                m_SpellRigidbody.AddForce(Vector3.up * m_SpellForce, ForceMode.Impulse);
            }
        }
    }
}
