using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [SerializeField]
    private GameObject enemyPrefab;
    [SerializeField]
    private Sprite enemy2Sprite;
    [SerializeField]
    private AudioClip enemy2AudioClip;
    [SerializeField]
    private Sprite enemy3Sprite;
    [SerializeField]
    private AudioClip enemy3AudioClip;

    private Queue<GameObject> enemy2Pool = new Queue<GameObject>();
    private Queue<GameObject> enemy3Pool = new Queue<GameObject>();

    private void OnDestroy()
    {
        ClearPool();
    }

    public void ClearPool()
    {
        while (enemy2Pool.Count > 0)
        {
            GameObject enemy = enemy2Pool.Dequeue();
            Destroy(enemy);
        }
        while (enemy3Pool.Count > 0)
        {
            GameObject enemy = enemy3Pool.Dequeue();
            Destroy(enemy);
        }
    }

    public GameObject SpawnEnemy(Vector3 position)
    {
        GameObject enemy1 = Instantiate(enemyPrefab, position, Quaternion.identity);

        for (int i = 0; i < 2; i++)
        {
            GameObject enemy2 = Instantiate(enemyPrefab);
            enemy2.GetComponent<EnemyMovement>().SetId(2);
            enemy2.transform.localScale = enemy1.transform.localScale * 0.5f;
            enemy2.GetComponent<SpriteRenderer>().sprite = enemy2Sprite;
            enemy2.GetComponent<EnemyDyingSound>().m_DyingEffect = enemy2AudioClip;
            enemy2.SetActive(false);
            enemy2Pool.Enqueue(enemy2);
        }

        for (int i = 0; i < 4; i++)
        {
            GameObject enemy3 = Instantiate(enemyPrefab);
            enemy3.GetComponent<EnemyMovement>().SetId(3);
            enemy3.transform.localScale = enemy1.transform.localScale * 0.25f;
            enemy3.GetComponent<SpriteRenderer>().sprite = enemy3Sprite;
            enemy3.GetComponent<EnemyDyingSound>().m_DyingEffect = enemy3AudioClip;
            enemy3.SetActive(false);
            enemy3Pool.Enqueue(enemy3);
        }

        return enemy1;
    }

    public GameObject GetEnemy2(Vector3 position)
    {
        if (enemy2Pool.Count > 0)
        {
            GameObject enemy = enemy2Pool.Dequeue();
            enemy.transform.position = position;
            enemy.SetActive(true);
            return enemy;
        }
        return null;
    }

    public GameObject GetEnemy3(Vector3 position)
    {
        if (enemy3Pool.Count > 0)
        {
            GameObject enemy = enemy3Pool.Dequeue();
            enemy.transform.position = position;
            enemy.SetActive(true);
            return enemy;
        }
        return null;
    }
}
