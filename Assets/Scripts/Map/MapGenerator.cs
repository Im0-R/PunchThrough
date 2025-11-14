using UnityEngine;
using System.Collections.Generic;

public class InfiniteMapManager : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject[] groundPrefabs;

    [Header("Settings")]
    public float chunkLength = 20f;
    public int chunksVisible = 5;
    public float despawnDistance = 30f;

    private float nextSpawnZ = 0f;
    private List<GameObject> activeChunks = new();

    void Start()
    {
        for (int i = 0; i < chunksVisible; i++)
        {
            SpawnChunk();
        }
    }

    void Update()
    {
        if (player.position.z > nextSpawnZ - (chunksVisible * chunkLength))
        {
            SpawnChunk();
        }

        if (activeChunks.Count > 0)
        {
            GameObject firstChunk = activeChunks[0];
            if (player.position.z - firstChunk.transform.position.z > despawnDistance)
            {
                Destroy(firstChunk);
                activeChunks.RemoveAt(0);
            }
        }
    }

    void SpawnChunk()
    {
        GameObject prefab = groundPrefabs[Random.Range(0, groundPrefabs.Length)];
        Vector3 spawnPos = new Vector3(0f, 0f, nextSpawnZ);

        GameObject newChunk = Instantiate(prefab, spawnPos, Quaternion.identity);
        activeChunks.Add(newChunk);

        nextSpawnZ += chunkLength;
    }
}
