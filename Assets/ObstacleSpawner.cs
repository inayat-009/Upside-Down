using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab; // Assign the obstacle prefab in Inspector
    public float spawnRate = 2f; // Time between spawns
    public float spawnDistanceAhead = 10f; // Spawn ahead of the player
    public float minY = -2f, maxY = 2f; // Range for obstacle height
    public Transform player; // Assign the player in Inspector

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        // Position obstacles randomly in front of the player
        float spawnY = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(player.position.x + spawnDistanceAhead, spawnY, 0f);
        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }
}
