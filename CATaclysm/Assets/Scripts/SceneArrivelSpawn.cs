using UnityEngine;

public class SceneArrivalSpawn : MonoBehaviour
{
    [Header("Arrival Marker")]
    [Tooltip("Must match ReturnDoor's Arrival Point Id. Example: Level5_Top")]
    public string arrivalPointId = "Level5_Top";

    [Tooltip("Place this empty Transform near the upper doors in Level5.")]
    public Transform spawnPoint;

    [Header("Player")]
    public Transform player;

    private void Start()
    {
        if (ReturnDoor.pendingArrivalPointId != arrivalPointId)
            return;

        // Consume the request so it cannot affect later transitions.
        ReturnDoor.pendingArrivalPointId = "";

        if (spawnPoint == null || player == null)
        {
            Debug.LogWarning("SceneArrivalSpawn: Assign Player and Spawn Point.");
            return;
        }

        player.position = spawnPoint.position;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = new Vector2(spawnPoint.position.x, spawnPoint.position.y);
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log("Placed player at return spawn: " + arrivalPointId);
    }
}
