using UnityEngine;
using System.Collections;

public class MinecartTransition : MonoBehaviour
{
    public enum MinecartMode { Departure, Arrival }

    [Header("Minecart Mode")]
    public MinecartMode mode = MinecartMode.Departure;

    [Header("Minecart Sprites")]
    public SpriteRenderer cartRenderer;
    public Sprite emptyCartSprite;
    public Sprite occupiedCartSprite;

    [Header("Player References")]
    public Transform player;
    public SpriteRenderer playerSprite;
    public SpriteRenderer[] extraPlayerRenderers;

    [Header("Controls To Disable During Ride")]
    public Behaviour[] controlsToDisable;

    [Header("E Interaction (Shared PickupPromptDetector)")]
    public float interactionRange = 1.5f;

    [Header("Minecart Movement")]
    [Tooltip("Level 4: offscreen departure point. Level 5: point where the arriving cart stops.")]
    public Transform rideEndPoint;
    public float moveSpeed = 2.5f;

    [Header("Minecart Collision")]
    [Tooltip("Assign only the cart's solid colliders. Do NOT assign the player's colliders.")]
    public Collider2D[] minecartColliders;

    [Header("Where Player Steps Out")]
    [Tooltip("Use an exit point beside the parked cart, outside its collider, in BOTH scenes.")]
    public Transform playerExitPoint;
    public float arrivalStartDelay = 0.15f;
    public float exitDelay = 0.4f;

    [Header("Return to Level 4 Camera")]
    [Tooltip("When returning to Level 4, move the invisible player with the minecart so the camera follows the ride in.")]
    public bool followCartOnLevel4Return = true;

    [Header("Scene Transition")]
    public LevelTransition levelTransition;
    [Tooltip("Level 4 minecart: Level5")]
    public string nextSceneName = "Level5";
    [Tooltip("Level 5 minecart: Level4")]
    public string returnSceneName = "Level4";

    // These flags survive the scene change but reset when a new Play session begins.
    private enum PendingArrival { None, EnterLevel5, ReturnToLevel4 }
    private static PendingArrival pendingArrival = PendingArrival.None;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetJourney()
    {
        pendingArrival = PendingArrival.None;
    }

    [Header("Return From Other Rooms")]
    [Tooltip("In Level5, keep the cart at its stopping point when this scene loads without a minecart arrival.")]
    public bool parkAtEndWhenNotArriving = true;

    private bool isRiding;
    private bool canBoard;
    private bool isArriving;
    private Vector3 parkedPosition;

    private void Awake()
    {
        parkedPosition = transform.position;

        // Cache the cart's collider(s) if not specified in the Inspector.
        if (minecartColliders == null || minecartColliders.Length == 0)
            minecartColliders = GetComponentsInChildren<Collider2D>(true);

        isArriving =
            (mode == MinecartMode.Arrival && pendingArrival == PendingArrival.EnterLevel5) ||
            (mode == MinecartMode.Departure && pendingArrival == PendingArrival.ReturnToLevel4);

        if (isArriving)
        {
            isRiding = true;
            canBoard = false;

            // The player root and its camera remain active; hide only the sprites.
            SetPlayerControls(false);
            SetPlayerVisible(false);
            SetCartOccupied(true);
            SetMinecartCollision(false);

            // Returning to Level 4: cart enters from the SAME offscreen position
            // that it drove toward when leaving Level 4.
            if (mode == MinecartMode.Departure && rideEndPoint != null)
            {
                transform.position = new Vector3(
                    rideEndPoint.position.x,
                    rideEndPoint.position.y,
                    parkedPosition.z);

                // Start the hidden player at the incoming cart rather than at
                // the level prefab spawn or final exit point. The camera can
                // follow the return journey into the level.
                if (followCartOnLevel4Return)
                    PlacePlayer(transform.position);
                else if (playerExitPoint != null)
                    PlacePlayer(playerExitPoint.position);
            }
        }
        else
        {
            isRiding = false;
            // Returning from the key room is a normal scene load, not a cart arrival.
            // Keep Level5's minecart parked where the player originally left it.
            if (mode == MinecartMode.Arrival && parkAtEndWhenNotArriving && rideEndPoint != null)
            {
                transform.position = new Vector3(
                    rideEndPoint.position.x,
                    rideEndPoint.position.y,
                    parkedPosition.z);
            }

            // Allow E on either parked cart after a normal scene load.
            canBoard = true;
        }
    }

    private void Start()
    {
        if (isArriving)
        {
            // Consume the pending flag before another scene can trigger it.
            pendingArrival = PendingArrival.None;
            StartCoroutine(ArrivalSequence());
        }
        else
        {
            SetCartOccupied(false);
            SetMinecartCollision(true);
        }
    }

    // PickupPromptDetector calls this to decide whether to show its E prompt.
    public bool CanInteract(Transform interactingPlayer)
    {
        return canBoard && !isRiding && interactingPlayer != null &&
               Vector2.Distance(interactingPlayer.position, transform.position) <= interactionRange;
    }

