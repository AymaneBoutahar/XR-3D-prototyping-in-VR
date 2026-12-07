using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    public int damage = 25;
    bool hasHit; //avoids bullet from hitting more than one object



    void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        // If enemy gets hit, damage it and disappear
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
        {
            hasHit = true;
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // If it hits a wall or the floor it dissapears
        if (!other.isTrigger)
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}