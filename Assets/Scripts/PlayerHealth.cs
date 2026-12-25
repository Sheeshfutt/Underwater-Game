using UnityEngine;
using UnityEngine.InputSystem.Processors;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;
    [SerializeField] private int hitDamage = 1;
    [SerializeField] private int healAmount = 1;
    [SerializeField] private bool isDead;
    private int hazardLayer = 6;
    private int pickupLayer = 7;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public void LowerHealth(int damage)
    {
        currentHealth = currentHealth - damage;
        if (currentHealth <= 0)
        {
            isDead = true;
        }
    }

    public void RaiseHealth(int heal)
    {
        currentHealth = currentHealth + heal;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == hazardLayer)
        {
            LowerHealth(hitDamage);
        }

        if (collision.gameObject.layer == pickupLayer)
        {
            RaiseHealth(healAmount);
        }
    }

}
