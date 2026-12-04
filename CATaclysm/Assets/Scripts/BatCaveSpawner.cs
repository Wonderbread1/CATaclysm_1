
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BatCaveSpawner : MonoBehaviour
{
    [Header("Bat Prefab")]
    public GameObject batPrefab;

    [Header("Spawn Settings")]
    [Min(1)] public int maxBats = 3;
    [Min(0f)] public float initialDelay = 0.5f;
    [Min(0f)] public float spawnInterval = 1.5f;
    [Min(0f)] public float replacementDelay = 1f;

    [Header("Respawn Settings")]
    public bool enableRespawning = true;

    [Header("Bat Follow Delay")]
    [Min(0f)] public float followDelay = 1.5f;

    [Header("Spawn Position")]
    public Transform spawnPoint;

    [Header("Spawner Status")]
    public bool isActivated = false;

    private readonly List<GameObject> activeBats =
        new List<GameObject>();

    private Coroutine spawnRoutine;
    private bool stopped = false;

    // Track total bats spawned when respawning is off.
    private int totalBatsSpawned = 0;

    private void Start()
    {
        isActivated = false;
        totalBatsSpawned = 0;
    }

    public void ActivateSpawner()
    {
        if (isActivated || stopped)
            return;

        if (batPrefab == null)
        {
            Debug.LogWarning(
                gameObject.name + ": No Bat Prefab assigned!"
            );
            return;
        }

        isActivated = true;

        spawnRoutine = StartCoroutine(
            MaintainBatPopulation()
        );

        Debug.Log(
            gameObject.name +
            " activated! Respawning: " +
            enableRespawning
        );
    }

    private IEnumerator MaintainBatPopulation()
    {
        yield return new WaitForSeconds(initialDelay);

        while (isActivated && !stopped)
        {
            // Remove defeated bats from the active list.
            activeBats.RemoveAll(bat => bat == null);

            // MODE 1:
            // Respawning enabled.
            // Maintain up to maxBats alive at a time.
            if (enableRespawning)
            {
                if (activeBats.Count < maxBats)
                {
                    SpawnBat();

                    yield return new WaitForSeconds(
                        spawnInterval
                    );
                }
                else
                {
                    yield return new WaitForSeconds(
                        replacementDelay
                    );
                }
            }

            // MODE 2:
            // Respawning disabled.
            // Spawn maxBats total, then stop.
            else
            {
                if (totalBatsSpawned >= maxBats)
                {
                    Debug.Log(
                        gameObject.name +
                        ": All bats spawned. " +
                        "Respawning disabled."
                    );

                    spawnRoutine = null;
                    yield break;
                }

                SpawnBat();

                yield return new WaitForSeconds(
                    spawnInterval
                );
            }
        }

        spawnRoutine = null;
    }

    private void SpawnBat()
    {
        Vector3 position = spawnPoint != null
            ? spawnPoint.position
            : transform.position;

        GameObject newBat = Instantiate(
            batPrefab,
            position,
            Quaternion.identity
        );

        activeBats.Add(newBat);

        // Track how many bats have spawned.
        totalBatsSpawned++;

        // Temporarily disable chasing.
        BatFollow batFollow =
            newBat.GetComponent<BatFollow>();

        if (batFollow != null)
        {
            batFollow.enabled = false;

            StartCoroutine(
                EnableBatFollowAfterDelay(
                    newBat,
                    batFollow
                )
            );
        }

        Debug.Log(
            gameObject.name +
            " spawned a bat! Total spawned: " +
            totalBatsSpawned
        );
    }

    private IEnumerator EnableBatFollowAfterDelay(
        GameObject bat,
        BatFollow batFollow)
    {
        yield return new WaitForSeconds(followDelay);

        // Check that the bat still exists.
        if (bat == null || batFollow == null)
            yield break;

        // Don't activate chasing after level completion.
        if (stopped || !isActivated)
            yield break;

        batFollow.enabled = true;

        Debug.Log(
            bat.name + " has started chasing!"
        );
    }

    public void StopSpawner()
    {
        stopped = true;
        isActivated = false;

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }
}