    // PickupPromptDetector calls Interact() when E is pressed.
    public void Interact()
    {
        if (!CanInteract(player)) return;
        StartCoroutine(BoardAndTravel());
    }

    public void Interact(Transform interactingPlayer)
    {
        if (!CanInteract(interactingPlayer)) return;
        player = interactingPlayer;
        StartCoroutine(BoardAndTravel());
    }

    private IEnumerator BoardAndTravel()
    {
        // Level 4: initial journey to Level 5.
        // Level 5: return journey from the parked cart to Level 4.
        if (rideEndPoint == null)
        {
            Debug.LogWarning("Minecart: Assign Ride End Point before boarding.");
            yield break;
        }

        isRiding = true;
        canBoard = false;
        SetPlayerControls(false);
        SetPlayerVisible(false);
        SetCartOccupied(true);
        SetMinecartCollision(false);

        Vector3 destination;
        string sceneName;

        if (mode == MinecartMode.Departure)
        {
            destination = rideEndPoint.position;
            sceneName = nextSceneName;
        }
        else
        {
            // Reverse the cart's existing arrival route in Level 5.
            destination = parkedPosition;
            sceneName = returnSceneName;
        }

        yield return MoveCartTo(destination);

        if (levelTransition != null && !string.IsNullOrWhiteSpace(sceneName))
        {
            pendingArrival = mode == MinecartMode.Departure
                ? PendingArrival.EnterLevel5
                : PendingArrival.ReturnToLevel4;

            levelTransition.BeginTransition(sceneName);
        }
        else
        {
            Debug.LogWarning("Minecart: Missing LevelTransition or scene name.");
            pendingArrival = PendingArrival.None;
            SetCartOccupied(false);
            SetPlayerVisible(true);
            SetPlayerControls(true);
            SetMinecartCollision(true);
            isRiding = false;
            canBoard = true;
        }
    }

    private IEnumerator ArrivalSequence()
    {
        // Level 5: arrival from Level 4, moving to rideEndPoint.
        // Level 4: return from Level 5, moving back to the starting cart position.
        yield return new WaitForSeconds(arrivalStartDelay);

        Vector3 destination = mode == MinecartMode.Arrival
            ? rideEndPoint != null ? rideEndPoint.position : transform.position
            : parkedPosition;

        // Follow the cart only during the Level 5 -> Level 4 arrival.
        // The regular departure still moves ONLY the cart, so its stationary
        // camera behavior remains unchanged.
        bool followReturningCart = mode == MinecartMode.Departure &&
                                   followCartOnLevel4Return;
        yield return MoveCartTo(destination, followReturningCart);
        yield return new WaitForSeconds(exitDelay);

        SetCartOccupied(false);

        if (playerExitPoint != null)
            PlacePlayer(playerExitPoint.position);
        else
            Debug.LogWarning("Minecart: Player Exit Point not assigned; player stays at their scene spawn.");

        SetMinecartCollision(true);
        SetPlayerVisible(true);
        SetPlayerControls(true);

        // Re-enabling Player_Movement can restore the default input map.
        // Let enabled components initialize, then reapply the objective-key curse.
        yield return null;
        if (player != null)
        {
            PlayerCurseController curse = player.GetComponent<PlayerCurseController>();
            if (curse != null)
                curse.RestoreCurseFromInventory();
        }

        isRiding = false;
        canBoard = true; // Keeps the cart available after the player gets out.
        isArriving = false;

        Debug.Log("Minecart arrived. Parked cart can be boarded again with E.");
    }

    private IEnumerator MoveCartTo(Vector3 targetPosition, bool moveHiddenPlayer = false)
    {
        Vector3 destination = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
        float speed = Mathf.Max(0.01f, moveSpeed);

        while (Vector2.Distance(transform.position, destination) > 0.02f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, destination, speed * Time.deltaTime);
            if (moveHiddenPlayer) PlacePlayer(transform.position);
            yield return null;
        }

        transform.position = destination;
        if (moveHiddenPlayer) PlacePlayer(transform.position);
    }

    private void PlacePlayer(Vector3 position)
    {
        if (player == null) return;

        player.position = position;
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = new Vector2(position.x, position.y);
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void SetCartOccupied(bool occupied)
    {
        if (cartRenderer == null) return;
        Sprite sprite = occupied ? occupiedCartSprite : emptyCartSprite;
        if (sprite != null) cartRenderer.sprite = sprite;
    }

    private void SetPlayerVisible(bool visible)
    {
        if (playerSprite != null) playerSprite.forceRenderingOff = !visible;
        if (extraPlayerRenderers == null) return;

        foreach (SpriteRenderer renderer in extraPlayerRenderers)
            if (renderer != null) renderer.forceRenderingOff = !visible;
    }

    private void SetPlayerControls(bool enabled)
    {
        if (controlsToDisable == null) return;
        foreach (Behaviour control in controlsToDisable)
            if (control != null) control.enabled = enabled;
    }

    private void SetMinecartCollision(bool enabled)
    {
        if (minecartColliders == null) return;
        foreach (Collider2D collider in minecartColliders)
            if (collider != null) collider.enabled = enabled;
    }
}
