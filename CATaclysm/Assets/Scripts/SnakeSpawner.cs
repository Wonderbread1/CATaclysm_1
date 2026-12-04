
using UnityEngine;
using System.Collections;

public class SnakeSpawner : MonoBehaviour
{
    [Header("Snake Setup")]
    public GameObject snakePrefab;
    public Transform player;

    [Header("Spawner Settings")]
    public float activationRange = 6f;
    public float spawnDelay = 0.5f;
    public bool spawnOnlyOnce = true;

    private bool hasSpawned = false;
    private GameObject currentSnake;
    private bool isSpawning = false;

    private void Update()
    {
        if (player == null || snakePrefab == null)
            return;

        if (isSpawning)
            return;

        if (spawnOnlyOnce && hasSpawned)
            return;

        if (currentSnake != null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= activationRange)
        {
            StartCoroutine(SpawnSnake());
        }
    }

    private IEnumerator SpawnSnake()
    {
        isSpawning = true;

        yield return new WaitForSeconds(spawnDelay);

        currentSnake = Instantiate(
            snakePrefab,
            transform.position,
            Quaternion.identity
        );

        hasSpawned = true;
        isSpawning = false;

        Debug.Log("Snake spawned!");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            transform.position,
            activationRange
        );
    }
}
