using System.Security.Cryptography;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] public float MaxHealth;

    private float currentHealth;

    private void Awake()
    {
        currentHealth = MaxHealth;
    }

    public void Damage(float damageAmount)
    {
        currentHealth -= damageAmount;

        if (currentHealth == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}