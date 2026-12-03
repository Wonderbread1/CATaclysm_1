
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

    private void Start()
    {
        isActivated = false;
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

        Debug.Log(gameObject.name + " activated!");
    }

    private IEnumerator MaintainBatPopulation()
    {
        yield return new WaitForSeconds(initialDelay);

        while (isActivated && !stopped)
        {
            // Remove defeated bats.
            activeBats.RemoveAll(bat => bat == null);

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

        // NEW: Temporarily disable chasing.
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
            " spawned a bat! Active bats: " +
            activeBats.Count
        );
    }

    // NEW: Wait before allowing the bat to chase.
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
