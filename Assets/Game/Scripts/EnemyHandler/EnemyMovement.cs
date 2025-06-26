using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody m_RigidBody = null;
    private EnemyPool m_EnemyPool = null;

    [SerializeField]
    private float m_InitialBouncingForce = 13f;
    [SerializeField]
    private float m_BouncingDecreaseRate = 0.85f;
    [SerializeField]
    private float m_MinimalBouncingForce = 8f;

    private float currentBouncingForce;

    [SerializeField]
    private int direction = 1;

    [SerializeField]
    private float m_HorizontalSpeed = 5f;

    private int id = 1; // 1 if Enemy1, 2 if Enemy2, 3 if Enemy3

    static public int diedcount;

    private void Awake()
    {
        m_RigidBody = GetComponent<Rigidbody>();
        m_EnemyPool = FindAnyObjectByType<EnemyPool>();
        currentBouncingForce = m_InitialBouncingForce;
        diedcount = 0;
    }

    private void FixedUpdate()
    {
        transform.position += (Vector3.right * direction * m_HorizontalSpeed * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (m_RigidBody != null && collision.gameObject.CompareTag("GroundEdge"))
        {
            m_RigidBody.AddForce(Vector3.up * currentBouncingForce, ForceMode.Impulse);

            currentBouncingForce = Mathf.Max(currentBouncingForce * m_BouncingDecreaseRate, m_MinimalBouncingForce);

            GetComponent<EnemyBouncingSound>().GroundBouncingEffect();
        }
        else if (collision.gameObject.CompareTag("HorizontalEdge"))
        {
            direction *= -1;

            GetComponent<EnemyBouncingSound>().HorizontalBouncingEffect();
        }
        else if (m_RigidBody != null && collision.gameObject.CompareTag("RoofEdge"))
        {

            m_RigidBody.AddForce(Vector3.up * -(m_InitialBouncingForce / 4f), ForceMode.Impulse);

            currentBouncingForce = Mathf.Max(currentBouncingForce * m_BouncingDecreaseRate, m_MinimalBouncingForce);

            GetComponent<EnemyBouncingSound>().GroundBouncingEffect();
        }


        if (collision.gameObject.CompareTag("Spell") || collision.gameObject.CompareTag("Character"))
        {
            if (collision.gameObject.CompareTag("Spell"))
            {
                GetComponent<EnemyDyingSound>().DyingEffect();
            }

            ++diedcount;

            if (id == 1)
            {
                SpawnAndReplace(true);
            }
            else if (id == 2)
            {
                SpawnAndReplace(false);
            }
            else if (id == 3)
            {
                Destroy(gameObject);
            }
        }
    }

    public void SetDirection(int newDirection)
    {
        direction = newDirection;
    }

    public int GetId()
    {
        return id;
    }

    public void SetId(int newId)
    {
        id = newId;
    }

    public void SetBouncingForce(float newForce)
    {
        currentBouncingForce = newForce;
    }

    private void SpawnAndReplace(bool isEnemy1)
    {
        Vector3 position = transform.position;
        GameObject e1 = null;
        GameObject e2 = null;

        if (isEnemy1)
        {
            e1 = m_EnemyPool.GetEnemy2(position);
            e2 = m_EnemyPool.GetEnemy2(position);
        }
        else
        {
            e1 = m_EnemyPool.GetEnemy3(position);
            e2 = m_EnemyPool.GetEnemy3(position);
        }

        if (e1 != null)
        {
            e1.GetComponent<EnemyMovement>().SetDirection(-1);
            e1.GetComponent<EnemyMovement>().SetBouncingForce(currentBouncingForce);
        }
        if (e2 != null)
        {
            e2.GetComponent<EnemyMovement>().SetBouncingForce(currentBouncingForce);
        }

        Destroy(gameObject);
    }
}
