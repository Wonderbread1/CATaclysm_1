
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    //Icons
    public Image box_1;
    public Image box_2;
    public Image box_3;

    //Sprites
    public Sprite sword;
    public Sprite bandage;
    public Sprite dynamite;

    //NEW: Antidote Sprite
    public Sprite antidote;

    //Inventory State
    private string itemBox1 = "Sword";
    private bool hasSword = true;
    private string itemBox2 = "Empty";
    private int bandageCount2 = 0;

    private string itemBox3 = "Empty";
    private int bandageCount3 = 0;

    //NEW: Antidote Stack Counts
    private int antidoteCount2 = 0;
    private int antidoteCount3 = 0;

    //NEW: Stack Limits
    private const int maxBandageStack = 3;
    private const int maxAntidoteStack = 2;

    //NEW: Additional Backpack Slots
    private class ExtraSlot
    {
        public string itemType = "Empty";
        public int count = 0;
        public Image icon;
    }

    private List<ExtraSlot> extraSlots =
        new List<ExtraSlot>();

    void Start()
    {
        UpdateInventoryUI();
    }

    void Update()
    {

    }

    public bool HasAvailableSlot()
    {
        if (itemBox2 == "Empty" || itemBox3 == "Empty")
            return true;

        //NEW: Check Additional Backpack Slots
        foreach (ExtraSlot slot in extraSlots)
        {
            if (slot.itemType == "Empty")
                return true;
        }

        return false;
    }

    //NEW: Check Capacity For A Specific Item
    //Allows stacking even if no empty slots exist.
    public bool HasRoomForItem(string itemType)
    {
        if (itemType != "Bandage" &&
            itemType != "Dynamite" &&
            itemType != "Antidote")
            return false;

        if (itemType == "Bandage")
        {
            if (itemBox2 == "Bandage" &&
                bandageCount2 < maxBandageStack)
                return true;

            if (itemBox3 == "Bandage" &&
                bandageCount3 < maxBandageStack)
                return true;
        }

        if (itemType == "Antidote")
        {
            if (itemBox2 == "Antidote" &&
                antidoteCount2 < maxAntidoteStack)
                return true;

            if (itemBox3 == "Antidote" &&
                antidoteCount3 < maxAntidoteStack)
                return true;
        }

        foreach (ExtraSlot slot in extraSlots)
        {
            if (slot.itemType == itemType &&
                (itemType == "Bandage" ||
                 itemType == "Antidote") &&
                slot.count < GetStackLimit(itemType))
            {
                return true;
            }
        }

        return HasAvailableSlot();
    }

    //NEW: Return The Correct Stack Limit
    private int GetStackLimit(string itemType)
    {
        if (itemType == "Bandage")
            return maxBandageStack;

        if (itemType == "Antidote")
            return maxAntidoteStack;

        return 1;
    }

    public string GetSelectedItemType(int index)
    {
        if (index == 0) return itemBox1;
        if (index == 1) return itemBox2;
        if (index == 2) return itemBox3;

        //NEW: Backpack Slot Selection
        int extraIndex = index - 3;

        if (extraIndex >= 0 &&
            extraIndex < extraSlots.Count)
        {
            return extraSlots[extraIndex].itemType;
        }

        return "Empty";
    }

    public void PickUpItem(string itemType)
    {
        //NEW: Preserve Existing Method Calls
        TryPickUpItem(itemType);
    }

    //NEW: Safe Item Collection
    //Returns false if inventory cannot accept an item.
    public bool TryPickUpItem(string itemType)
    {
        if (!HasRoomForItem(itemType))
        {
            Debug.Log("No room for " + itemType);
            return false;
        }

        //NEW: Stack Existing Items First
        if (itemType == "Bandage" ||
            itemType == "Antidote")
        {
            if (TryStackItem(itemType))
            {
                UpdateInventoryUI();
                return true;
            }
        }

        //Original inventory slots
        if (itemBox2 == "Empty")
        {
            itemBox2 = itemType;
            SetOriginalCount(1, itemType);
        }
        else if (itemBox3 == "Empty")
        {
            itemBox3 = itemType;
            SetOriginalCount(2, itemType);
        }
        else
        {
            //NEW: Use Additional Backpack Slots
            foreach (ExtraSlot slot in extraSlots)
            {
                if (slot.itemType == "Empty")
                {
                    slot.itemType = itemType;
                    slot.count = 1;
                    UpdateInventoryUI();
                    return true;
                }
            }

            return false;
        }

        UpdateInventoryUI();
        return true;
    }

    //NEW: Stack Bandages And Antidotes
    private bool TryStackItem(string itemType)
    {
        int limit = GetStackLimit(itemType);

        if (itemBox2 == itemType)
        {
            if (itemType == "Bandage" &&
                bandageCount2 < limit)
            {
                bandageCount2++;
                return true;
            }

            if (itemType == "Antidote" &&
                antidoteCount2 < limit)
            {
                antidoteCount2++;
                return true;
            }
        }

        if (itemBox3 == itemType)
        {
            if (itemType == "Bandage" &&
                bandageCount3 < limit)
            {
                bandageCount3++;
                return true;
            }

            if (itemType == "Antidote" &&
                antidoteCount3 < limit)
            {
                antidoteCount3++;
                return true;
            }
        }

        foreach (ExtraSlot slot in extraSlots)
        {
            if (slot.itemType == itemType &&
                slot.count < limit)
            {
                slot.count++;
                return true;
            }
        }

        return false;
    }

    //NEW: Initialize Original Slot Counts
    private void SetOriginalCount(
        int index, string itemType)
    {
        if (index == 1)
        {
            bandageCount2 =
                itemType == "Bandage" ? 1 : 0;

            antidoteCount2 =
                itemType == "Antidote" ? 1 : 0;
        }
        else if (index == 2)
        {
            bandageCount3 =
                itemType == "Bandage" ? 1 : 0;

            antidoteCount3 =
                itemType == "Antidote" ? 1 : 0;
        }
    }

    //NEW: Register A Backpack Inventory Slot
    public void RegisterExtraSlot(RectTransform newBox)
    {
        if (newBox == null) return;

        GameObject iconObject = new GameObject(
            "Item_Icon",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        iconObject.transform.SetParent(newBox, false);

        RectTransform iconRect =
            iconObject.GetComponent<RectTransform>();

        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.anchoredPosition3D = Vector3.zero;
        iconRect.sizeDelta = new Vector2(5f, 5f);
        iconRect.localScale =
            new Vector3(0.78f, 0.78f, 0.78f);

        Image icon = iconObject.GetComponent<Image>();
        icon.raycastTarget = false;
        icon.preserveAspect = true;
        icon.enabled = false;

        ExtraSlot slot = new ExtraSlot();
        slot.icon = icon;

        extraSlots.Add(slot);

        UpdateInventoryUI();

        Debug.Log(
            "New inventory slot registered! Total: " +
            (3 + extraSlots.Count)
        );
    }

    void UpdateInventoryUI()
    {
        //Box 1: Sword
        if (hasSword && box_1 != null)
        {
            box_1.gameObject.SetActive(true);
            box_1.sprite = sword;
        }

        //Box 2
        if (box_2 != null)
        {
            UpdateOriginalIcon(box_2, itemBox2);
        }

        //Box 3
        if (box_3 != null)
        {
            UpdateOriginalIcon(box_3, itemBox3);
        }

        //NEW: Backpack Slot Icons
        foreach (ExtraSlot slot in extraSlots)
        {
            if (slot.icon == null) continue;

            Sprite itemSprite =
                GetItemSprite(slot.itemType);

            slot.icon.sprite = itemSprite;
            slot.icon.enabled = itemSprite != null;
        }
    }

    //NEW: Retrieve Sprite By Item Type
    private Sprite GetItemSprite(string itemType)
    {
        if (itemType == "Bandage")
            return bandage;

        if (itemType == "Dynamite")
            return dynamite;

        if (itemType == "Antidote")
            return antidote;

        return null;
    }

    //NEW: Update Existing Inventory Icons
    private void UpdateOriginalIcon(
        Image icon, string itemType)
    {
        Sprite itemSprite = GetItemSprite(itemType);

        if (itemSprite != null)
        {
            icon.gameObject.SetActive(true);
            icon.sprite = itemSprite;
        }
        else
        {
            icon.gameObject.SetActive(false);
        }
    }

    public void RemoveItem(string itemType)
    {
        //Box 2
        if (itemBox2 == itemType)
        {
            itemBox2 = "Empty";
            bandageCount2 = 0;
            antidoteCount2 = 0;
        }
        else if (itemBox3 == itemType)
        {
            itemBox3 = "Empty";
            bandageCount3 = 0;
            antidoteCount3 = 0;
        }
        else
        {
            //NEW: Remove From Backpack Slots
            foreach (ExtraSlot slot in extraSlots)
            {
                if (slot.itemType == itemType)
                {
                    slot.itemType = "Empty";
                    slot.count = 0;
                    break;
                }
            }
        }

        UpdateInventoryUI();
    }

    public void DecreaseSelectedItem(int index)
    {
        if (index == 1)
        {
            if (itemBox2 == "Bandage")
            {
                bandageCount2--;

                if (bandageCount2 <= 0)
                {
                    itemBox2 = "Empty";
                    bandageCount2 = 0;
                }
            }
            else if (itemBox2 == "Dynamite")
            {
                itemBox2 = "Empty";
            }
            else if (itemBox2 == "Antidote")
            {
                //NEW: Decrease Antidote Stack
                antidoteCount2--;

                if (antidoteCount2 <= 0)
                {
                    itemBox2 = "Empty";
                    antidoteCount2 = 0;
                }
            }
        }
        else if (index == 2)
        {
            if (itemBox3 == "Bandage")
            {
                bandageCount3--;

                if (bandageCount3 <= 0)
                {
                    itemBox3 = "Empty";
                    bandageCount3 = 0;
                }
            }
            else if (itemBox3 == "Dynamite")
            {
                itemBox3 = "Empty";
            }
            else if (itemBox3 == "Antidote")
            {
                //NEW: Decrease Antidote Stack
                antidoteCount3--;

                if (antidoteCount3 <= 0)
                {
                    itemBox3 = "Empty";
                    antidoteCount3 = 0;
                }
            }
        }

        //NEW: Decrease Items In Backpack Slots
        else if (index >= 3)
        {
            int extraIndex = index - 3;

            if (extraIndex >= 0 &&
                extraIndex < extraSlots.Count)
            {
                ExtraSlot slot = extraSlots[extraIndex];

                if (slot.itemType != "Empty")
                {
                    slot.count--;

                    if (slot.count <= 0)
                    {
                        slot.itemType = "Empty";
                        slot.count = 0;
                    }
                }
            }
        }

        UpdateInventoryUI();
    }

    public void ClearSlot(int index)
    {
        if (index == 1)
        {
            itemBox2 = "Empty";
            bandageCount2 = 0;
            antidoteCount2 = 0;
        }
        else if (index == 2)
        {
            itemBox3 = "Empty";
            bandageCount3 = 0;
            antidoteCount3 = 0;
        }

        //NEW: Clear Backpack Slot
        else if (index >= 3)
        {
            int extraIndex = index - 3;

            if (extraIndex >= 0 &&
                extraIndex < extraSlots.Count)
            {
                extraSlots[extraIndex].itemType = "Empty";
                extraSlots[extraIndex].count = 0;
            }
        }

        UpdateInventoryUI();
    }

    public bool UseTNT()
    {
        if (itemBox3 == "Dynamite")
        {
            itemBox3 = "Empty";
            UpdateInventoryUI();
            return true;
        }
        else if (itemBox2 == "Dynamite")
        {
            itemBox2 = "Empty";
            UpdateInventoryUI();
            return true;
        }

        //NEW: Use TNT From Backpack Slots
        foreach (ExtraSlot slot in extraSlots)
        {
            if (slot.itemType == "Dynamite")
            {
                slot.itemType = "Empty";
                slot.count = 0;
                UpdateInventoryUI();
                return true;
            }
        }

        return false;
    }

    // PERSISTENCE: Number of original and backpack slots.
    public int GetTotalSlotCount()
    {
        return 3 + extraSlots.Count;
    }

    // PERSISTENCE: Amount in a particular inventory slot.
    public int GetSlotStackCount(int index)
    {
        if (index == 0) return hasSword ? 1 : 0;

        if (index == 1)
        {
            if (itemBox2 == "Bandage") return bandageCount2;
            if (itemBox2 == "Antidote") return antidoteCount2;
            return itemBox2 == "Empty" ? 0 : 1;
        }

        if (index == 2)
        {
            if (itemBox3 == "Bandage") return bandageCount3;
            if (itemBox3 == "Antidote") return antidoteCount3;
            return itemBox3 == "Empty" ? 0 : 1;
        }

        int extraIndex = index - 3;
        if (extraIndex >= 0 && extraIndex < extraSlots.Count)
            return extraSlots[extraIndex].count;

        return 0;
    }

    // PERSISTENCE: Restore the exact contents of a slot.
    public void RestoreSlotState(int index, string itemType, int count)
    {
        if (index == 0) return;

        if (string.IsNullOrEmpty(itemType) || itemType == "Empty" || count <= 0)
        {
            itemType = "Empty";
            count = 0;
        }

        if (index == 1)
        {
            itemBox2 = itemType;
            bandageCount2 = itemType == "Bandage" ? count : 0;
            antidoteCount2 = itemType == "Antidote" ? count : 0;
        }
        else if (index == 2)
        {
            itemBox3 = itemType;
            bandageCount3 = itemType == "Bandage" ? count : 0;
            antidoteCount3 = itemType == "Antidote" ? count : 0;
        }
        else if (index >= 3)
        {
            int extraIndex = index - 3;
            if (extraIndex >= 0 && extraIndex < extraSlots.Count)
            {
                extraSlots[extraIndex].itemType = itemType;
                extraSlots[extraIndex].count = count;
            }
        }

        UpdateInventoryUI();
    }
}
