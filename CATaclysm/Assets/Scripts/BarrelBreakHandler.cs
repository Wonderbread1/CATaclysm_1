
using UnityEngine;
using System.Collections;

public class BarrelBreakHandler : MonoBehaviour
{
    [Header("Barrel Animation")]
    public Animator barrelAnimator;
    public float destructionDelay = 0.5f;

    [Header("Item Drops")]
    public GameObject bandagePrefab;
    public GameObject tntPrefab;
    public GameObject antidotePrefab;
    public GameObject backpackPrefab;

    [Header("Sword Drops")]
    public GameObject sword1Prefab;
    public GameObject sword2Prefab;

    [Header("Guaranteed Drops")]
    public bool guaranteedTNTDrop = false;

    [Header("Guaranteed Sword Drops")]
    public bool guaranteedSword1Drop = false;
    public bool guaranteedSword2Drop = false;

    [Header("Normal Drop Chances")]
    [Range(0f, 100f)]
    public float bandageChance = 30f;

    [Range(0f, 100f)]
    public float tntChance = 10f;

    [Range(0f, 100f)]
    public float antidoteChance = 15f;

    [Range(0f, 100f)]
    public float backpackChance = 5f;

    [Header("Sword Drop Chances")]
    [Range(0f, 100f)]
    public float sword1Chance = 10f;

    [Range(0f, 100f)]
    public float sword2Chance = 3f;

    // Shared across all barrels and scenes.
    private static bool sword1HasDropped = false;
    private static bool sword2HasDropped = false;

    private bool isBreaking = false;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetUniqueDrops()
    {
        sword1HasDropped = false;
        sword2HasDropped = false;
    }

    public void BreakBarrel()
    {
        if (isBreaking)
            return;

        isBreaking = true;

        if (barrelAnimator != null)
        {
            barrelAnimator.SetTrigger("Break");
        }

        YSort barrelYSort = GetComponent<YSort>();

        if (barrelYSort != null)
        {
            barrelYSort.enabled = false;
        }

        GameObject droppedItem = DropItem();

        SpriteRenderer barrelSprite =
            GetComponent<SpriteRenderer>();

        if (barrelSprite != null)
        {
            if (droppedItem != null)
            {
                PickupYSort pickupSort =
                    droppedItem.GetComponent<PickupYSort>();

                if (pickupSort != null &&
                    pickupSort.groundPoint != null)
                {
                    int itemGroundOrder =
                        -Mathf.RoundToInt(
                            pickupSort.groundPoint.position.y *
                            pickupSort.sortingScale
                        ) + pickupSort.sortingOffset;

                    barrelSprite.sortingOrder =
                        itemGroundOrder - 2;
                }
                else
                {
                    barrelSprite.sortingOrder -= 20;
                }
            }
            else
            {
                barrelSprite.sortingOrder -= 20;
            }
        }

        StartCoroutine(FinishBreaking());
    }

    // NEW: Check whether the player can still
    // receive another backpack upgrade.
    private bool CanDropBackpack()
    {
        InventoryExpansion expansion =
            FindFirstObjectByType<InventoryExpansion>();

        if (expansion == null)
        {
            Debug.LogWarning(
                "BarrelBreakHandler: " +
                "InventoryExpansion not found. " +
                "Backpack drop disabled."
            );

            return false;
        }

        return expansion.CanAddBackpackSlot();
    }

    private GameObject DropItem()
    {
        GameObject itemToDrop = null;
        int selectedSword = 0;

        // PRIORITY 1:
        // Guaranteed Sword 1.
        if (guaranteedSword1Drop &&
            !sword1HasDropped &&
            sword1Prefab != null)
        {
            itemToDrop = sword1Prefab;
            selectedSword = 1;
        }

        // PRIORITY 2:
        // Guaranteed Sword 2.
        else if (guaranteedSword2Drop &&
                 !sword2HasDropped &&
                 sword2Prefab != null)
        {
            itemToDrop = sword2Prefab;
            selectedSword = 2;
        }

        // PRIORITY 3:
        // Guaranteed TNT.
        else if (guaranteedTNTDrop)
        {
            itemToDrop = tntPrefab;
        }

        // PRIORITY 4:
        // Normal loot rolls.
        else
        {
            float roll = Random.Range(0f, 100f);
            float cumulativeChance = 0f;

            // TNT
            cumulativeChance += tntChance;

            if (roll < cumulativeChance)
            {
                itemToDrop = tntPrefab;
            }
            else
            {
                // BANDAGE
                cumulativeChance += bandageChance;

                if (roll < cumulativeChance)
                {
                    itemToDrop = bandagePrefab;
                }
                else
                {
                    // ANTIDOTE
                    cumulativeChance += antidoteChance;

                    if (roll < cumulativeChance)
                    {
                        itemToDrop = antidotePrefab;
                    }
                    else
                    {
                        // BACKPACK
                        cumulativeChance += backpackChance;

                        if (roll < cumulativeChance)
                        {
                            // NEW:
                            // Only drop a backpack if
                            // the player has fewer than
                            // 6 inventory slots.
                            if (backpackPrefab != null &&
                                CanDropBackpack())
                            {
                                itemToDrop = backpackPrefab;
                            }
                            else
                            {
                                Debug.Log(
                                    "Backpack roll skipped: " +
                                    "inventory at maximum " +
                                    "capacity or unavailable."
                                );
                            }
                        }
                        else
                        {
                            // SWORD 1
                            if (!sword1HasDropped &&
                                sword1Prefab != null)
                            {
                                cumulativeChance += sword1Chance;

                                if (roll < cumulativeChance)
                                {
                                    itemToDrop = sword1Prefab;
                                    selectedSword = 1;
                                }
                            }

                            // SWORD 2
                            if (itemToDrop == null &&
                                !sword2HasDropped &&
                                sword2Prefab != null)
                            {
                                cumulativeChance += sword2Chance;

                                if (roll < cumulativeChance)
                                {
                                    itemToDrop = sword2Prefab;
                                    selectedSword = 2;
                                }
                            }
                        }
                    }
                }
            }
        }

        if (itemToDrop == null)
        {
            return null;
        }

        GameObject item = Instantiate(
            itemToDrop,
            transform.position,
            Quaternion.identity
        );

        if (item == null)
        {
            return null;
        }

        // Mark swords as dropped immediately.
        if (selectedSword == 1)
        {
            sword1HasDropped = true;

            Debug.Log(
                "Sword 1 dropped! " +
                "No additional Sword 1 drops."
            );
        }
        else if (selectedSword == 2)
        {
            sword2HasDropped = true;

            Debug.Log(
                "Sword 2 dropped! " +
                "No additional Sword 2 drops."
            );
        }

        ItemPopOut popOut =
            item.GetComponent<ItemPopOut>();

        if (popOut != null)
        {
            popOut.PopOut();
        }

        return item;
    }

    private IEnumerator FinishBreaking()
    {
        yield return new WaitForSeconds(
            destructionDelay
        );

        if (barrelAnimator != null)
        {
            barrelAnimator.enabled = false;
        }

        BoxCollider2D barrelCollider =
            GetComponent<BoxCollider2D>();

        if (barrelCollider != null)
        {
            barrelCollider.enabled = false;
        }
    }
}
