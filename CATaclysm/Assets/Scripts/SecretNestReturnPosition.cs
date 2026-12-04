
using UnityEngine;
using UnityEngine.SceneManagement;

public class SecretNestReturnPosition : MonoBehaviour
{
    private void Start()
    {
        if (!SecretNestReturnData.hasReturnLocation)
            return;

        string currentScene =
            SceneManager.GetActiveScene().name;

        // Only restore the player when returning
        // to their original level.
        if (currentScene !=
            SecretNestReturnData.returnSceneName)
        {
            return;
        }

        Vector3 savedPosition =
            SecretNestReturnData.returnPosition;

        // Restore the player's position.
        transform.position = savedPosition;

        // Keep Rigidbody2D in sync if present.
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = new Vector2(
                savedPosition.x,
                savedPosition.y
            );
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log(
            "Player returned to saved position: " +
            savedPosition
        );

        SecretNestReturnData.ClearReturnLocation();
    }
}
