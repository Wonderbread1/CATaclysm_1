
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Collider2D))]
public class BatSpawnTrigger : MonoBehaviour
{
    [Header("Bat Caves To Activate")]
    public BatCaveSpawner[] batSpawners;

    [Header("Trigger Settings")]
    [Min(0f)] public float triggerDelay = 0.5f;
    public bool triggerOnlyOnce = true;

    private bool hasTriggered = false;
    private Coroutine activationRoutine;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only activate when the player enters.
        PlayerEXP player =
            other.GetComponentInParent<PlayerEXP>();

        if (player == null)
            return;

        if (triggerOnlyOnce && hasTriggered)
            return;

        if (activationRoutine != null)
            return;

        hasTriggered = true;

        activationRoutine = StartCoroutine(
            ActivateAfterDelay()
        );
    }

    private IEnumerator ActivateAfterDelay()
    {
        yield return new WaitForSeconds(triggerDelay);

        foreach (BatCaveSpawner spawner in batSpawners)
        {
            if (spawner != null)
            {
                spawner.ActivateSpawner();
            }
        }

        activationRoutine = null;

        Debug.Log(
            gameObject.name +
            " activated its bat caves!"
        );
    }
}
