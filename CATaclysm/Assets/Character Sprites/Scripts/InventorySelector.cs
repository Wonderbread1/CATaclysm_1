
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventorySelector : MonoBehaviour
{
    public RectTransform[] boxTransform;
    private RectTransform selectorRect;

    public int selectedIndex = 0;

    //NEW: Track All Inventory Slots
    //Includes Gracie's original three slots.
    private List<RectTransform> inventorySlots =
        new List<RectTransform>();

    //NEW: Mouse Wheel Controls
    [Header("Inventory Selection")]
    public bool enableMouseWheel = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectorRect = GetComponent<RectTransform>();

        //NEW: Register Original Inventory Slots
        inventorySlots.Clear();

        foreach (RectTransform box in boxTransform)
        {
            if (box != null)
            {
                inventorySlots.Add(box);
            }
        }

        selectedIndex = 0;
        RefreshSelection();
    }

    // Update is called once per frame
    void Update()
    {
        //NEW: Support Number Keys 1 Through 9
        int numberKeys = Mathf.Min(
            inventorySlots.Count, 9
        );

        for (int i = 0; i < numberKeys; i++)
        {
            KeyCode key =
                (KeyCode)((int)KeyCode.Alpha1 + i);

            if (Input.GetKeyDown(key))
            {
                SelectSlot(i);
                return;
            }
        }

        //NEW: Mouse Wheel Selection
        //Allows selection beyond Slot 9.
        if (enableMouseWheel &&
            inventorySlots.Count > 1)
        {
            float scroll =
                Input.GetAxis("Mouse ScrollWheel");

            if (scroll > 0f)
            {
                SelectSlot(
                    (selectedIndex - 1 +
                    inventorySlots.Count) %
                    inventorySlots.Count
                );
            }
            else if (scroll < 0f)
            {
                SelectSlot(
                    (selectedIndex + 1) %
                    inventorySlots.Count
                );
            }
        }
    }

    //NEW: Select An Inventory Slot
    public void SelectSlot(int index)
    {
        if (index < 0 ||
            index >= inventorySlots.Count)
        {
            return;
        }

        selectedIndex = index;
        RefreshSelection();
    }

    //NEW: Position Selector Over Selected Slot
    //Works even when boxes have different parents.
    public void RefreshSelection()
    {
        if (selectorRect == null)
            selectorRect = GetComponent<RectTransform>();

        if (inventorySlots.Count == 0)
            return;

        if (selectedIndex >= inventorySlots.Count)
            selectedIndex = 0;

        RectTransform target =
            inventorySlots[selectedIndex];

        if (target == null)
            return;

        Vector3 localPosition =
            selectorRect.parent.InverseTransformPoint(
                target.position
            );

        selectorRect.localPosition = localPosition;
    }

    //NEW: Register A Backpack Inventory Slot
    //Called whenever a new slot is created.
    public void RegisterNewSlot(RectTransform newSlot)
    {
        if (newSlot == null)
            return;

        inventorySlots.Add(newSlot);

        //NEW: Update UI Before Moving The Selector
        Canvas.ForceUpdateCanvases();

        RefreshSelection();

        Debug.Log(
            "Inventory selector registered slot: " +
            inventorySlots.Count
        );
    }

    //NEW: Keep Selector Aligned With Recentered Inventory
    void LateUpdate()
    {
        if (inventorySlots.Count > 0)
        {
            RefreshSelection();
        }
    }
}
