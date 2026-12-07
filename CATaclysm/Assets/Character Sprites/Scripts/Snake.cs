using System.Collections;
using UnityEngine;

public class Snake : MonoBehaviour
{
    private Animator animate;
    private Vector3 last_pos;

    public Transform player;
    public float moveSpeed = 3.5f;
    public float stopDistance = 0.8f;

    public int attackdamage = 1;
    public float attackRange = 1.2f;
    public float attackCooldown = 1.5f;
    public float damageDelay = 0.25f;

    public LayerMask obstacleLayer;
    public float lookAheadDistance = 1.2f;
    public float avoidStrength = 2.5f;

    public float knockbackForce = 8f;
    public float knockbackDuration = 0.25f;

    private Rigidbody2D rb;
    private bool isKnockBack = false;
    private bool isKnockedBcak = false;
    private bool isAttacking = false;
    private float AttackTime = 0f;
    private Vector2 lastFacingDir = Vector2.down;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animate = GetComponent<Animator>();
        last_pos = transform.position;

        rb = GetComponent<Rigidbody2D>();

        FindPlayer();
    }

    private void FindPlayer()
    {
        if (player != null)
            return;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            Debug.Log("Snake found player!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movement_dir = (transform.position - last_pos).normalized;

        if (movement_dir != Vector3.zero)
        {
            //plays the right direction for animations using animator with a blend tree with these pramaters
            animate.SetFloat("MoveX", movement_dir.x);
            animate.SetFloat("MoveY", movement_dir.y);
        }

        last_pos = transform.position;
    }

    void FixedUpdate()
    {
        if (isKnockBack || isAttacking || player == null) return;

        float distanceToPLayer = Vector2.Distance(transform.position, player.position);
       

        Vector2 dircetionToPLayer = (player.position - transform.position).normalized;
        UpdateFacingDirection(dircetionToPLayer);
        if (distanceToPLayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;

            if (Time.time >= AttackTime)
            {
                StartCoroutine(AttackRoutine());
            }
            return;
        }

        Vector2 finalDirection = GetAvoidanceDirection(dircetionToPLayer);

        rb.linearVelocity = finalDirection * moveSpeed;

    }

    private void UpdateFacingDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            lastFacingDir = new Vector2(Mathf.Sign(dir.x), 0f);
        }
        else
        {
            lastFacingDir = new Vector2(0f, Mathf.Sign(dir.y));
        }

        if (animate != null)
        {
            animate.SetFloat("MoveX", lastFacingDir.x);
            animate.SetFloat("MoveY", lastFacingDir.y);
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        AttackTime = Time.time + attackCooldown;
        rb.linearVelocity = Vector2.zero;

        if (animate != null)
        {
            animate.SetTrigger("Attack");

        }

        yield return new WaitForSeconds(damageDelay);

        if (player != null && !isKnockedBcak)
        {
            rb.linearVelocity = Vector2.zero;

            float distance = Vector2.Distance(transform.position, player.position);
            if (distance <= attackRange + 0.3f)
            {
                DealDamageToPlayer();
            }
        }

        yield return new WaitForSeconds(0.3f);
        isAttacking = false;
    }

    private void DealDamageToPlayer()
    {
        Dodge playerDodge = player.GetComponent<Dodge>();
        if (playerDodge != null && playerDodge.isDodge) return;

        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(attackdamage);
            playerHealth.ApplyPoison();
        }
    }

    private Vector2 GetAvoidanceDirection (Vector2 desiredDir)
    {
        Vector2 leftW = Quaternion.Euler(0, 0, 35) * desiredDir;
        Vector2 rightW = Quaternion.Euler(0, 0, -35) * desiredDir;

        RaycastHit2D hitCenter = Physics2D.Raycast(transform.position, desiredDir, lookAheadDistance, obstacleLayer);
        RaycastHit2D hitLeft = Physics2D.Raycast(transform.position, desiredDir, lookAheadDistance, obstacleLayer);
        RaycastHit2D hitRight = Physics2D.Raycast(transform.position, desiredDir, lookAheadDistance, obstacleLayer);

        Vector2 steer = desiredDir;

        if (hitCenter.collider != null)
        {
            steer += hitCenter.normal * avoidStrength;
        }
        if (hitLeft.collider != null)
        {
            steer += rightW * avoidStrength;
        }
        if(hitRight.collider != null)
        {
            steer += leftW * avoidStrength;
        }
        return steer.normalized;
    } 

    public void TakeHit(Vector2 attackerPosition)
    {
        if (isKnockBack) return;

        isAttacking = false;
        Vector2 knockbackDir = ((Vector2)transform.position -  attackerPosition).normalized;
        StartCoroutine(KnockbackRoutine(knockbackDir));
    }

    private IEnumerator KnockbackRoutine(Vector2 direction)
    {
        isKnockBack = true;

        rb.linearVelocity = direction * knockbackForce;

        yield return new WaitForSeconds(knockbackDuration);

        rb.linearVelocity = Vector2.zero;
        isKnockBack = false;
    }

}
