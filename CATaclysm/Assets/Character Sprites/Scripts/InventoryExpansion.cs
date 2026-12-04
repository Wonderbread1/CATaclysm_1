
using UnityEngine;
using UnityEngine.UI;

public class InventoryExpansion : MonoBehaviour
{
    [Header("Inventory Expansion")]
    public RectTransform inventoryContainer;
    public GameObject inventoryBoxPrefab;
    public InventorySelector inventorySelector;

    [Header("Inventory Manager")]
    public InventoryManager inventoryManager;

    [Header("Backpack Progress")]
    public int backpacksCollected = 0;

    [Header("Maximum Inventory Capacity")]
    public int maxInventorySlots = 6;

    // Check whether another backpack can be collected.
    public bool CanAddBackpackSlot()
    {
        if (inventoryManager == null)
            return false;

        return inventoryManager.GetTotalSlotCount()
            < maxInventorySlots;
    }

    // Keep this method for existing scripts,
    // including InventoryPersistence.
    public void AddBackpackSlot()
    {
        TryAddBackpackSlot();
    }

    // Add a backpack only if there is space.
    // Returns true when a new slot is created.
    public bool TryAddBackpackSlot()
    {
        if (inventoryContainer == null ||
            inventoryBoxPrefab == null ||
            inventoryManager == null ||
            inventorySelector == null)
        {
            Debug.LogWarning(
                "Inventory Expansion references missing!"
            );

            return false;
        }

        if (!CanAddBackpackSlot())
        {
            Debug.Log(
                "Maximum inventory capacity reached!"
            );

            return false;
        }

        if (inventoryContainer.childCount < 3)
        {
            Debug.LogWarning(
                "Inventory container needs 3 original slots!"
            );

            return false;
        }

        // Create a new inventory slot.
        GameObject newBox = Instantiate(
            inventoryBoxPrefab,
            inventoryContainer,
            false
        );

        newBox.name = "Inven_Box_" +
            inventoryContainer.childCount;

        RectTransform newBoxRect =
            newBox.GetComponent<RectTransform>();

        // Match the existing inventory boxes.
        RectTransform referenceBox =
            inventoryContainer.GetChild(2)
            .GetComponent<RectTransform>();

        if (newBoxRect != null &&
            referenceBox != null)
        {
            newBoxRect.anchorMin = referenceBox.anchorMin;
            newBoxRect.anchorMax = referenceBox.anchorMax;
            newBoxRect.pivot = referenceBox.pivot;
            newBoxRect.sizeDelta = referenceBox.sizeDelta;
            newBoxRect.localScale = referenceBox.localScale;
            newBoxRect.localRotation = Quaternion.identity;

            // Preserve the correct inventory Z position.
            Vector3 position =
                newBoxRect.anchoredPosition3D;

            position.z =
                referenceBox.anchoredPosition3D.z;

            newBoxRect.anchoredPosition3D = position;
        }

        // Register the new inventory slot.
        inventoryManager.RegisterExtraSlot(newBoxRect);

        // Register with the selection system.
        inventorySelector.RegisterNewSlot(newBoxRect);

        // Track backpack upgrades.
        backpacksCollected++;

        // Recenter the inventory layout.
        LayoutRebuilder.ForceRebuildLayoutImmediate(
            inventoryContainer
        );

        Canvas.ForceUpdateCanvases();

        inventorySelector.RefreshSelection();

        Debug.Log(
            "Backpack collected! Total slots: " +
            inventoryManager.GetTotalSlotCount()
        );

        return true;
    }
}
