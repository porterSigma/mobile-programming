using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private EnemyPool m_EnemyPool;

    [SerializeField]
    private Vector3 m_PositionFirstEnemy = new Vector3(-5, 4.5f, 0);

    [SerializeField]
    private Vector3 m_PositionSecondEnemy = new Vector3(2, 4.5f, 0);

    private void Awake()
    {
        m_EnemyPool = FindAnyObjectByType<EnemyPool>();
    }

    private void Start()
    {
        GameObject m_FirstEnemy = m_EnemyPool.SpawnEnemy(m_PositionFirstEnemy);
        m_FirstEnemy.GetComponent<EnemyMovement>().SetDirection(-1);

        m_EnemyPool.SpawnEnemy(m_PositionSecondEnemy);
    }
}
