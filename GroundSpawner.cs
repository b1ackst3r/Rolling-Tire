using UnityEngine;
using System.Collections.Generic;

public class GroundSpawner : MonoBehaviour 
{
    public GameObject groundPrefab;
    public int tilesOnScreen = 10;
    public float tileLength = 40f;
    public Transform player;

    private Vector3 spawnPosition = Vector3.zero;
    private List<GameObject> activeTiles = new List<GameObject>();
     void Start()
    {
        for (int i = 0; i < tilesOnScreen ; i++)
        {
            SpawnTile();
        }
    }
    void Update()
    {
        if (player.position.z > activeTiles[0].transform.position.z + tileLength)
        {
            SpawnTile();
            DeleteOldTile();
        }
    }

    public void SpawnTile() 
    { 
        GameObject tile = Instantiate(groundPrefab, spawnPosition, groundPrefab.transform.rotation);
        activeTiles.Add(tile);
        spawnPosition += Vector3.forward * tileLength;
    }

    void DeleteOldTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}