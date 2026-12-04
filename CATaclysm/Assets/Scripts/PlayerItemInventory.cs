
using UnityEngine;

public class PlayerItemInventory : MonoBehaviour
{
    [Header("Consumable Inventory")]
    public int tntCount = 0;
    public int bandageCount = 0;

    //NEW: Antidote Inventory
    public int antidoteCount = 0;

    [Header("Maximum Carrying Capacity")]
    public int maxTNT = 2;
    public int maxBandages = 3;

    //NEW: Antidote Stack Limit
    //InventoryManager handles the per-slot limit.
    public int maxAntidotesPerSlot = 2;

    [Header("Bandage Healing")]
    public float bandageHealAmount = 2f;

    private Health playerHealth;

    public InventoryManager inventoryManager;
    public InventorySelector inventorySelector;

    //NEW: Backpack Inventory Expansion
    public InventoryExpansion inventoryExpansion;

    //Drop Items
    public GameObject dynamitePrefab;
    public GameObject bandagePrefab;
    public Transform dropPoint;

    //NEW: Antidote Drop Prefab
    public GameObject antidotePrefab;

    void Awake()
    {
        playerHealth = GetComponent<Health>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UseBandage();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            DropCurrentSelectedItem();
        }
    }

    public bool CollectTNT()
    {
        //NEW: Check Available Inventory Space
        if (inventoryManager == null ||
            !inventoryManager.TryPickUpItem("Dynamite"))
        {
            Debug.Log("Cannot collect TNT. Inventory full!");
            return false;
        }

        tntCount++;

        Debug.Log("TNT collected! Total: " + tntCount);

        return true;
    }

    public bool CollectBandage()
    {
        //NEW: Only Collect If Inventory Has Room
        if (inventoryManager != null &&
            inventoryManager.TryPickUpItem("Bandage"))
        {
            bandageCount++;

            Debug.Log(
                "Bandage collected! Total: " + bandageCount
            );

            return true;
        }

        Debug.Log("Cannot collect Bandage. Inventory full!");
        return false;
    }

    //NEW: Collect Antidote
    //Antidotes stack up to 2 per slot in InventoryManager.
    public bool CollectAntidote()
    {
        if (inventoryManager != null &&
            inventoryManager.TryPickUpItem("Antidote"))
        {
            antidoteCount++;

            Debug.Log(
                "Antidote collected! Total: " + antidoteCount
            );

            return true;
        }

        Debug.Log("Cannot collect Antidote. Inventory full!");
        return false;
    }

    //NEW: Collect Backpack
    //Backpacks immediately create another inventory slot.
    //They do not occupy an existing inventory slot.
    public bool CollectBackpack()
    {
        if (inventoryExpansion == null)
        {
            Debug.LogWarning(
                "InventoryExpansion reference missing!"
            );

            return false;
        }

        //Only allow collection if the expansion
        //has the references needed to create a slot.
        if (inventoryExpansion.inventoryContainer == null ||
            inventoryExpansion.inventoryBoxPrefab == null ||
            inventoryExpansion.inventoryManager == null)
        {
            Debug.LogWarning(
                "InventoryExpansion is not configured!"
            );

            return false;
        }

        inventoryExpansion.AddBackpackSlot();

        Debug.Log("Backpack collected! Inventory expanded!");

        return true;
    }

    public bool UseTNT()
    {
        if (inventorySelector != null &&
            inventoryManager != null)
        {
            string currentItem =
                inventoryManager.GetSelectedItemType(
                    inventorySelector.selectedIndex
                );

            if (currentItem != "Dynamite")
            {
                Debug.Log("Cannot use dynamite");
                return false;
            }
        }

        if (tntCount <= 0)
            return false;

        tntCount--;

        if (inventoryManager != null)
        {
            inventoryManager.UseTNT();
        }

        return true;
    }

    public bool UseBandage()
    {
        if (inventorySelector != null &&
            inventoryManager != null)
        {
            string currentItem =
                inventoryManager.GetSelectedItemType(
                    inventorySelector.selectedIndex
                );

            if (currentItem != "Bandage")
            {
                Debug.Log("Cannot use bandage");
                return false;
            }
        }

        if (bandageCount <= 0)
        {
            Debug.Log("No bandages available!");
            return false;
        }

        if (playerHealth == null)
        {
            Debug.LogWarning(
                "Player Health component not found!"
            );

            return false;
        }

        if (playerHealth.curr_Health <= 0 ||
            playerHealth.curr_Health >= playerHealth.maxHealth)
        {
            Debug.Log(
                "Cannot use bandage at full health or after death!"
            );

            return false;
        }

        playerHealth.Heal(bandageHealAmount);
        bandageCount--;

        if (bandageCount <= 0)
        {
            if (inventoryManager != null)
                inventoryManager.RemoveItem("Bandage");
        }

        Debug.Log(
            "Bandage used! Remaining: " + bandageCount
        );

        return true;
    }

    void DropCurrentSelectedItem()
    {
        if (inventorySelector == null ||
            inventoryManager == null)
            return;

        int currentIndex =
            inventorySelector.selectedIndex;

        string selectedItem =
            inventoryManager.GetSelectedItemType(currentIndex);

        if (selectedItem == "Empty" ||
            selectedItem == "Sword")
            return;

        Vector3 drop_pos =
            transform.position + transform.forward * 1.5f;

        if (dropPoint != null)
        {
            drop_pos = dropPoint.position;
        }

        GameObject prefabToDrop = null;

        if (selectedItem == "Dynamite")
        {
            prefabToDrop = dynamitePrefab;
        }
        else if (selectedItem == "Bandage")
        {
            prefabToDrop = bandagePrefab;
        }

        //NEW: Allow Antidotes To Be Dropped
        else if (selectedItem == "Antidote")
        {
            prefabToDrop = antidotePrefab;
        }

        //NEW: Do Not Remove An Item If No Prefab Exists
        if (prefabToDrop == null)
        {
            Debug.LogWarning(
                "No drop prefab assigned for " + selectedItem
            );

            return;
        }

        GameObject droppedItem = Instantiate(
            prefabToDrop,
            drop_pos,
            Quaternion.identity
        );

        ItemPopOut popOut =
            droppedItem.GetComponent<ItemPopOut>();

        if (popOut != null)
        {
            popOut.enabled = false;
        }

        if (selectedItem == "Dynamite")
        {
            tntCount = Mathf.Max(0, tntCount - 1);
        }
        else if (selectedItem == "Bandage")
        {
            bandageCount =
                Mathf.Max(0, bandageCount - 1);
        }

        //NEW: Decrease Antidote Count When Dropped
        else if (selectedItem == "Antidote")
        {
            antidoteCount =
                Mathf.Max(0, antidoteCount - 1);
        }

        inventoryManager.DecreaseSelectedItem(currentIndex);
    }
}
