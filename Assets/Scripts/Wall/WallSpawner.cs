using System.Collections.Generic;
using UnityEngine;

public class WallSpawner : MonoBehaviour
{
    public enum DifficultyMode
    {
        Simple,
        Double
    }

    [Header("References")]
    public Transform player;
    public GameObject wallPrefab;

    [Header("Spawn Settings")]
    public float initialSpacing = 12f;
    public float minSpacing = 6f;
    public float doubleWallGap = 2f;
    public float visibleDistance = 60f;
    public float despawnDistance = 20f;

    [Header("Offsets")]
    public float startOffset = 10f;

    [Header("Difficulty Evolution")]
    public float difficultyIncreaseInterval = 10f;
    [Range(0f, 1f)] public float doubleWallChance = 0.2f;
    public float doubleWallChanceIncrease = 0.08f;
    public float spacingDecrease = 0.2f;

    [Header("Materials")]
    [SerializeField] private Material[] blueMaterials;
    [SerializeField] private Material[] redMaterials;
    [SerializeField] private Material[] greenMaterials;

    [Header("Game Mode")]
    public DifficultyMode difficulty = DifficultyMode.Simple;
    [Range(0f, 1f)] public float randomValueWallType = 0;

    private readonly Queue<GameObject> spawnedWalls = new();
    private float nextSpawnZ;
    private float currentSpacing;
    private float timer = 0f;
    private bool levelFinished = false;

    void Start()
    {
        if (PlayerPrefs.GetInt("GameDifficulty", 0) == 0)
        {
            difficulty = DifficultyMode.Simple;
            randomValueWallType = 0f;
        }
        else
        {
            difficulty = DifficultyMode.Double;
            randomValueWallType = 0.5f;
        }

        currentSpacing = initialSpacing;
        nextSpawnZ = player.position.z + startOffset;

        SpawnPattern();
    }

    void Update()
    {
        if (levelFinished)
        {
            return;

        }
        timer += Time.deltaTime;

        if (timer >= difficultyIncreaseInterval)
        {
            timer = 0f;
            IncreaseDifficulty();
        }

        if (nextSpawnZ < player.position.z + visibleDistance)
        {
            SpawnPattern();
        }
        if (GameManager.Instance.gameTimer.GetTimer() <= 0f)
        {
            SpawnFinishWall();
        }

        CleanupOldWalls();
    }

    void CleanupOldWalls()
    {
        while (spawnedWalls.Count > 0)
        {
            GameObject firstWall = spawnedWalls.Peek();
            if (firstWall == null)
            {
                spawnedWalls.Dequeue();
                continue;
            }

            if (player.position.z - firstWall.transform.position.z > visibleDistance * 1.2f)
            {
                Destroy(spawnedWalls.Dequeue());
                SpawnNextWall();
            }
            else
            {
                break;
            }
        }
    }

    void SpawnPattern()
    {
        bool isDouble = Random.value < doubleWallChance;

        if (isDouble)
        {
            Vector3 firstPos = new(0f, 1f, nextSpawnZ);
            Vector3 secondPos = new(0f, 1f, nextSpawnZ + doubleWallGap);

            spawnedWalls.Enqueue(CreateWall(firstPos));
            spawnedWalls.Enqueue(CreateWall(secondPos));

            nextSpawnZ += currentSpacing + doubleWallGap;
        }
        else
        {
            Vector3 pos = new(0f, 1f, nextSpawnZ);
            spawnedWalls.Enqueue(CreateWall(pos));
            nextSpawnZ += currentSpacing;
        }
    }
    public void SpawnNextWall()
    {
        SpawnPattern();
    }

    GameObject CreateWall(Vector3 pos)
    {
        GameObject wall = Instantiate(wallPrefab, pos, Quaternion.identity);

        Wall wallScript = wall.GetComponent<Wall>();
        Renderer r = wall.GetComponentInChildren<Renderer>();

        if (difficulty == DifficultyMode.Simple)
        {
            wallScript.wallType = Wall.WallType.Red;
            wall.tag = "WallRed";
            if (redMaterials.Length > 0)
                r.material = redMaterials[Random.Range(0, redMaterials.Length)];
        }
        else
        {
            if (Random.value < randomValueWallType)
            {
                wallScript.wallType = Wall.WallType.Red;
                wall.tag = "WallRed";
                if (redMaterials.Length > 0)
                    r.material = redMaterials[Random.Range(0, redMaterials.Length)];
            }
            else
            {
                wallScript.wallType = Wall.WallType.Blue;
                wall.tag = "WallBlue";
                if (blueMaterials.Length > 0)
                    r.material = blueMaterials[Random.Range(0, blueMaterials.Length)];
            }
        }

        return wall;
    }
    public void SpawnFinishWall()
    {
        levelFinished = true; //stop normal spawn

        Vector3 pos = new Vector3(0f, 1f, nextSpawnZ + 10f);

        GameObject wall = Instantiate(wallPrefab, pos, Quaternion.identity);

        Wall wallScript = wall.GetComponent<Wall>();
        wallScript.wallType = Wall.WallType.Green;
        wall.tag = "WallGreen";

        Renderer r = wall.GetComponentInChildren<Renderer>();
        if (greenMaterials.Length > 0)
            r.material = greenMaterials[Random.Range(0, greenMaterials.Length)];

        spawnedWalls.Enqueue(wall);

        Debug.Log(">>> FINISH WALL SPAWNED <<<");
    }

    void IncreaseDifficulty()
    {
        doubleWallChance = Mathf.Min(1f, doubleWallChance + doubleWallChanceIncrease);
        currentSpacing = Mathf.Max(minSpacing, currentSpacing - spacingDecrease);

        Debug.Log($"Difficulty ↑ | doubleWallChance={doubleWallChance:F2}, spacing={currentSpacing:F1}");
    }
}
