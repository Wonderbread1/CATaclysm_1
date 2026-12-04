
using UnityEngine;

public class ThreeKeyDoor : MonoBehaviour
{
    public enum UnlockMode
    {
        Keys,
        Levers
    }

    [Header("Door References")]
    public Animator doorAnimator;
    public LevelTransition levelTransition;

    [Header("Unlock Settings")]
    public UnlockMode unlockMode = UnlockMode.Keys;

    [Header("Door Progress")]
    [Range(0, 3)]
    public int insertedKeys = 0;

    private bool doorOpened = false;
    private bool allLeversOn = false;

    public bool CanInteract(int playerKeys)
    {
        if (doorOpened)
            return false;

        // LEVEL 5: Lever puzzle.
        if (unlockMode == UnlockMode.Levers)
        {
            return allLeversOn;
        }

        // LEVEL 2: Original key puzzle.
        if (insertedKeys >= 3)
            return true;

        return playerKeys > 0;
    }

    public bool Interact(int playerKeys)
    {
        if (!CanInteract(playerKeys))
            return false;

        if (doorAnimator == null)
        {
            Debug.LogWarning(
                "Three-key door Animator is missing!"
            );
            return false;
        }

        // LEVEL 5: Open after all levers activate.
        if (unlockMode == UnlockMode.Levers)
        {
            OpenDoor();

            // No physical key was consumed.
            return false;
        }

        // LEVEL 2: Preserve original key insertion.
        if (insertedKeys < 3)
        {
            insertedKeys++;

            doorAnimator.SetTrigger(
                "InsertKey" + insertedKeys
            );

            Debug.Log(
                "Key inserted: " + insertedKeys + "/3"
            );

            return true;
        }

        OpenDoor();

        return false;
    }

    // Called by LeverPuzzleManager.
    public void UpdateLeverProgress(
        int activatedCount,
        bool puzzleSolved)
    {
        if (unlockMode != UnlockMode.Levers)
            return;

        if (doorOpened)
            return;

        allLeversOn = puzzleSolved;

        activatedCount = Mathf.Clamp(
            activatedCount, 0, 3
        );

        // Play the next insertion animation
        // when the number of activated levers grows.
        if (activatedCount > insertedKeys)
        {
            insertedKeys = activatedCount;

            if (doorAnimator != null)
            {
                doorAnimator.SetTrigger(
                    "InsertKey" + insertedKeys
                );
            }

            Debug.Log(
                "Lever door progress: " +
                insertedKeys + "/3"
            );
        }

        if (allLeversOn)
        {
            Debug.Log(
                "All three levers ON! Door ready!"
            );
        }
    }

    private void OpenDoor()
    {
        if (doorOpened)
            return;

        doorOpened = true;

        doorAnimator.SetTrigger("Open");

        Debug.Log("Three-key door opened!");

        if (levelTransition != null)
        {
            levelTransition.BeginTransition();
        }
    }
}
