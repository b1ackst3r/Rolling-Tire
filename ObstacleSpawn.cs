using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacles")]
    public GameObject obstacle1;
    public GameObject obstacle2;
    public GameObject obstacle3;

    [Header("Spawn Settings")]
    public float spawnZ = 80f;
    public float obstacleSpacing = 45f;
    public Transform player;

    private float nextSpawnZ = 30f;
    private float[] lanePositions = { -3f, 0f, 3f };

    void Update()
    {
        while (nextSpawnZ < player.position.z + spawnZ)
        {
            SpawnObstacleRow();
            nextSpawnZ += obstacleSpacing;
        }
    }

    void SpawnObstacleRow()
    {
        int type = Random.Range(0, 3);

            if (type == 0)
        {
            int emptyLane = Random.Range(0, 3);
            for (int i = 0; i < 3; i++)
            {
                if (i == emptyLane) continue;
                SpawnAt(obstacle1, lanePositions[i], 0f);
            }
        }
            else if (type == 1)
        {
                SpawnAt(obstacle2, 0f, 1f);
        }
            else
        {
                SpawnAt(obstacle3, 0f, 3f);
        }
    }

        void SpawnAt(GameObject prefab, float laneX, float laneY)
    {
        Vector3 spawnPos = new Vector3(laneX, laneY, nextSpawnZ);
        Instantiate(prefab, spawnPos, prefab.transform.rotation);
    }
}