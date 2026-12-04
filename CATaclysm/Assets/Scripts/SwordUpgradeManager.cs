
using UnityEngine;

public class SwordUpgradeManager : MonoBehaviour
{
    [Header("Sword Hitbox")]
    public HitboxController swordHitbox;

    [Header("Sword Damage")]
    public float rustySwordDamage = 1f;
    public float sword1Damage = 2f;
    public float sword2Damage = 3f;

    [Header("Inventory Manager Reference")]
    public InventoryManager inventoryManager;

    [Header("Inventory Sword Icons")]
    public Sprite rustySwordIcon;
    public Sprite sword1Icon;
    public Sprite sword2Icon;

    [Header("Current Sword (Read Only)")]
    [SerializeField] private int currentSwordTier = 0;

    // Preserve sword upgrades across scene changes.
    private static int savedSwordTier = 0;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSwordProgress()
    {
        savedSwordTier = 0;
    }

    private void Awake()
    {
        // Look for the inventory on the player
        // or one of its children if not assigned.
        if (inventoryManager == null)
        {
            inventoryManager =
                GetComponentInChildren<InventoryManager>(true);
        }
    }

    private void Start()
    {
        currentSwordTier = savedSwordTier;

        ApplySwordDamage();
        ApplySwordIcon();
    }

    public bool UpgradeSword(int newTier)
    {
        if (newTier < 1 || newTier > 2)
        {
            Debug.LogWarning("Invalid sword tier!");
            return false;
        }

        // Never downgrade the player's sword.
        if (newTier <= currentSwordTier)
        {
            Debug.Log(
                "Already equipped with an equal or better sword!"
            );

            return false;
        }

        currentSwordTier = newTier;
        savedSwordTier = newTier;

        ApplySwordDamage();
        ApplySwordIcon();

        Debug.Log(
            "Sword upgraded to Tier " + currentSwordTier
        );

        return true;
    }

    private void ApplySwordDamage()
    {
        if (swordHitbox == null)
        {
            Debug.LogWarning(
                "Sword Hitbox reference missing!"
            );

            return;
        }

        switch (currentSwordTier)
        {
            case 1:
                swordHitbox.damage_Amount = sword1Damage;
                break;

            case 2:
                swordHitbox.damage_Amount = sword2Damage;
                break;

            default:
                swordHitbox.damage_Amount = rustySwordDamage;
                break;
        }

        Debug.Log(
            "Current sword damage: " +
            swordHitbox.damage_Amount
        );
    }

    private void ApplySwordIcon()
    {
        if (inventoryManager == null)
        {
            inventoryManager =
                GetComponentInChildren<InventoryManager>(true);
        }

        if (inventoryManager == null)
        {
            Debug.LogWarning(
                "SwordUpgradeManager: InventoryManager missing!"
            );

            return;
        }

        Sprite selectedIcon;

        switch (currentSwordTier)
        {
            case 1:
                selectedIcon = sword1Icon;
                break;

            case 2:
                selectedIcon = sword2Icon;
                break;

            default:
                selectedIcon = rustySwordIcon;
                break;
        }

        if (selectedIcon == null)
        {
            Debug.LogWarning(
                "Missing sword icon for Tier " +
                currentSwordTier
            );

            return;
        }

        // Update the sword sprite stored
        // in InventoryManager.
        inventoryManager.sword = selectedIcon;

        // Immediately update the visible inventory icon.
        if (inventoryManager.box_1 != null)
        {
            inventoryManager.box_1.sprite = selectedIcon;
        }
        else
        {
            Debug.LogWarning(
                "InventoryManager Box 1 reference missing!"
            );
        }

        Debug.Log(
            "Sword inventory icon updated to Tier " +
            currentSwordTier
        );
    }

    public int GetCurrentSwordTier()
    {
        return currentSwordTier;
    }
}
