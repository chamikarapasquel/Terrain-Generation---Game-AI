using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    void Start()
    {
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        Vector3 randomPos = new Vector3(
            Random.Range(-40, 40),
            10f,
            Random.Range(-40, 40)
        );

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomPos, out hit, 20f, NavMesh.AllAreas))
        {
            Instantiate(enemyPrefab, hit.position, Quaternion.identity);
        }
        else
        {
            SpawnEnemy(); 
        }
    }
}
