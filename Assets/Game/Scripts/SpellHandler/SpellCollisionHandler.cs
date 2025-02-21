using UnityEngine;

public class SpellCollisionHandler : MonoBehaviour
{
    private SpellPool m_SpellPool;

    private void Awake()
    {
        m_SpellPool = FindAnyObjectByType<SpellPool>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(m_SpellPool != null)
        {
            m_SpellPool.ReturnSpell(gameObject);
        }
    }
}
