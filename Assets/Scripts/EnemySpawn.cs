using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnInterval = 1f;
    public float spawnDistance = 12f;

    private float timer;

    void Update()
    {
        if (player == null) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        Vector2 spawnPosition = (Vector2)player.position + (randomDirection * spawnDistance);

        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        EnemyChase chaseScript = newEnemy.GetComponent<EnemyChase>();
        if (chaseScript != null)
        {
            chaseScript.player = this.player;
        }
    }
}
