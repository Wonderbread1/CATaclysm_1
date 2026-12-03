
using UnityEngine;

public class BatFollow : MonoBehaviour
{
    private Transform player_pos;

    [SerializeField] private float speed = 3f;
    [SerializeField] private float followThrough_speed = 1.5f;

    [SerializeField] private float attack_dis = 1.2f;
    [SerializeField] private float followThrough_dis = 2.5f;

    [Header("Roaming Settings")]
    [SerializeField] private float roamSpeed = 1.5f;
    [SerializeField] private float roamDistance = 3f;
    [SerializeField] private float lightAvoidancePadding = 0.15f;

    [Header("Torch Waiting Behavior")]
    [SerializeField] private float lightWaitTime = 3f;
    [SerializeField] private float borderStoppingDistance = 0.12f;

    [Header("NEW: Torch Navigation")]
    [SerializeField] private float navigationPadding = 0.2f;
    [SerializeField] private float navigationAngle = 35f;

    private enum State
    {
        Chasing,
        FollowThrough,
        Retreat,
        WaitingAtLight,
        Roaming
    }

    private State curr_state = State.Chasing;

    private Vector2 follow_through;
    private Vector2 retreat_from_target;
    private Vector2 roamTarget;
    private Vector2 roamCenter;

    [SerializeField] private float damage = 1f;

    private bool has_Atk = false;
    private bool playerWasProtected = false;

    private float lightWaitTimer = 0f;
    private bool reachedLightBorder = false;

    // NEW: Remember which side of a torch to navigate.
    private TorchSafeZone avoidingZone;
    private int avoidanceDirection = 1;

    void Start()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            player_pos = player.transform;

