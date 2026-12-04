
using UnityEngine;

public class PickupPromptDetector : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionRange = 0.5f;

    [Header("E Key Prompt")]
    public GameObject interactionPrompt;

    private PlayerKeyInventory keyInventory;
    private PlayerItemInventory itemInventory;

    // NEW: Sword upgrade manager.
    private SwordUpgradeManager swordManager;

    private DoorInteraction nearbyDoor;
    private ThreeKeyDoor nearbyThreeKeyDoor;
    private ReturnDoor nearbyReturnDoor;

    private GameObject nearbyKey;
    private ObjectiveKeyPickup nearbyObjectiveKey;
    private GameObject nearbyConsumable;

    // NEW: Nearby sword pickup.
    private SwordPickup nearbySword;

    public InventoryManager inventoryManager;

    private void Start()
    {
        keyInventory = GetComponent<PlayerKeyInventory>();
        itemInventory = GetComponent<PlayerItemInventory>();
        inventoryManager = GetComponent<InventoryManager>();

        // NEW: Find the sword manager.
        swordManager = GetComponent<SwordUpgradeManager>();
    }

    private void Update()
    {
        bool itemNearby = false;

        nearbyDoor = null;
        nearbyThreeKeyDoor = null;
        nearbyReturnDoor = null;
        nearbyKey = null;
        nearbyObjectiveKey = null;
        nearbyConsumable = null;
        nearbySword = null;

        float closestKeyDistance = interactionRange;
        float closestPickupDistance = interactionRange;

        // Detect items that have a pop-out component.
        ItemPopOut[] items = FindObjectsByType<ItemPopOut>(
            FindObjectsSortMode.None
        );

        foreach (ItemPopOut item in items)
        {
            // EXP orbs collect automatically.
            if (item.GetComponent<EXPPickup>() != null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                item.transform.position
            );

            if (distance > interactionRange)
                continue;

            bool isLevel1Key = item.CompareTag("Level1Key");
            bool isLevel3Key = item.CompareTag("Level3Key");

            if (isLevel1Key || isLevel3Key)
            {
                if (isLevel3Key &&
                    keyInventory != null &&
                    keyInventory.hasLevel3Key)
                {
                    continue;
                }

                if (distance <= closestKeyDistance)
                {
                    closestKeyDistance = distance;
                    nearbyKey = item.gameObject;
                }

                continue;
            }

            // NEW: Detect sword pickups by component.
            SwordPickup swordPickup =
                item.GetComponent<SwordPickup>();

            if (swordPickup != null)
            {
                // Ignore swords that cannot upgrade
                // the player's current weapon.
                if (swordManager == null ||
                    swordPickup.swordTier <=
                    swordManager.GetCurrentSwordTier())
                {
                    continue;
                }

                itemNearby = true;

                if (distance <= closestPickupDistance)
                {
                    closestPickupDistance = distance;

                    nearbySword = swordPickup;
                    nearbyConsumable = null;
                }

                continue;
            }

            // Existing consumable pickup detection.
            bool isConsumable =
                item.CompareTag("TNT") ||
                item.CompareTag("Bandage") ||
                item.CompareTag("Antidote") ||
                item.CompareTag("Backpack");

            if (!isConsumable)
                continue;

            itemNearby = true;

            if (distance <= closestPickupDistance)
            {
                closestPickupDistance = distance;

                nearbyConsumable = item.gameObject;
                nearbySword = null;
            }
        }

        // Detect Level 1 and Level 2 doors.
        DoorInteraction[] doors =
            FindObjectsByType<DoorInteraction>(
                FindObjectsSortMode.None
            );

        float closestDoorDistance = interactionRange;

        foreach (DoorInteraction door in doors)
        {
            float distance = Vector2.Distance(
                transform.position,
                door.transform.position
            );

            if (distance <= closestDoorDistance)
            {
                closestDoorDistance = distance;
                nearbyDoor = door;
            }
        }

        // Detect Level 3's three-key door.
        ThreeKeyDoor[] threeKeyDoors =
            FindObjectsByType<ThreeKeyDoor>(
                FindObjectsSortMode.None
            );

        float closestThreeKeyDoorDistance = interactionRange;

        foreach (ThreeKeyDoor door in threeKeyDoors)
        {
            float distance = Vector2.Distance(
                transform.position,
                door.transform.position
            );

            if (distance <= closestThreeKeyDoorDistance)
            {
                closestThreeKeyDoorDistance = distance;
                nearbyThreeKeyDoor = door;
            }
        }

        // Detect return doors.
        ReturnDoor[] returnDoors =
            FindObjectsByType<ReturnDoor>(
                FindObjectsSortMode.None
            );

        foreach (ReturnDoor door in returnDoors)
        {
            if (door.IsPlayerInRange(transform) &&
                door.CanInteract(keyInventory))
            {
                nearbyReturnDoor = door;
                break;
            }
        }

        // Detect the main objective key.
        ObjectiveKeyPickup[] objectiveKeys =
            FindObjectsByType<ObjectiveKeyPickup>(
                FindObjectsSortMode.None
            );

        float closestObjectiveDistance = interactionRange;

        foreach (ObjectiveKeyPickup key in objectiveKeys)
        {
            float distance = Vector2.Distance(
                transform.position,
                key.transform.position
            );

            if (distance <= closestObjectiveDistance &&
                keyInventory != null &&
                !keyInventory.hasObjectiveKey)
            {
                closestObjectiveDistance = distance;
                nearbyObjectiveKey = key;
            }
        }

        bool hasLevel1Key =
            keyInventory != null &&
            keyInventory.hasLevel1Key;

        bool canUseRegularDoor = false;

        if (nearbyDoor != null)
        {
            LeverDoorMarker leverMarker =
                nearbyDoor.GetComponent<LeverDoorMarker>();

            if (leverMarker != null)
            {
                canUseRegularDoor = leverMarker.IsUnlocked;
            }
            else
            {
                canUseRegularDoor = hasLevel1Key;
            }
        }

        bool canUseThreeKeyDoor =
            nearbyThreeKeyDoor != null &&
            keyInventory != null &&
            nearbyThreeKeyDoor.CanInteract(
                keyInventory.hasLevel3Key ? 1 : 0
            );

        bool canUseReturnDoor =
            nearbyReturnDoor != null &&
            nearbyReturnDoor.CanInteract(keyInventory);

        // Show E only for supported interactions.
        bool showPrompt =
            itemNearby ||
            nearbyKey != null ||
            nearbyObjectiveKey != null ||
            canUseRegularDoor ||
            canUseThreeKeyDoor ||
            canUseReturnDoor;

        if (interactionPrompt != null &&
            interactionPrompt.activeSelf != showPrompt)
        {
            interactionPrompt.SetActive(showPrompt);
        }

        // Preserve existing key collection behavior.
        if (!Input.GetKeyDown(KeyCode.E))
        {
            if (nearbyKey != null && keyInventory != null)
            {
                if (nearbyKey.CompareTag("Level1Key"))
                {
                    keyInventory.CollectLevel1Key();
                    Destroy(nearbyKey);
                }
                else if (nearbyKey.CompareTag("Level3Key"))
                {
                    if (keyInventory.CollectLevel3Key())
                    {
                        Destroy(nearbyKey);
                    }
                }
            }
        }
        else if (nearbyObjectiveKey != null &&
                 keyInventory != null)
        {
            keyInventory.CollectObjectiveKey();

            Debug.Log("Main objective key picked up!");

            Destroy(nearbyObjectiveKey.gameObject);
        }

        // NEW: Collect upgraded swords with E.
        else if (nearbySword != null &&
                 swordManager != null)
        {
            bool upgraded = nearbySword.Collect(swordManager);

            if (upgraded)
            {
                Debug.Log(
                    "Sword upgraded to Tier " +
                    swordManager.GetCurrentSwordTier()
                );

                Destroy(nearbySword.gameObject);
            }
        }

        // Existing consumable pickup behavior.
        else if (nearbyConsumable != null &&
                 itemInventory != null)
        {
            bool collected = false;

            if (nearbyConsumable.CompareTag("TNT"))
            {
                collected = itemInventory.CollectTNT();
            }
            else if (nearbyConsumable.CompareTag("Bandage"))
            {
                collected = itemInventory.CollectBandage();
            }
            else if (nearbyConsumable.CompareTag("Antidote"))
            {
                collected = itemInventory.CollectAntidote();
            }
            else if (nearbyConsumable.CompareTag("Backpack"))
            {
                collected = itemInventory.CollectBackpack();
            }

            if (collected)
            {
                Destroy(nearbyConsumable.gameObject);
            }
        }
        else if (canUseThreeKeyDoor)
        {
            bool consumedKey = nearbyThreeKeyDoor.Interact(
                keyInventory.hasLevel3Key ? 1 : 0
            );

            if (consumedKey)
            {
                keyInventory.UseLevel3Key();
            }
        }
        else if (canUseRegularDoor)
        {
            nearbyDoor.Interact(true);
        }
        else if (canUseReturnDoor)
        {
            nearbyReturnDoor.Interact(keyInventory);
        }
    }
}
