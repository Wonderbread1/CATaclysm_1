
using UnityEngine;

public class EnemyEXPDrop : MonoBehaviour
{
    [Header("EXP Orb Prefabs")]
    public GameObject greenEXPPrefab;
    public GameObject goldEXPPrefab;
    public GameObject blueEXPPrefab;

    [Header("Enemy EXP Reward")]
    [Min(0)] public int minEXP = 5;
    [Min(0)] public int maxEXP = 5;

    [Header("Drop Scatter")]
    [Min(0f)] public float scatterRadius = 0.35f;

    private bool hasDropped = false;

    // Spawn EXP when the enemy dies
    public void DropEXP()
    {
        if (hasDropped)
            return;

        if (greenEXPPrefab == null ||
            goldEXPPrefab == null ||
            blueEXPPrefab == null)
        {
            Debug.LogWarning(
                "EnemyEXPDrop: Missing EXP orb prefabs on " +
                gameObject.name
            );
            return;
        }

        hasDropped = true;

        // Roll a random EXP reward
        int minimum = Mathf.Max(0, minEXP);
        int maximum = Mathf.Max(minimum, maxEXP);

        int totalEXP = Random.Range(
            minimum,
            maximum + 1
        );

        int remainingEXP = totalEXP;

        // Blue = 10 EXP
        int blueCount = remainingEXP / 10;
        remainingEXP %= 10;

        // Gold = 5 EXP
        int goldCount = remainingEXP / 5;
        remainingEXP %= 5;

        // Green = 1 EXP
        int greenCount = remainingEXP;

        SpawnOrbs(blueEXPPrefab, blueCount);
        SpawnOrbs(goldEXPPrefab, goldCount);
        SpawnOrbs(greenEXPPrefab, greenCount);

        Debug.Log(
            gameObject.name +
            " dropped " + totalEXP +
            " EXP! (Blue: " + blueCount +
            ", Gold: " + goldCount +
            ", Green: " + greenCount + ")"
        );
    }

    private void SpawnOrbs(GameObject prefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 offset =
                Random.insideUnitCircle * scatterRadius;

            Vector3 dropPosition =
                transform.position +
                new Vector3(offset.x, offset.y, 0f);

            // Create the EXP orb
            GameObject spawnedOrb = Instantiate(
                prefab,
                dropPosition,
                Quaternion.identity
            );

            // NEW: Trigger the barrel-style pop animation
            ItemPopOut popOut =
                spawnedOrb.GetComponent<ItemPopOut>();

            if (popOut != null)
            {
                popOut.PopOut();
            }
        }
    }
}
