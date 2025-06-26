using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private EnemyPool m_EnemyPool;

    [SerializeField]
    private Vector3[] m_EnemyPosition;

    private int m_EnemyNumber;

    private void Awake()
    {
        m_EnemyPool = FindAnyObjectByType<EnemyPool>();
    }

    private void Start()
    {
        m_EnemyNumber = GetComponent<GameManager>().getEnemyNumber();

        if (m_EnemyPosition.Length < m_EnemyNumber)
        {
            m_EnemyPosition = new Vector3[m_EnemyNumber];
        }

        for (int i = 0; i < m_EnemyNumber; ++i)
        {
            GameObject m_Enemy = m_EnemyPool.SpawnEnemy(m_EnemyPosition[i]);
            if (i % 2 == 0)
            {
                m_Enemy.GetComponent<EnemyMovement>().SetDirection(-1);
            }
        }
    }

    public int getEnemyNumber()
    {
        return m_EnemyNumber;
    }
}