        roamCenter = transform.position;
        PickRoamTarget();
    }

    void Update()
    {
        if (player_pos == null)
            return;

        Vector2 playerPosition = player_pos.position;

        bool playerProtected =
            TorchSafeZone.IsProtected(playerPosition);

        // Player is currently inside torchlight.
        if (playerProtected)
        {
            if (!playerWasProtected)
            {
                curr_state = State.WaitingAtLight;
                has_Atk = false;

                lightWaitTimer = 0f;
                reachedLightBorder = false;
                avoidingZone = null;
            }

            playerWasProtected = true;

            if (curr_state == State.WaitingAtLight)
            {
                WaitAtTorch(playerPosition);
            }
            else if (curr_state == State.Roaming)
            {
                Roam();
            }

            return;
        }

        // NEW: Player is no longer protected.
        // Immediately cancel torch waiting.
        if (playerWasProtected)
        {
            playerWasProtected = false;
            curr_state = State.Chasing;
            has_Atk = false;

            lightWaitTimer = 0f;
            reachedLightBorder = false;
            avoidingZone = null;
        }

        switch (curr_state)
        {
            case State.Chasing:

                MoveAvoidingLight(playerPosition, speed);

                float dis_to_player =
                    Vector2.Distance(
                        transform.position,
                        playerPosition
                    );

                if (dis_to_player <= attack_dis)
                {
                    Vector2 dir_to_player =
                        (playerPosition -
                        (Vector2)transform.position).normalized;

                    follow_through =
                        playerPosition +
                        (dir_to_player * followThrough_dis);

                    curr_state = State.FollowThrough;
                }

                if (curr_state != State.Retreat)
                {
                    float dis_player =
                        Vector2.Distance(
                            transform.position,
                            playerPosition
                        );

                    if (dis_player < 0.2f && !has_Atk)
                    {
                        Debug.Log("Bat touched player!");

                        PlayerBlock playerBlock =
                            player_pos.GetComponent<PlayerBlock>();

                        bool isBlock =
                            playerBlock != null &&
                            playerBlock.isBlock;

                        if (isBlock)
                        {
                            Debug.Log("Blocked Bat");

                            Vector2 return_Dir =
                                ((Vector2)transform.position -
                                playerPosition).normalized;

                            retreat_from_target =
                                (Vector2)transform.position +
                                (return_Dir * 1.6f);

                            curr_state = State.Retreat;
                        }
                        else
                        {
                            Health playerHealth =
                                player_pos.GetComponent<Health>();

                            if (playerHealth != null)
                                playerHealth.TakeDamage(damage);
                        }

                        has_Atk = true;
                    }
                }
                break;

            case State.FollowThrough:

                MoveAvoidingLight(
                    follow_through,
                    followThrough_speed
                );

                if (Vector2.Distance(
                    transform.position,
                    follow_through) < 0.1f)
                {
                    curr_state = State.Chasing;
                    has_Atk = false;
                }
                break;

            case State.Retreat:

                MoveAvoidingLight(
                    retreat_from_target,
                    speed * 1.6f
                );

                if (Vector2.Distance(
                    transform.position,
                    retreat_from_target) < 0.1f)
                {
                    curr_state = State.Chasing;
                    has_Atk = false;
                }
                break;

            case State.Roaming:

                curr_state = State.Chasing;
                break;
        }
    }

    // Approach the torch, wait, then roam.
    private void WaitAtTorch(Vector2 playerPosition)
    {
        TorchSafeZone targetZone = null;

        foreach (TorchSafeZone zone in TorchSafeZone.ActiveZones)
        {
            if (zone == null)
                continue;

            if (zone.Contains(playerPosition))
            {
                targetZone = zone;
                break;
            }
        }

        if (targetZone == null)
        {
            curr_state = State.Chasing;
            return;
        }

        Vector2 batPosition = transform.position;

        Vector2 awayFromCenter =
            batPosition - targetZone.Center;

        if (awayFromCenter.sqrMagnitude < 0.001f)
            awayFromCenter = Vector2.up;

        Vector2 borderTarget =
            targetZone.Center +
            awayFromCenter.normalized *
            (targetZone.Radius + lightAvoidancePadding);

        float distanceToBorder =
            Vector2.Distance(
                batPosition,
                borderTarget
            );

        if (!reachedLightBorder)
        {
            if (distanceToBorder > borderStoppingDistance)
            {
                // Escape outward if already inside light.
                if (targetZone.Contains(batPosition))
                {
                    transform.position = Vector2.MoveTowards(
                        batPosition,
                        borderTarget,
                        speed * Time.deltaTime
                    );
                }
                else
                {
                    bool moved =
                        MoveAvoidingLight(borderTarget, speed);

                    if (!moved)
                        reachedLightBorder = true;
                }

                return;
            }

            reachedLightBorder = true;
            lightWaitTimer = 0f;
        }

        // Only wait while the player is protected.
        lightWaitTimer += Time.deltaTime;

        if (lightWaitTimer >= lightWaitTime)
        {
            curr_state = State.Roaming;
            PickRoamTarget();
        }
    }

    private void Roam()
    {
        foreach (TorchSafeZone zone in TorchSafeZone.ActiveZones)
        {
            if (zone == null)
                continue;

            if (zone.Contains(transform.position))
            {
                Vector2 away =
                    (Vector2)transform.position -
                    zone.Center;

                if (away.sqrMagnitude < 0.001f)
                    away = Vector2.up;

                Vector2 escapeTarget =
                    zone.Center +
                    away.normalized *
                    (zone.Radius +
                     lightAvoidancePadding + 0.5f);

                transform.position = Vector2.MoveTowards(
                    transform.position,
                    escapeTarget,
                    roamSpeed * Time.deltaTime
                );

                return;
            }
        }

        if (Vector2.Distance(
            transform.position,
            roamTarget) < 0.2f)
        {
            PickRoamTarget();
        }

        bool moved =
            MoveAvoidingLight(roamTarget, roamSpeed);

        if (!moved)
            PickRoamTarget();
    }

    private void PickRoamTarget()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2 candidate =
                roamCenter +
                Random.insideUnitCircle * roamDistance;

            if (TorchSafeZone.IsProtected(candidate))
                continue;

            if (PathCrossesLight(transform.position, candidate))
                continue;

            roamTarget = candidate;
            return;
        }

        roamTarget = transform.position;
    }

    // NEW: Navigate around torch safe zones
    // instead of stopping at their boundaries.
    private bool MoveAvoidingLight(
        Vector2 target,
        float moveSpeed)
    {
        Vector2 current = transform.position;

        if ((target - current).sqrMagnitude < 0.0001f)
            return true;

        TorchSafeZone blockingZone = null;
        float closestDistance = float.MaxValue;

        foreach (TorchSafeZone zone in TorchSafeZone.ActiveZones)
        {
            if (zone == null)
                continue;

            float radius =
                zone.Radius + lightAvoidancePadding;

            if (!SegmentCrossesCircle(
                current,
                target,
                zone.Center,
                radius))
            {
                continue;
            }

            float distance =
                Vector2.Distance(current, zone.Center);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                blockingZone = zone;
            }
        }

        // No torch blocks the route.
        if (blockingZone == null)
        {
            avoidingZone = null;

            transform.position = Vector2.MoveTowards(
                current,
                target,
                moveSpeed * Time.deltaTime
            );

            return true;
        }

        // Remember a consistent direction around
        // the torch to prevent left/right oscillation.
        if (avoidingZone != blockingZone)
        {
            avoidingZone = blockingZone;

            Vector2 fromCenter =
                current - blockingZone.Center;

            Vector2 targetFromCenter =
                target - blockingZone.Center;

            float currentAngle = Mathf.Atan2(
                fromCenter.y,
                fromCenter.x
            ) * Mathf.Rad2Deg;

            float targetAngle = Mathf.Atan2(
                targetFromCenter.y,
                targetFromCenter.x
            ) * Mathf.Rad2Deg;

            float angleDifference = Mathf.DeltaAngle(
                currentAngle,
                targetAngle
            );

            avoidanceDirection =
                angleDifference >= 0f ? 1 : -1;
        }

        // NEW: Follow a path around the outside
        // of the protected circle.
        Vector2 center = blockingZone.Center;

        Vector2 radial = current - center;

        if (radial.sqrMagnitude < 0.001f)
            radial = Vector2.up;

        float safeRadius =
            blockingZone.Radius +
            lightAvoidancePadding +
            navigationPadding;

        Vector2 waypoint;

        // First move outward if too close to the light.
        if (radial.magnitude < safeRadius)
        {
            waypoint =
                center + radial.normalized * safeRadius;
        }
        else
        {
            float angle = Mathf.Atan2(
                radial.y,
                radial.x
            );

            float stepAngle =
                navigationAngle *
                Mathf.Deg2Rad *
                avoidanceDirection;

            float nextAngle = angle + stepAngle;

            waypoint = center + new Vector2(
                Mathf.Cos(nextAngle),
                Mathf.Sin(nextAngle)
            ) * safeRadius;
        }

        Vector2 next = Vector2.MoveTowards(
            current,
            waypoint,
            moveSpeed * Time.deltaTime
        );

        // Final safety check: never step inside
        // the torch's protected boundary.
        float minimumRadius =
            blockingZone.Radius + lightAvoidancePadding;

        Vector2 nextRadial = next - center;

        if (nextRadial.magnitude < minimumRadius)
        {
            next = center +
                nextRadial.normalized * minimumRadius;
        }

        transform.position = next;

        return true;
    }

    // NEW: Check whether a direct path crosses light.
    private bool SegmentCrossesCircle(
        Vector2 start,
        Vector2 end,
        Vector2 center,
        float radius)
    {
        Vector2 segment = end - start;
        float lengthSquared = segment.sqrMagnitude;

        if (lengthSquared < 0.0001f)
            return Vector2.Distance(start, center) < radius;

        float t = Mathf.Clamp01(
            Vector2.Dot(center - start, segment) /
            lengthSquared
        );

        Vector2 closestPoint = start + segment * t;

        return Vector2.Distance(
            closestPoint,
            center
        ) < radius;
    }

    private bool PathCrossesLight(
        Vector2 start,
        Vector2 end)
    {
        foreach (TorchSafeZone zone in TorchSafeZone.ActiveZones)
        {
            if (zone == null)
                continue;

            if (SegmentCrossesCircle(
                start,
                end,
                zone.Center,
                zone.Radius + lightAvoidancePadding))
            {
                return true;
            }
        }

        return false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player_Attack") &&
            curr_state != State.Retreat &&
            player_pos != null)
        {
            Debug.Log("bat was hit");

            Vector2 return_Dir =
                ((Vector2)transform.position -
                (Vector2)player_pos.position).normalized;

            retreat_from_target =
                (Vector2)transform.position +
                (return_Dir * 1.6f);

            curr_state = State.Retreat;
            has_Atk = false;
        }
    }
}
