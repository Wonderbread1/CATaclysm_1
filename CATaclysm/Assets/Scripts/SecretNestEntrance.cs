
using UnityEngine;
using UnityEngine.SceneManagement;

public class SecretNestEntrance : MonoBehaviour
{
    [Header("Unique Cave Identification")]
    public string caveID = "Cave_1";

    [Header("Discovery Settings")]
    [Range(0f, 100f)]
    public float discoveryChance = 50f;

    [Header("Interaction Settings")]
    public float interactionRange = 1f;

    [Header("Fade Transition")]
    public LevelTransition levelTransition;

    private bool transitioning = false;

    public bool CanInteract(Transform player)
    {
        if (player == null || transitioning)
            return false;

        if (levelTransition == null)
            return false;

        if (!SecretNestRegistry.CanInteract(caveID))
            return false;

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        return distance <= interactionRange;
    }

    public void Interact(Transform player)
    {
        if (!CanInteract(player))
            return;

        string destination;

        bool successful = SecretNestRegistry.TryEnter(
            caveID,
            discoveryChance,
            out destination
        );

        if (!successful)
            return;

        transitioning = true;

        SecretNestReturnData.SaveReturnLocation(
            SceneManager.GetActiveScene().name,
            player.position
        );

        Debug.Log(
            "Entering secret Bat Nest: " + destination
        );

        // Fade to black, then load the assigned nest.
        levelTransition.BeginTransition(destination);
    }
}
