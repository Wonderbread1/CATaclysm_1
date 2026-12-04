
using UnityEngine;
using System.Collections;

public class SecretNestBatEncounter : MonoBehaviour
{
    [Header("Bat Prefab")]
    public GameObject batPrefab;

    [Header("Bat Spawn Positions")]
    public Transform[] spawnPoints;

    [Header("Encounter Settings")]
    [Min(0f)]
    public float chaseDelay = 1.5f;

    [Header("Encounter Status")]
    [SerializeField] private bool encounterStarted = false;

    private void Start()
    {
        StartCoroutine(StartEncounter());
    }

    private IEnumerator StartEncounter()
    {
        if (encounterStarted)
            yield break;

        encounterStarted = true;

        if (batPrefab == null)
        {
            Debug.LogWarning(
                "Secret Bat Nest: Bat prefab missing!"
            );
            yield break;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning(
                "Secret Bat Nest: No spawn points assigned!"
            );
            yield break;
        }

        // Create bats immediately upon entering the room.
        // Their chasing AI is temporarily disabled.
        BatFollow[] batAI = new BatFollow[spawnPoints.Length];

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null)
                continue;

            GameObject newBat = Instantiate(
                batPrefab,
                spawnPoints[i].position,
                Quaternion.identity
            );

            BatFollow follow = newBat.GetComponent<BatFollow>();

            if (follow != null)
            {
                follow.enabled = false;
                batAI[i] = follow;
            }
            else
            {
                Debug.LogWarning(
                    "Spawned bat is missing BatFollow!"
                );
            }
        }

        Debug.Log(
            "Secret Bat Nest: Bats spawned. " +
            "Chase begins in " + chaseDelay + " seconds."
        );

        // Give the player a moment before the fight.
        yield return new WaitForSeconds(chaseDelay);

        // Activate surviving bats.
        foreach (BatFollow follow in batAI)
        {
            if (follow != null &&
                follow.gameObject.activeInHierarchy)
            {
                follow.enabled = true;
            }
        }

        Debug.Log(
            "Secret Bat Nest: Bat encounter activated!"
        );
    }
}
