
using UnityEngine;

public class OpeningRoomExit : MonoBehaviour
{
    [Header("Destination")]
    public string destinationScene = "Level1";

    [Header("Interaction")]
    public Transform player;
    public float interactionRange = 1.5f;

    [Header("Scene Transition")]
    public LevelTransition levelTransition;

    private bool isTransitioning = false;

    private void Update()
    {
        if (isTransitioning || player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > interactionRange)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            EnterCave();
        }
    }

    private void EnterCave()
    {
        if (isTransitioning)
            return;

        if (levelTransition == null)
        {
            Debug.LogWarning(
                "OpeningRoomExit: LevelTransition is missing!"
            );
            return;
        }

        isTransitioning = true;

        levelTransition.BeginTransition(destinationScene);
    }

    // Optional methods for the existing
    // PickupPromptDetector interaction system.
    public bool CanInteract(Transform interactingPlayer)
    {
        return !isTransitioning &&
               interactingPlayer != null &&
               Vector2.Distance(
                   transform.position,
                   interactingPlayer.position
               ) <= interactionRange;
    }

    public void Interact()
    {
        EnterCave();
    }

    public void Interact(Transform interactingPlayer)
    {
        if (CanInteract(interactingPlayer))
        {
            EnterCave();
        }
    }
}
