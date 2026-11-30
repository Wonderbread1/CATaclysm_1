
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EXPYSort : MonoBehaviour
{
    [Header("Ground Position")]
    public Transform groundTransform;

    [Header("Sorting Settings")]
    public int sortingOffset = 20;
    public int sortingScale = 100;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Use the parent pickup as the ground position.
        if (groundTransform == null && transform.parent != null)
        {
            groundTransform = transform.parent;
        }
    }

    private void LateUpdate()
    {
        if (groundTransform == null)
            return;

        // Calculate sorting from the pickup's
        // ground position, not the floating sprite.
        float groundY = groundTransform.position.y;

        spriteRenderer.sortingOrder =
            -Mathf.RoundToInt(groundY * sortingScale)
            + sortingOffset;
    }
}
