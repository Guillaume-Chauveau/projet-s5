using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public Player player;

    public HealthBar healthBar;
    void Start()
    {
        Player player = GetComponent<Player>();
        maxHealth = player.pv_max;
        currentHealth = player.pv;
        healthBar.SetMaxHealth(maxHealth);
        healthBar.SetHealth(currentHealth);
    }

    void Update()
    {
        // Test removed: enemy attacks now handle damage
    }

    public void TakeDamage(int damage)
    {
        currentHealth = player.pv;
        healthBar.SetHealth(currentHealth);
    }
}
