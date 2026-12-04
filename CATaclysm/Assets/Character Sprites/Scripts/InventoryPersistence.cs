
using UnityEngine;

public class InventoryPersistence : MonoBehaviour
{
    // Saved inventory data survives scene changes.
    private class InventorySaveData
    {
        public int tntCount;
        public int bandageCount;
        public int antidoteCount;

        public int backpackCount;

        public string[] itemTypes;
        public int[] itemCounts;
    }

    private static InventorySaveData savedData;

    private PlayerItemInventory playerItems;
    private InventoryManager inventoryManager;
    private InventoryExpansion expansion;

    private bool initialized = false;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSavedData()
    {
        savedData = null;
    }

    private void Awake()
    {
        playerItems =
            GetComponent<PlayerItemInventory>();

        inventoryManager =
            GetComponentInChildren<InventoryManager>(true);

        expansion =
            GetComponentInChildren<InventoryExpansion>(true);
    }

    private void Start()
    {
        if (savedData != null)
        {
            RestoreInventory();
        }

        initialized = true;
    }

    private void OnDisable()
    {
        // Save when the player is unloaded
        // during a scene transition.
        if (initialized)
        {
            SaveInventory();
        }
    }

    private void SaveInventory()
    {
        if (playerItems == null ||
            inventoryManager == null ||
            expansion == null)
        {
            Debug.LogWarning(
                "InventoryPersistence: Missing references!"
            );
            return;
        }

        InventorySaveData data =
            new InventorySaveData();

        // Save consumable totals.
        data.tntCount = playerItems.tntCount;
        data.bandageCount = playerItems.bandageCount;
        data.antidoteCount = playerItems.antidoteCount;

        // Save unlocked backpack slots.
        data.backpackCount =
            expansion.backpacksCollected;

        // Save every slot's item and stack count.
        int totalSlots =
            inventoryManager.GetTotalSlotCount();

        data.itemTypes = new string[totalSlots];
        data.itemCounts = new int[totalSlots];

        for (int i = 0; i < totalSlots; i++)
        {
            data.itemTypes[i] =
                inventoryManager.GetSelectedItemType(i);

            data.itemCounts[i] =
                inventoryManager.GetSlotStackCount(i);
        }

        savedData = data;

        Debug.Log(
            "Inventory saved! Slots: " +
            totalSlots +
            " | TNT: " + data.tntCount +
            " | Bandages: " + data.bandageCount +
            " | Antidotes: " + data.antidoteCount
        );
    }

    private void RestoreInventory()
    {
        if (playerItems == null ||
            inventoryManager == null ||
            expansion == null)
        {
            Debug.LogWarning(
                "InventoryPersistence: Cannot restore inventory!"
            );
            return;
        }

        // Rebuild backpack slots FIRST.
        int neededBackpacks =
            savedData.backpackCount -
            expansion.backpacksCollected;

        for (int i = 0; i < neededBackpacks; i++)
        {
            expansion.AddBackpackSlot();
        }

        // Restore the exact item arrangement.
        int availableSlots =
            inventoryManager.GetTotalSlotCount();

        int slotsToRestore = Mathf.Min(
            availableSlots,
            savedData.itemTypes.Length
        );

        for (int i = 1; i < slotsToRestore; i++)
        {
            inventoryManager.RestoreSlotState(
                i,
                savedData.itemTypes[i],
                savedData.itemCounts[i]
            );
        }

        // Restore the player's consumable totals.
        playerItems.tntCount =
            savedData.tntCount;

        playerItems.bandageCount =
            savedData.bandageCount;

        playerItems.antidoteCount =
            savedData.antidoteCount;

        if (expansion.inventorySelector != null)
        {
            expansion.inventorySelector.RefreshSelection();
        }

        Debug.Log(
            "Inventory restored successfully! " +
            "Total slots: " + availableSlots
        );
    }
}
