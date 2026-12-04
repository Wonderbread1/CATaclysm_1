using UnityEngine;
using System.Collections;

public class BatWaveSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject batPrefab;
    public Transform[] spawnPoints;

    [Header("Wave Settings")]
    public int totalWaves = 4;
    public int batsPerWave = 3;
    public float timeBetweenWaves = 2f;

    [Header("Initial Spawn Delay")]
    public float initialSpawnDelay = 15f;

    [Header("Spawn Spacing")]
    public float minimumBatSpacing = 0.75f;

    [Header("Key Reward")]
    public GameObject keyPrefab;

    [Header("Persistence")]
    [Tooltip("Unique for each separate encounter. Keep Level1_BatWaves for Level 1.")]
    public string encounterId = "Level1_BatWaves";

    private GameObject[] activeBats;
    private int currentWave = 0;
    private bool waitingForNextWave = false;
    private bool finished = false;
    private float waveTimer = 0f;
    private Vector3 lastBatPosition;
    private GameProgressManager.WaveProgress savedProgress;

    private void Start()
    {
        savedProgress = GameProgressManager.EnsureInstance().GetWaveProgress(encounterId);
        currentWave = Mathf.Clamp(savedProgress.completedWaves, 0, totalWaves);

        if (savedProgress.encounterFinished || currentWave >= totalWaves)
        {
            finished = true;
            RestoreKeyIfNeeded();
            Debug.Log("Bat waves already completed: " + encounterId);
            return;
        }

        // A partly finished wave is replayed; completed waves stay completed.
        StartCoroutine(DelayedFirstWave());
    }

    private IEnumerator DelayedFirstWave()
    {
        yield return new WaitForSeconds(initialSpawnDelay);
        if (!finished)
            SpawnWave();
    }

    private void Update()
    {
        if (finished || activeBats == null)
            return;

        int livingBats = 0;
        foreach (GameObject bat in activeBats)
        {
            if (bat != null)
            {
                livingBats++;
                lastBatPosition = bat.transform.position;
            }
        }

        if (livingBats > 0)
            return;

        if (!waitingForNextWave)
        {
            // Only save waves after ALL their bats have died.
            savedProgress.completedWaves = Mathf.Max(
                savedProgress.completedWaves, currentWave);

            if (currentWave >= totalWaves)
            {
                finished = true;
                savedProgress.encounterFinished = true;
                savedProgress.keyDropPosition = lastBatPosition;
                DropKey();
                return;
            }

            waitingForNextWave = true;
            waveTimer = timeBetweenWaves;
        }

        waveTimer -= Time.deltaTime;
        if (waveTimer <= 0f)
        {
            waitingForNextWave = false;
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        if (batPrefab == null || spawnPoints == null ||
            spawnPoints.Length == 0 || batsPerWave <= 0 || totalWaves <= 0)
        {
            Debug.LogWarning("Bat spawner setup is incomplete!");
            enabled = false;
            return;
        }

        currentWave++;
        activeBats = new GameObject[batsPerWave];
        Debug.Log("Starting bat wave " + currentWave);

        for (int i = 0; i < batsPerWave; i++)
        {
            int randomPoint = Random.Range(0, spawnPoints.Length);
            Transform spawn = spawnPoints[randomPoint];
            if (spawn == null)
                continue;

            Vector3 spawnPosition = FindSpawnPosition(spawn.position, i);
            activeBats[i] = Instantiate(batPrefab, spawnPosition, spawn.rotation);
        }
    }

    private Vector3 FindSpawnPosition(Vector3 center, int batIndex)
    {
        if (batIndex == 0)
            return center;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector2 offset = Random.insideUnitCircle * 1.5f;
            Vector3 candidate = center + new Vector3(offset.x, offset.y, 0f);
            bool tooClose = false;

            for (int j = 0; j < batIndex; j++)
            {
                if (activeBats[j] != null &&
                    Vector2.Distance(candidate, activeBats[j].transform.position)
                    < minimumBatSpacing)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
                return candidate;
        }

        foreach (Transform point in spawnPoints)
        {
            if (point == null)
                continue;

            bool tooClose = false;
            for (int j = 0; j < batIndex; j++)
            {
                if (activeBats[j] != null &&
                    Vector2.Distance(point.position, activeBats[j].transform.position)
                    < minimumBatSpacing)
                {
                    tooClose = true;
                    break;
                }
            }
            if (!tooClose)
                return point.position;
        }

        Debug.LogWarning("Could not find a fully separated bat spawn position.");
        return center;
    }

    private void DropKey()
    {
        if (savedProgress.keyCollected)
            return;

        savedProgress.keyDropped = true;
        SpawnSavedKey();
    }

    private void RestoreKeyIfNeeded()
    {
        if (savedProgress.keyDropped && !savedProgress.keyCollected)
            SpawnSavedKey();
    }

    private void SpawnSavedKey()
    {
        if (keyPrefab == null)
        {
            Debug.LogWarning("BatWaveSpawner: Key prefab missing!");
            return;
        }

        PlayerKeyInventory inventory = FindFirstObjectByType<PlayerKeyInventory>();
        if (inventory != null && inventory.hasLevel1Key)
        {
            savedProgress.keyCollected = true;
            return;
        }

        Instantiate(keyPrefab, savedProgress.keyDropPosition, Quaternion.identity);
        Debug.Log("Level 1 key spawned at " + savedProgress.keyDropPosition);
    }
}
