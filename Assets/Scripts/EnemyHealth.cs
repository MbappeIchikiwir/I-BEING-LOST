using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
   [Header("Health Settings")]
   public int maxHealth = 3;
   private int currentHealth;

   void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log("Enemy: " + currentHealth);

        if(currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Enemy Died!");
        Destroy(gameObject);
    }
}
