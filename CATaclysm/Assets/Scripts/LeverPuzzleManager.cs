
using UnityEngine;

public class LeverPuzzleManager : MonoBehaviour
{
    [Header("Puzzle Levers")]
    public LeverSwitch[] levers;

    [Header("Original Lever Door")]
    public DoorInteraction exitDoor;

    [Header("Three-Key Lever Door (Level 5)")]
    public ThreeKeyDoor threeKeyDoor;

    private bool puzzleCompleted = false;

    public void CheckLevers()
    {
        if (levers == null || levers.Length == 0)
            return;

        int activatedCount = 0;

        foreach (LeverSwitch lever in levers)
        {
            if (lever == null)
                return;

            if (lever.isOn)
            {
                activatedCount++;
            }
        }

        bool allLeversOn =
            levers.Length == 3 &&
            activatedCount == 3;

        // NEW: Level 5 three-key door.
        if (threeKeyDoor != null)
        {
            threeKeyDoor.UpdateLeverProgress(
                activatedCount,
                allLeversOn
            );

            return;
        }

        // ORIGINAL: Existing DoorInteraction puzzle.
        if (puzzleCompleted)
            return;

        if (activatedCount != levers.Length)
            return;

        puzzleCompleted = true;

        if (exitDoor != null)
        {
            exitDoor.Interact(true);
        }

        Debug.Log(
            "All levers ON! Exit door unlocked!"
        );
    }
}
