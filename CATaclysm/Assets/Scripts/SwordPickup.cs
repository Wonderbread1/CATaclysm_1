
using UnityEngine;

public class SwordPickup : MonoBehaviour
{
    [Header("Sword Upgrade")]
    [Range(1, 2)]
    public int swordTier = 1;

    public bool Collect(SwordUpgradeManager swordManager)
    {
        if (swordManager == null)
        {
            Debug.LogWarning(
                "Cannot collect sword: SwordUpgradeManager missing!"
            );

            return false;
        }

        // UpgradeSword returns false if the player
        // already has an equal or stronger sword.
        bool upgraded = swordManager.UpgradeSword(swordTier);

        if (upgraded)
        {
            Debug.Log(
                "Collected Sword Tier " + swordTier + "!"
            );
        }

        return upgraded;
    }
}
