using UnityEngine;
using System.Collections.Generic;

public class SpellPool : MonoBehaviour
{
    [SerializeField]
    private int poolSize = 15;

    [SerializeField]
    private GameObject spellPrefab;

    private Queue<GameObject> spellPool = new Queue<GameObject>();

    void Awake()
    {
        if(spellPrefab != null)
        {
            for(int i = 0; i < poolSize; i++)
            {
                GameObject spell = Instantiate(spellPrefab);
                spell.SetActive(false);
                spellPool.Enqueue(spell);
            }
        }
    }

    private void OnDestroy()
    {
        if (spellPrefab != null)
        {
            while(spellPool.Count > 0)
            {
                GameObject spell = spellPool.Dequeue();
                Destroy(spell);
            }
        }
    }

    public GameObject GetSpell()
    {
        if(spellPool.Count > 0)
        {
            GameObject spell = spellPool.Dequeue();
            spell.SetActive(true);
            return spell;
        }
        return null;
    }

    public void ReturnSpell(GameObject spell)
    {
        spell.SetActive(false);
        spellPool.Enqueue(spell);
    }
}
