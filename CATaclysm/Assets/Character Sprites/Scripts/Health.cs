
using UnityEngine;
using System.Collections.Generic;

public class Health : MonoBehaviour
{
    public float maxHealth = 6f;
    public float curr_Health;

    public List<Hearts> hearts;

    private bool isDead = false;

    void Start()
    {
        curr_Health = maxHealth;
        UpdateHeartsUI();
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        curr_Health -= damage;
        curr_Health = Mathf.Clamp(curr_Health, 0, maxHealth);

        Debug.Log(gameObject.name + " took " + damage +
                  " damage. Current health: " + curr_Health);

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
        curr_Health = Mathf.Clamp(curr_Health, 0, maxHealth);

        Debug.Log(gameObject.name + " healed " + amount +
                  " HP. Current health: " + curr_Health);

        UpdateHeartsUI();
    }

    void UpdateHeartsUI()
    {
        if (hearts == null || hearts.Count == 0)
            return;

        for (int i = 0; i < hearts.Count; i++)
        {
            float heart_Threshold = i * 2f;

            if (curr_Health >= heart_Threshold + 2f)
            {
                hearts[i].SetHeartState(2);
            }
            else if (curr_Health >= heart_Threshold + 1f)
            {
                hearts[i].SetHeartState(1);
            }
            else
            {
                hearts[i].SetHeartState(0);
            }
        }
    }

    void Die()
    {
        // NEW: Prevent death logic from running twice
        if (isDead)
            return;

        isDead = true;

        Debug.Log(gameObject.name + " has died.");

        PlayerDeathRestart restart =
            GetComponent<PlayerDeathRestart>();

        if (restart != null)
        {
            // Player death: restart level
            restart.RestartLevel();
        }
        else
        {
            // NEW: Drop EXP if this enemy has EnemyEXPDrop
            EnemyEXPDrop expDrop =
                GetComponent<EnemyEXPDrop>();

            if (expDrop != null)
            {
                expDrop.DropEXP();
            }

            // Destroy defeated enemy 
            //Destroy(gameObject);

            MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                if (script != this)
                {
                    script.enabled = false;
                }
            }

            Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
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

            Animator anim = GetComponentInChildren<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("Die");
                Destroy(gameObject, 0.2f);

            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
