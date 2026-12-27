using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public float health = 100f;
    public GameObject deathEffect;

    public void TakeDamage(float amount)
    {
        if (health <= 0) return;
        health -= amount;
        if (health <= 0)
        {
            if (deathEffect) Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
