using UnityEngine;

public class ReturnDoor : MonoBehaviour
{
    [Header("Scene Transition")]
    public LevelTransition levelTransition;
    public string destinationSceneName = "Level1";

    [Header("Arrival Position (Optional)")]
    [Tooltip("Leave blank for default spawn. Use the matching SceneArrivalSpawn ID for special arrivals.")]
    public string arrivalPointId = "";

    [Header("Secret Bat Nest")]
    public bool isSecretNestExit = false;

    [Header("Interaction Settings")]
    public float interactionRange = 1.5f;

    [Header("Requirements")]
    public bool requiresObjectiveKey = true;

    [Header("Master Door Only")]
    [Tooltip("Enable ONLY on the Master Door. Consumes the objective key and clears the inverted curse before entering the boss room.")]
    public bool consumeObjectiveKeyOnUse = false;

    public static string pendingArrivalPointId = "";
    private bool isTransitioning;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPendingArrival()
    {
        pendingArrivalPointId = "";
    }

    public bool IsPlayerInRange(Transform player)
    {
        return player != null &&
               Vector2.Distance(player.position, transform.position) <= interactionRange;
    }

    public bool CanInteract(PlayerKeyInventory inventory)
    {
        if (isTransitioning || levelTransition == null)
            return false;

        if (isSecretNestExit)
            return SecretNestReturnData.hasReturnLocation;

        if (string.IsNullOrWhiteSpace(destinationSceneName))
            return false;

        // A door that consumes the objective key must require it.
        if (consumeObjectiveKeyOnUse &&
            (inventory == null || !inventory.hasObjectiveKey))
            return false;

        return !requiresObjectiveKey ||
               (inventory != null && inventory.hasObjectiveKey);
    }

    public void Interact(PlayerKeyInventory inventory)
    {
        if (!CanInteract(inventory))
            return;

        isTransitioning = true;

        if (isSecretNestExit)
        {
            pendingArrivalPointId = "";
            levelTransition.BeginTransition(SecretNestReturnData.returnSceneName);
            return;
        }

        pendingArrivalPointId = string.IsNullOrWhiteSpace(arrivalPointId)
            ? ""
            : arrivalPointId.Trim();

        if (consumeObjectiveKeyOnUse)
        {
            // PlayerKeyInventory updates both GameProgress and GameProgressManager.
            // The regular PlayerKeyPersistence component then keeps this value saved.
            inventory.ConsumeObjectiveKey();

            PlayerCurseController curse = inventory.GetComponent<PlayerCurseController>();
            if (curse != null)
                curse.SetNormalControls();

            Debug.Log("Master Door: Objective key consumed; normal controls restored.");
        }

        levelTransition.BeginTransition(destinationSceneName);
    }
}
