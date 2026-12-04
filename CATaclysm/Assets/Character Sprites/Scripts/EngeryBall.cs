using UnityEngine;

public class EngeryBall : MonoBehaviour
{
    public CatBoss boss;

    public float damageToBoss = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (boss == null)
        {
            boss = FindFirstObjectByType<CatBoss>();
        }
    }

    public void DestroyEnergyBall()
    {
        if ( boss != null)
        {
            boss.TakeDamage(damageToBoss);
        }

        Destroy(gameObject);
        
            
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) 
        {
            DestroyEnergyBall();
        }
         
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
