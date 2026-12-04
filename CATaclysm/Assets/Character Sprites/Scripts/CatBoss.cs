using UnityEngine;

public class CatBoss : MonoBehaviour
{
    public Animator animate;

    public float maxHealth = 30f;
    public float currentHealth;

    public float atkColldown = 3f;
    private float atkTimer;
    private bool isDefeated = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        atkTimer = atkColldown;
        if (animate == null) animate = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDefeated) return;

        atkTimer -= Time.deltaTime;
        if (atkTimer <= 0f)
        {
            ExecuteCurrentPhaseAttack();
            atkTimer = atkColldown;
        }
    }

    private void ExecuteCurrentPhaseAttack()
    {
        if (currentHealth > 20f)
        {
            AttackPhaseOne();
            animate.SetTrigger("Attack1");
        }
        else if (currentHealth > 10f && currentHealth <= 20f)
        {
            AttackPhaseTwo();
            animate.SetTrigger("Attack2");
        }
        else if (currentHealth > 0f && currentHealth <= 10f)
        {
            AttackPhaseThree();
            animate.SetTrigger("Attack3");
        }
    }

    private void AttackPhaseOne()
    {

    }
    private void AttackPhaseTwo()
    {

    }
    private void AttackPhaseThree()
    {

    }

    public void TakeDamage(float damageAmount)
    {
        if (isDefeated) return;

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f,maxHealth);
        if (currentHealth <= 0f)
        {
            Die();
        } 

    }


    private void Die()
    {
        isDefeated = true;
        animate.SetTrigger("Death");
    }

}
