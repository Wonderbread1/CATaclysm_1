
using UnityEngine;

public class EnemyEXPDrop : MonoBehaviour
{
    //NEW: Enemy EXP Drop Settings
    [Header("Enemy EXP Drops")]
    public GameObject expPrefab;

    //NEW: Number Of Orbs Dropped
    public int dropCount = 1;

    //NEW: Drop Scatter Distance
    public float scatterRadius = 0.35f;

    //NEW: Prevent Duplicate Drops
    private bool hasDropped = false;

    //NEW: Spawn EXP When Enemy Dies
    public void DropEXP()
    {
        if (hasDropped)
            return;

        if (expPrefab == null)
        {
            Debug.LogWarning(
                "EnemyEXPDrop: No EXP prefab assigned!"
            );
            return;
        }

        hasDropped = true;

        //NEW: Create EXP Orbs
        for (int i = 0; i < dropCount; i++)
        {
            Vector2 offset =
                Random.insideUnitCircle * scatterRadius;

            Vector3 dropPosition =
                transform.position +
                new Vector3(offset.x, offset.y, 0f);

            Instantiate(
                expPrefab,
                dropPosition,
                Quaternion.identity
            );
        }

        Debug.Log(
            gameObject.name +
            " dropped " + dropCount +
            " EXP orbs!"
        );
    }
}
