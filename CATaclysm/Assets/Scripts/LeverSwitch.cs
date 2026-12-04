
using UnityEngine;

public class LeverSwitch : MonoBehaviour
{
    public enum LeverInteractionMode
    {
        SwordHit,
        PressE
    }

    [Header("Lever Animation")]
    public Animator leverAnimator;

    [Header("Lever State")]
    public bool isOn = false;

    [Header("Lever Interaction Settings")]
    public LeverInteractionMode interactionMode =
        LeverInteractionMode.SwordHit;

    public bool canTurnOff = true;

    [Min(0f)]
    public float interactionRange = 1.5f;

    [Header("Puzzle Manager")]
    public LeverPuzzleManager puzzleManager;

    // Called by the sword hitbox.
    // Used by Level 2 levers.
    public void TakeHit()
    {
        if (interactionMode != LeverInteractionMode.SwordHit)
            return;

        ActivateLever();
    }

    // Called by the player's E-key detector.
    // Used by Level 5 levers.
    public void Interact()
    {
        if (interactionMode != LeverInteractionMode.PressE)
            return;

        ActivateLever();
    }

    // Checks whether the player should
    // be allowed to interact with this lever.
    public bool CanInteract(Transform player)
    {
        if (player == null)
            return false;

        if (interactionMode != LeverInteractionMode.PressE)
            return false;

        // Hide the prompt once a permanent lever is ON.
        if (isOn && !canTurnOff)
            return false;

        float distance = Vector2.Distance(
            player.position,
            transform.position
        );

        return distance <= interactionRange;
    }

    private void ActivateLever()
    {
        // Prevent permanently activated levers
        // from being switched off.
        if (isOn && !canTurnOff)
        {
            return;
        }

        // Toggle the lever.
        isOn = !isOn;

        // Play the existing lever animation.
        if (leverAnimator != null)
        {
            leverAnimator.SetTrigger("Activate");
        }

        // Notify the puzzle manager.
        if (puzzleManager != null)
        {
            puzzleManager.CheckLevers();
        }

        Debug.Log(
            gameObject.name + " is now " +
            (isOn ? "ON" : "OFF")
        );
    }

    // Useful for testing without entering Play Mode.
    [ContextMenu("Test Lever Hit")]
    private void TestLeverHit()
    {
        if (Application.isPlaying)
        {
            ActivateLever();
        }
    }
}
