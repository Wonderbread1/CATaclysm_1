
using UnityEngine;

public class ObjectiveKeyCartFlip : MonoBehaviour
{
    [Header("Minecart Sprite")]
    public SpriteRenderer cartRenderer;

    [Header("Player Inventory")]
    public PlayerKeyInventory playerKeyInventory;

    [Header("Flip Settings")]
    public bool flipWhenObjectiveKeyCollected = true;

    private bool originalFlipX;

    private void Start()
    {
        if (cartRenderer == null)
            cartRenderer = GetComponentInChildren<SpriteRenderer>();

        if (playerKeyInventory == null)
            playerKeyInventory =
                FindFirstObjectByType<PlayerKeyInventory>();

        if (cartRenderer != null)
            originalFlipX = cartRenderer.flipX;
    }

    private void LateUpdate()
    {
        if (cartRenderer == null ||
            playerKeyInventory == null)
            return;

        bool hasKey = playerKeyInventory.hasObjectiveKey;

        cartRenderer.flipX =
            originalFlipX ^
            (hasKey && flipWhenObjectiveKeyCollected);
    }
}
