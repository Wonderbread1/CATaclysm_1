
using UnityEngine;
using System.Collections.Generic;

public class Health : MonoBehaviour
{
    public float maxHealth = 6f;
    public float curr_Health;

    public List<Hearts> hearts;

    private bool isDead = false;

    public float posionTickInterval = 2f;
    public float posionDamagePerTick = 1f;

    [HideInInspector] public bool isPoisoned = false;
    private Coroutine posionCoroutine;

    private void Start()
    {
        GameProgressManager manager =
            GameProgressManager.EnsureInstance();

        // Each purchased health upgrade adds 2 HP.
        maxHealth += manager.healthUpgradeCount * 2f;

        curr_Health = maxHealth;
        UpdateHeartsUI();
    }

    public void UpgradeMaxHealth()
    {
        maxHealth += 2f;
        curr_Health = Mathf.Min(
            curr_Health + 2f,
            maxHealth
        );

        UpdateHeartsUI();

        Debug.Log("Maximum HP increased to " + maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        curr_Health -= damage;
        curr_Health = Mathf.Clamp(curr_Health, 0, maxHealth);

        Debug.Log(
            gameObject.name + " took " + damage +
            " damage. Current health: " + curr_Health
        );

        UpdateHeartsUI();

        if (curr_Health <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead)
            return;

        curr_Health += amount;
        curr_Health = Mathf.Clamp(
            curr_Health, 0, maxHealth
        );

        Debug.Log(
            gameObject.name + " healed " + amount +
            " HP. Current health: " + curr_Health
        );

        UpdateHeartsUI();
    }

    public void ApplyPoison()
    {
        if (!isPoisoned && curr_Health > 1f)
        {
            isPoisoned = true;
            UpdateHeartsUI();
            posionCoroutine =
                StartCoroutine(PosionRoutine());

            Debug.Log("Player has been poisoned");
        }
    }

    private System.Collections.IEnumerator PosionRoutine()
    {
        while (isPoisoned && curr_Health > 1f)
        {
            yield return new WaitForSeconds(posionTickInterval);

            if (!isPoisoned)
                yield break;

            if (curr_Health > 1f)
            {
                curr_Health = Mathf.Max(
                    1f,
                    curr_Health - posionDamagePerTick
                );

                UpdateHeartsUI();
            }
        }
    }

    // Keep Gracie's original method spelling.
    public void CurePosion()
    {
        if (isPoisoned)
        {
            isPoisoned = false;

            if (posionCoroutine != null)
            {
                StopCoroutine(posionCoroutine);
                posionCoroutine = null;
            }

            UpdateHeartsUI();
            Debug.Log("Antidote used");
        }
    }

    private void FindAndUpdateHearts()
    {
        if (hearts == null)
            hearts = new List<Hearts>();

        hearts.RemoveAll(h => h == null);

        if (hearts.Count == 0)
        {
            Hearts[] foundHearts =
                FindObjectsByType<Hearts>(
                    FindObjectsSortMode.None
                );

            System.Array.Sort(
                foundHearts,
                (a, b) => a.transform.position.x
                    .CompareTo(b.transform.position.x)
            );

            hearts = new List<Hearts>(foundHearts);
        }

        UpdateHeartsUI();
    }

    void UpdateHeartsUI()
    {
        if (hearts == null)
            return;

        int visibleHearts =
            Mathf.CeilToInt(maxHealth / 2f);

        for (int i = 0; i < hearts.Count; i++)
        {
            if (hearts[i] == null)
                continue;

            // Additional icons stay hidden until purchased.
            bool visible = i < visibleHearts;
            hearts[i].gameObject.SetActive(visible);

            if (!visible)
                continue;

            float heart_Threshold = i * 2f;

            if (curr_Health >= heart_Threshold + 2f)
            {
                hearts[i].SetHeartState(2, isPoisoned);
            }
            else if (curr_Health >= heart_Threshold + 1f)
            {
                hearts[i].SetHeartState(1, isPoisoned);
            }
            else
            {
                hearts[i].SetHeartState(0, isPoisoned);
            }
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log(gameObject.name + " has died.");

        PlayerDeathRestart restart =
            GetComponent<PlayerDeathRestart>();

        if (restart != null)
        {
            restart.RestartLevel();
        }
        else
        {
            EnemyEXPDrop expDrop =
                GetComponent<EnemyEXPDrop>();

            if (expDrop != null)
            {
                expDrop.DropEXP();
            }

            MonoBehaviour[] scripts =
                GetComponents<MonoBehaviour>();

            foreach (MonoBehaviour script in scripts)
            {
                if (script != this)
                    script.enabled = false;
            }

            Collider2D[] colliders =
                GetComponentsInChildren<Collider2D>();

            foreach (Collider2D collider in colliders)
            {
                collider.enabled = false;
            }

            Rigidbody2D rb = GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            Animator anim =
                GetComponentInChildren<Animator>();

            if (anim != null)
            {
                anim.SetTrigger("Die");
                Destroy(gameObject, 0.4f);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
