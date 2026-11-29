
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
        if (player_pos == null) return;

        Vector2 playerPosition = player_pos.position;

        bool playerProtected =
            TorchSafeZone.IsProtected(playerPosition);

        // Player is inside torchlight.
        if (playerProtected)
        {
            if (!playerWasProtected)
            {
                curr_state = State.WaitingAtLight;
                has_Atk = false;

                lightWaitTimer = 0f;
                reachedLightBorder = false;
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

        // Player has left torchlight.
        if (playerWasProtected)
        {
            playerWasProtected = false;
            curr_state = State.Chasing;
            has_Atk = false;

            lightWaitTimer = 0f;
            reachedLightBorder = false;
        }

        switch (curr_state)
        {
            case State.Chasing:

                MoveAvoidingLight(playerPosition, speed);

                float dis_to_player =
                    Vector2.Distance(transform.position, playerPosition);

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
                        Vector2.Distance(transform.position, playerPosition);

                    if (dis_player < 0.2f && !has_Atk)
                    {
                        Debug.Log("Bat touched player!");

                        PlayerBlock playerBlock =
                            player_pos.GetComponent<PlayerBlock>();

                        bool isBlock =
                            playerBlock != null && playerBlock.isBlock;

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

    // NEW: Approach torch boundary, wait, then leave.
    private void WaitAtTorch(Vector2 playerPosition)
    {
        TorchSafeZone targetZone = null;

        foreach (TorchSafeZone zone in TorchSafeZone.ActiveZones)
        {
            if (zone == null) continue;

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
            Vector2.Distance(batPosition, borderTarget);

        // First approach the boundary.
        if (!reachedLightBorder)
        {
            if (distanceToBorder > borderStoppingDistance)
            {
                // If already inside light, move outward.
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
                    {
                        // Cannot approach farther safely.
                        reachedLightBorder = true;
                    }
                }

                return;
            }

            reachedLightBorder = true;
            lightWaitTimer = 0f;
        }

        // Stay at the border and watch the player.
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
            if (zone == null) continue;

            if (zone.Contains(transform.position))
            {
                Vector2 away =
                    (Vector2)transform.position - zone.Center;

                if (away.sqrMagnitude < 0.001f)
                    away = Vector2.up;

                Vector2 escapeTarget =
                    zone.Center +
                    away.normalized *
                    (zone.Radius + lightAvoidancePadding + 0.5f);

                transform.position = Vector2.MoveTowards(
                    transform.position,
                    escapeTarget,
                    roamSpeed * Time.deltaTime
                );

                return;
            }
        }

        if (Vector2.Distance(transform.position, roamTarget) < 0.2f)
            PickRoamTarget();

        bool moved = MoveAvoidingLight(roamTarget, roamSpeed);

        if (!moved)
            PickRoamTarget();
    }

    private void PickRoamTarget()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector2 candidate =
                roamCenter + Random.insideUnitCircle * roamDistance;

            if (TorchSafeZone.IsProtected(candidate))
                continue;

            if (PathCrossesLight(transform.position, candidate))
                continue;

            roamTarget = candidate;
            return;
        }

        roamTarget = transform.position;
    }

    private bool MoveAvoidingLight(Vector2 target, float moveSpeed)
    {
        Vector2 current = transform.position;

        Vector2 next = Vector2.MoveTowards(
            current,
            target,
            moveSpeed * Time.deltaTime
        );

        foreach (TorchSafeZone zone in TorchSafeZone.ActiveZones)
        {
            if (zone == null) continue;

            float radius =
                zone.Radius + lightAvoidancePadding;

            Vector2 center = zone.Center;

            if (Vector2.Distance(next, center) < radius)
                return false;
        }

        transform.position = next;
        return true;
    }

    private bool PathCrossesLight(Vector2 start, Vector2 end)
    {
        foreach (TorchSafeZone zone in TorchSafeZone.ActiveZones)
        {
            if (zone == null) continue;

            Vector2 segment = end - start;
            float lengthSquared = segment.sqrMagnitude;

            if (lengthSquared < 0.001f)
                continue;

            float t = Mathf.Clamp01(
                Vector2.Dot(zone.Center - start, segment) /
                lengthSquared
            );

            Vector2 closestPoint = start + segment * t;

            if (Vector2.Distance(closestPoint, zone.Center) <
                zone.Radius + lightAvoidancePadding)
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
