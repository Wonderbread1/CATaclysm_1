using UnityEngine;

public class PlayerKeyInventory : MonoBehaviour
{
    [Header("Level 1 Key")]
    public bool hasLevel1Key = false;

    [Header("Level 3 Keys")]
    public bool hasLevel3Key = false;

    [Header("Main Objective Key")]
    public bool hasObjectiveKey = false;

    private PlayerCurseController curseController;

    private void Awake()
    {
        curseController = GetComponent<PlayerCurseController>();

        // Restore the objective key before other components start.
        // GameProgress is the existing legacy flag; GameProgressManager
        // is the central playthrough store.
        GameProgressManager progress = GameProgressManager.EnsureInstance();
        if (progress.TryGetObjectiveKeyState(out bool savedKey))
        {
            hasObjectiveKey = savedKey;
        }
        else if (GameProgress.hasObjectiveKey)
        {
            hasObjectiveKey = true;
            progress.SaveObjectiveKeyState(true);
        }

        GameProgress.hasObjectiveKey = hasObjectiveKey;
    }

    private void Start()
    {
        // Reapply the curse on the new scene's player instance.
        if (hasObjectiveKey)
            ApplyObjectiveCurse();
    }

    public void CollectObjectiveKey()
    {
        if (hasObjectiveKey)
        {
            // Useful when the key was restored and a script invokes
            // CollectObjectiveKey() again; don't lose saved ownership.
            SaveObjectiveKeyState();
            ApplyObjectiveCurse();
            return;
        }

        hasObjectiveKey = true;
        SaveObjectiveKeyState();
        ApplyObjectiveCurse();
        Debug.Log("MAIN OBJECTIVE KEY COLLECTED!");
    }

    // Call this when the player intentionally uses / gives up the key.
    public void ConsumeObjectiveKey()
    {
        if (!hasObjectiveKey)
            return;

        hasObjectiveKey = false;
        SaveObjectiveKeyState();
        Debug.Log("Main objective key used.");

        // If the curse should end here, let the existing curse
        // controller's removal logic handle that separately.
    }

    public void RestoreObjectiveKey(bool owned)
    {
        hasObjectiveKey = owned;
        GameProgress.hasObjectiveKey = owned;

        if (owned)
            ApplyObjectiveCurse();
    }

    private void SaveObjectiveKeyState()
    {
        GameProgress.hasObjectiveKey = hasObjectiveKey;
        GameProgressManager.EnsureInstance()
            .SaveObjectiveKeyState(hasObjectiveKey);
    }

    private void ApplyObjectiveCurse()
    {
        if (curseController == null)
            curseController = GetComponent<PlayerCurseController>();

        if (curseController != null)
            curseController.SetInvertedCurse();
        else
            Debug.LogWarning("PlayerCurseController not found on player!");
    }

    public void CollectLevel1Key()
    {
        if (hasLevel1Key)
            return;

        hasLevel1Key = true;
        Debug.Log("Level 1 key collected!");
    }

    public bool CollectLevel3Key()
    {
        if (hasLevel3Key)
        {
            Debug.Log("Already carrying a Level 3 key!");
            return false;
        }

        hasLevel3Key = true;
        Debug.Log("Level 3 key collected!");
        return true;
    }

    public bool UseLevel3Key()
    {
        if (!hasLevel3Key)
            return false;

        hasLevel3Key = false;
        Debug.Log("Level 3 key inserted into door!");
        return true;
    }
}
