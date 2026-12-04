
using UnityEngine;

public class PickupPromptDetector : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionRange = 0.5f;

    [Header("E Key Prompt")]
    public GameObject interactionPrompt;

    private PlayerKeyInventory keyInventory;
    private PlayerItemInventory itemInventory;
    private SwordUpgradeManager swordManager;

    private DoorInteraction nearbyDoor;
    private ThreeKeyDoor nearbyThreeKeyDoor;
    private ReturnDoor nearbyReturnDoor;

    // E-key lever interactions (Level 5).
    private LeverSwitch nearbyLever;
    private MinecartTransition nearbyMinecart;
    private OpeningRoomExit nearbyOpeningExit;

    private GameObject nearbyKey;
    private ObjectiveKeyPickup nearbyObjectiveKey;
    private GameObject nearbyConsumable;
    private SwordPickup nearbySword;

    // NEW: Silent secret cave interaction.
    private SecretNestEntrance nearbySecretNest;

    public InventoryManager inventoryManager;

    private void Start()
    {
        keyInventory = GetComponent<PlayerKeyInventory>();
        itemInventory = GetComponent<PlayerItemInventory>();
        swordManager = GetComponent<SwordUpgradeManager>();

        inventoryManager =
            GetComponentInChildren<InventoryManager>(true);
    }

    private void Update()
    {
        bool itemNearby = false;

        nearbyDoor = null;
        nearbyThreeKeyDoor = null;
        nearbyReturnDoor = null;
        nearbyLever = null;
        nearbyMinecart = null;
        nearbyOpeningExit = null;
        nearbyKey = null;
        nearbyObjectiveKey = null;
        nearbyConsumable = null;
        nearbySword = null;
        nearbySecretNest = null;

        float closestKeyDistance = interactionRange;
        float closestPickupDistance = interactionRange;

        // Detect existing item pickups.
        ItemPopOut[] items = FindObjectsByType<ItemPopOut>(
            FindObjectsSortMode.None
        );

        foreach (ItemPopOut item in items)
        {
            if (item.GetComponent<EXPPickup>() != null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                item.transform.position
            );

            if (distance > interactionRange)
                continue;

            bool isLevel1Key =
                item.CompareTag("Level1Key");

            bool isLevel3Key =
                item.CompareTag("Level3Key");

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

            // Detect upgraded sword pickups.
            SwordPickup swordPickup =
                item.GetComponent<SwordPickup>();

            if (swordPickup != null)
            {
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

        // Regular doors.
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

        // Three-key doors.
        ThreeKeyDoor[] threeKeyDoors =
            FindObjectsByType<ThreeKeyDoor>(
                FindObjectsSortMode.None
            );

        float closestThreeKeyDoorDistance =
            interactionRange;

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

        // Return doors.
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

        // Objective keys.
        ObjectiveKeyPickup[] objectiveKeys =
            FindObjectsByType<ObjectiveKeyPickup>(
                FindObjectsSortMode.None
            );

        float closestObjectiveDistance =
            interactionRange;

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

        // Find E-interactable levers. Sword-hit levers are ignored.
        LeverSwitch[] levers = FindObjectsByType<LeverSwitch>(
            FindObjectsSortMode.None
        );

        float closestLeverDistance = float.MaxValue;

        foreach (LeverSwitch lever in levers)
        {
            if (!lever.CanInteract(transform))
                continue;

            float distance = Vector2.Distance(
                transform.position,
                lever.transform.position
            );

            if (distance < closestLeverDistance)
            {
                closestLeverDistance = distance;
                nearbyLever = lever;
            }
        }

        // Minecarts use this SAME E prompt as doors, levers and pickups.
        MinecartTransition[] minecarts = FindObjectsByType<MinecartTransition>(
            FindObjectsSortMode.None);
        float closestCartDistance = float.MaxValue;
        foreach (MinecartTransition cart in minecarts)
        {
            if (!cart.CanInteract(transform)) continue;
            float distance = Vector2.Distance(transform.position, cart.transform.position);
            if (distance < closestCartDistance)
            {
                closestCartDistance = distance;
                nearbyMinecart = cart;
            }
        }

        // Opening room cave entrance uses the same E prompt as other doors.
        OpeningRoomExit[] openingExits = FindObjectsByType<OpeningRoomExit>(
            FindObjectsSortMode.None);

        float closestOpeningExitDistance = float.MaxValue;
        foreach (OpeningRoomExit exit in openingExits)
        {
            if (!exit.CanInteract(transform))
                continue;

            float distance = Vector2.Distance(
                transform.position, exit.transform.position);

            if (distance < closestOpeningExitDistance)
            {
                closestOpeningExitDistance = distance;
                nearbyOpeningExit = exit;
            }
        }

        // NEW: Find nearby secret bat caves.
        // These NEVER affect the E prompt.
        SecretNestEntrance[] secretNests =
            FindObjectsByType<SecretNestEntrance>(
                FindObjectsSortMode.None
            );

        float closestNestDistance =
            float.MaxValue;

        foreach (SecretNestEntrance nest in secretNests)
        {
            if (!nest.CanInteract(transform))
                continue;

            float distance = Vector2.Distance(
                transform.position,
                nest.transform.position
            );

            if (distance < closestNestDistance)
            {
                closestNestDistance = distance;
                nearbySecretNest = nest;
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
                canUseRegularDoor =
                    leverMarker.IsUnlocked;
            }
            else
            {
                canUseRegularDoor = hasLevel1Key;
            }
        }

        // Lever-mode doors can be used without requiring a key inventory.
        int availableLevel3Keys =
            keyInventory != null && keyInventory.hasLevel3Key ? 1 : 0;

        bool canUseThreeKeyDoor =
            nearbyThreeKeyDoor != null &&
            nearbyThreeKeyDoor.CanInteract(availableLevel3Keys);

        bool canUseReturnDoor =
            nearbyReturnDoor != null &&
            nearbyReturnDoor.CanInteract(keyInventory);

        // IMPORTANT:
        // Secret Bat Nests are NOT included here.
        bool showPrompt =
            itemNearby ||
            nearbyKey != null ||
            nearbyObjectiveKey != null ||
            canUseRegularDoor ||
            canUseThreeKeyDoor ||
            canUseReturnDoor ||
            nearbyLever != null ||
            nearbyMinecart != null ||
            nearbyOpeningExit != null;

        if (interactionPrompt != null &&
            interactionPrompt.activeSelf != showPrompt)
        {
            interactionPrompt.SetActive(showPrompt);
        }

        // All E interactions, including key pickups, require pressing E.
        if (!Input.GetKeyDown(KeyCode.E))
            return;

        if (nearbyKey != null && keyInventory != null)
        {
            if (nearbyKey.CompareTag("Level1Key"))
            {
                keyInventory.CollectLevel1Key();
                if (GameProgressManager.Instance != null)
                    GameProgressManager.Instance.MarkKeyCollected("Level1_BatWaves");
                Destroy(nearbyKey);
            }
            else if (nearbyKey.CompareTag("Level3Key"))
            {
                if (keyInventory.CollectLevel3Key())
                    Destroy(nearbyKey);
            }
        }
        else if (nearbyObjectiveKey != null &&
                 keyInventory != null)
        {
            keyInventory.CollectObjectiveKey();

            Debug.Log(
                "Main objective key picked up!"
            );

            Destroy(nearbyObjectiveKey.gameObject);
        }
        else if (nearbySword != null &&
                 swordManager != null)
        {
            bool upgraded =
                nearbySword.Collect(swordManager);

            if (upgraded)
            {
                Debug.Log(
                    "Sword upgraded to Tier " +
                    swordManager.GetCurrentSwordTier()
                );

                Destroy(nearbySword.gameObject);
            }
        }
        else if (nearbyConsumable != null &&
                 itemInventory != null)
        {
            bool collected = false;

            if (nearbyConsumable.CompareTag("TNT"))
            {
                collected =
                    itemInventory.CollectTNT();
            }
            else if (nearbyConsumable.CompareTag("Bandage"))
            {
                collected =
                    itemInventory.CollectBandage();
            }
            else if (nearbyConsumable.CompareTag("Antidote"))
            {
                collected =
                    itemInventory.CollectAntidote();
            }
            else if (nearbyConsumable.CompareTag("Backpack"))
            {
                collected =
                    itemInventory.CollectBackpack();
            }

            if (collected)
            {
                Destroy(nearbyConsumable.gameObject);
            }
        }
        // E-key levers take priority over doors if both are in range.
        else if (nearbyLever != null)
        {
            nearbyLever.Interact();
        }
        // Use the existing shared E prompt for minecart boarding.
        else if (nearbyMinecart != null)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
            nearbyMinecart.Interact();
        }
        else if (nearbyOpeningExit != null)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
            nearbyOpeningExit.Interact(transform);
        }
        else if (canUseThreeKeyDoor)
        {
            bool consumedKey =
                nearbyThreeKeyDoor.Interact(availableLevel3Keys);

            if (consumedKey && keyInventory != null)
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

        // NEW: Secret interaction is checked LAST.
        // It never displays an E prompt.
        else if (nearbySecretNest != null)
        {
            nearbySecretNest.Interact(transform);
        }
    }
}
