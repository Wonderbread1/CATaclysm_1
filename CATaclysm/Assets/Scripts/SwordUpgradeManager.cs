
using UnityEngine;

public class SwordUpgradeManager : MonoBehaviour
{
    [Header("Sword Hitbox")]
    public HitboxController swordHitbox;

    [Header("Sword Damage")]
    public float rustySwordDamage = 1f;
    public float sword1Damage = 2f;
    public float sword2Damage = 3f;

    [Header("Current Sword (Read Only)")]
    [SerializeField] private int currentSwordTier = 0;

    // Preserves upgrades when changing scenes.
    private static int savedSwordTier = 0;

    // Resets upgrades when starting a fresh Play session.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSwordProgress()
    {
        savedSwordTier = 0;
    }

    private void Start()
    {
        currentSwordTier = savedSwordTier;
        ApplySwordDamage();
    }

    public bool UpgradeSword(int newTier)
    {
        if (newTier < 1 || newTier > 2)
        {
            Debug.LogWarning("Invalid sword tier!");
            return false;
        }

        // Never downgrade an existing sword.
        if (newTier <= currentSwordTier)
        {
            Debug.Log("Already equipped with an equal or better sword!");
            return false;
        }

        currentSwordTier = newTier;
        savedSwordTier = newTier;

        ApplySwordDamage();

        Debug.Log(
            "Sword upgraded to Tier " + currentSwordTier
        );

        return true;
    }

    private void ApplySwordDamage()
    {
        if (swordHitbox == null)
        {
            Debug.LogWarning("Sword Hitbox reference missing!");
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

    public int GetCurrentSwordTier()
    {
        return currentSwordTier;
    }
}
