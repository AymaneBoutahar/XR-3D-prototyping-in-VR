using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 100;
    public Transform healthBar;   // the bar that shrinks
    public int reward = 100;      // cash you get for getting kills

    int maxHealth; //starting health
    Vector3 barScale; //the size of the healthbar UI
    bool isDead; // happens only once when enemy dies

    void Start()
    {
        maxHealth = health; // set it to the starting health
        if (healthBar != null) barScale = healthBar.localScale;
    }
    

    public void TakeDamage(int damage)  
    {
        if (isDead) return;

        health -= damage; // lower the health
        if (health < 0) health = 0; // health never goes below 0

        // Shrink the health bar. Current health adjusts to the width of the bar
        if (healthBar != null)
        {
            Vector3 scale = barScale;
            scale.x *= (float)health / maxHealth;
            healthBar.localScale = scale;
        }

        if (health == 0) Die();
    }

    void Die()
    {
        isDead = true;

        // Play the death animation
        Animator animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.SetTrigger("Die");

        // the enemy stops from playing the walk animation
        EnemyMovement movement = GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.StopMoving(); // gets called from EnemyHealth
            movement.enabled = false;
        }

        // the player gets money after killing an enemy
        WeaponShop shop = FindFirstObjectByType<WeaponShop>();
        if (shop != null) shop.AddMoney(reward);

        // removes the enemy after the animation
        Destroy(gameObject, 4f);
    }
}