using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public float maxHealth = 100f;
    public float CurrentHealth { get; private set; }
    public UnityEvent onDefeated;
    public UnityEvent<float> onHealthChanged;

    void Awake() { CurrentHealth = maxHealth; }

    public void TakeDamage(float amount)
    {
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        onHealthChanged?.Invoke(CurrentHealth);
        if (CurrentHealth <= 0) onDefeated?.Invoke();
    }
}
