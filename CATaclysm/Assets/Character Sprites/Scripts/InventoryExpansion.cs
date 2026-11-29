
using UnityEngine;
using UnityEngine.UI;

public class InventoryExpansion : MonoBehaviour
{
    //NEW: Backpack Inventory Expansion
    [Header("Inventory Expansion")]
    public RectTransform inventoryContainer;
    public GameObject inventoryBoxPrefab;
    public InventorySelector inventorySelector;

    //NEW: Connect New Slots To InventoryManager
    public InventoryManager inventoryManager;

    //NEW: Track Additional Slots
    public int backpacksCollected = 0;

    //NEW: Create A New Inventory Slot
    public void AddBackpackSlot()
    {
        if (inventoryContainer == null ||
            inventoryBoxPrefab == null ||
            inventoryManager == null ||
            inventorySelector == null)
        {
            Debug.LogWarning(
                "Inventory Expansion references missing!"
            );
            return;
        }

        //NEW: Create Inventory Slot
        GameObject newBox = Instantiate(
            inventoryBoxPrefab,
            inventoryContainer,
            false
        );

        newBox.name = "Inven_Box_" +
            inventoryContainer.childCount;

        RectTransform newBoxRect =
            newBox.GetComponent<RectTransform>();

        //NEW: Match Original Inventory Boxes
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

            //NEW: Preserve Original Inventory Z Position
            //This is our fix for the misaligned UI boxes.
            Vector3 position =
                newBoxRect.anchoredPosition3D;

            position.z =
                referenceBox.anchoredPosition3D.z;

            newBoxRect.anchoredPosition3D = position;
        }

        //NEW: Register Slot With InventoryManager
        inventoryManager.RegisterExtraSlot(newBoxRect);

        //NEW: Register Slot With InventorySelector
        inventorySelector.RegisterNewSlot(newBoxRect);

        //NEW: Track Collected Backpacks
        backpacksCollected++;

        //NEW: Refresh Centered Inventory Layout
        LayoutRebuilder.ForceRebuildLayoutImmediate(
            inventoryContainer
        );

        Canvas.ForceUpdateCanvases();

        //NEW: Reposition Selector After Recenter
        inventorySelector.RefreshSelection();

        Debug.Log(
            "Backpack collected! Total slots: " +
            inventoryContainer.childCount
        );
    }

    //TEMPORARY TEST: Press B to simulate Backpack pickup.
    //We'll remove this after final testing.
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            AddBackpackSlot();
        }
    }
}
