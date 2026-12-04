using UnityEngine;

// Attach to the player root beside PlayerKeyInventory.
public class PlayerKeyPersistence : MonoBehaviour
{
    private PlayerKeyInventory keyInventory;
    private GameProgressManager progress;
    private bool initialized;

    private void Start()
    {
        keyInventory = GetComponent<PlayerKeyInventory>();
        progress = GameProgressManager.EnsureInstance();

        if (keyInventory == null)
        {
            Debug.LogWarning("PlayerKeyPersistence: PlayerKeyInventory missing!");
            enabled = false;
            return;
        }

        if (progress.TryGetLevel1KeyState(out bool savedLevel1Key))
        {
            if (savedLevel1Key && !keyInventory.hasLevel1Key)
                keyInventory.CollectLevel1Key();
            else if (!savedLevel1Key)
                keyInventory.hasLevel1Key = false;
        }

        // Use the single saved value and reapply the curse. The inventory
        // Awake also handles this for scripts that read the key in Start.
        if (progress.TryGetObjectiveKeyState(out bool savedObjectiveKey))
            keyInventory.RestoreObjectiveKey(savedObjectiveKey);
        else if (GameProgress.hasObjectiveKey || keyInventory.hasObjectiveKey)
        {
            keyInventory.RestoreObjectiveKey(true);
            progress.SaveObjectiveKeyState(true);
        }

        initialized = true;
        SaveCurrentKeys();
    }

    private void LateUpdate()
    {
        if (initialized)
            SaveCurrentKeys();
    }

    private void OnDisable()
    {
        if (initialized)
            SaveCurrentKeys();
    }

    private void SaveCurrentKeys()
    {
        if (progress == null || keyInventory == null)
            return;

        progress.SaveLevel1KeyState(keyInventory.hasLevel1Key);
        progress.SaveObjectiveKeyState(keyInventory.hasObjectiveKey);
        GameProgress.hasObjectiveKey = keyInventory.hasObjectiveKey;
    }
}
