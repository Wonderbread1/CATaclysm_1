
using UnityEngine;
using UnityEngine.SceneManagement;

public class SecretNestExit : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionRange = 1f;

    private Transform player;
    private bool isExiting = false;

    private void Start()
    {
        // Find the player using their existing
        // PickupPromptDetector component.
        PickupPromptDetector detector =
            FindFirstObjectByType<PickupPromptDetector>();

        if (detector != null)
        {
            player = detector.transform;
        }
    }

    private void Update()
    {
        if (player == null || isExiting)
            return;

        if (!SecretNestReturnData.hasReturnLocation)
            return;

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        // No E prompt. Press E near the exit.
        if (distance <= interactionRange &&
            Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    public void Interact()
    {
        if (isExiting)
            return;

        if (!SecretNestReturnData.hasReturnLocation)
            return;

        isExiting = true;

        string returnScene =
            SecretNestReturnData.returnSceneName;

        Debug.Log(
            "Leaving Bat Nest. Returning to " +
            returnScene
        );

        SceneManager.LoadScene(returnScene);
    }
}
