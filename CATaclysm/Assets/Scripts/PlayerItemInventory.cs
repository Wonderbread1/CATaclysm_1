
using UnityEngine;

public class PlayerItemInventory : MonoBehaviour
{
    [Header("Consumable Inventory")]
    public int tntCount = 0;
    public int bandageCount = 0;
    public int antidoteCount = 0;

    [Header("Maximum Carrying Capacity")]
    public int maxTNT = 2;
    public int maxBandages = 3;
    public int maxAntidotesPerSlot = 2;

    [Header("Bandage Healing")]
    public float bandageHealAmount = 2f;

    private Health playerHealth;

    public InventoryManager inventoryManager;
    public InventorySelector inventorySelector;

    [Header("Backpack Expansion")]
    public InventoryExpansion inventoryExpansion;

    [Header("Drop Items")]
    public GameObject dynamitePrefab;
    public GameObject bandagePrefab;
    public Transform dropPoint;
    public GameObject antidotePrefab;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (inventoryManager != null &&
                inventorySelector != null)
            {
                string selectedItem =
                    inventoryManager.GetSelectedItemType(
                        inventorySelector.selectedIndex
                    );

                if (selectedItem == "Bandage")
                {
                    UseBandage();
                }
                else if (selectedItem == "Antidote")
                {
                    UseAntidote();
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            DropCurrentSelectedItem();
        }
    }


    public bool CollectTNT()
    {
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

    public bool CollectBackpack()
    {
        if (inventoryExpansion == null)
        {
            Debug.LogWarning(
                "InventoryExpansion reference missing!"
            );

            return false;
        }

        if (!inventoryExpansion.CanAddBackpackSlot())
        {
            Debug.Log(
                "Cannot collect backpack. Maximum slots reached!"
            );

            return false;
        }

        bool collected =
            inventoryExpansion.TryAddBackpackSlot();

        if (collected)
        {
            Debug.Log(
                "Backpack collected! Inventory expanded!"
            );
        }

        return collected;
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

        if (bandageCount <= 0 &&
            inventoryManager != null)
        {
            inventoryManager.RemoveItem("Bandage");
        }

        Debug.Log(
            "Bandage used! Remaining: " + bandageCount
        );

        return true;
    }

    // NEW: Cure snake venom with a selected antidote.
    public bool UseAntidote()
    {
        if (inventoryManager == null ||
            inventorySelector == null)
        {
            return false;
        }

        string currentItem =
            inventoryManager.GetSelectedItemType(
                inventorySelector.selectedIndex
            );

        if (currentItem != "Antidote")
        {
            return false;
        }

        if (antidoteCount <= 0)
        {
            Debug.Log("No antidotes available!");
            return false;
        }

        if (playerHealth == null)
        {
            playerHealth = GetComponent<Health>();
        }

        if (playerHealth == null)
        {
            Debug.LogWarning(
                "Player Health component not found!"
            );

            return false;
        }

        // Prevent wasting antidotes while healthy.
        if (!playerHealth.isPoisoned)
        {
            Debug.Log("Cannot use antidote: not poisoned!");
            return false;
        }

        // Gracie's Health.cs uses this exact spelling.
        playerHealth.CurePosion();

        antidoteCount--;

        if (antidoteCount <= 0)
        {
            inventoryManager.RemoveItem("Antidote");
        }

        Debug.Log(
            "Antidote used! Remaining: " + antidoteCount
        );

        return true;
    }

    private void DropCurrentSelectedItem()
    {
        if (inventorySelector == null ||
            inventoryManager == null)
        {
            return;
        }

        int currentIndex =
            inventorySelector.selectedIndex;

        string selectedItem =
            inventoryManager.GetSelectedItemType(currentIndex);

        if (selectedItem == "Empty" ||
            selectedItem == "Sword")
        {
            return;
        }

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
        else if (selectedItem == "Antidote")
        {
            prefabToDrop = antidotePrefab;
        }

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
        else if (selectedItem == "Antidote")
        {
            antidoteCount =
                Mathf.Max(0, antidoteCount - 1);
        }

        inventoryManager.DecreaseSelectedItem(currentIndex);
    }
}
