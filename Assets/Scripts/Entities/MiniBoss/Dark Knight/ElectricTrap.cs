using System.Collections;
using UnityEngine;

public class ElectricTrap : MonoBehaviour
{
    public int damageAmount = 15;
    public float totalLifetime = 2.0f; 
    public Collider2D damageCollider; // Trigger

    private void Start()
    {
        if (damageCollider) damageCollider.enabled = false;
        Destroy(gameObject, totalLifetime);
    }

    // A APPELER VIA ANIMATION EVENT SUR LE PREFAB
    public void TriggerDamageFrame()
    {
        StartCoroutine(DamageFrameRoutine());
    }

    IEnumerator DamageFrameRoutine()
    {
        if (damageCollider != null)
        {
            damageCollider.enabled = true;
            yield return new WaitForSeconds(0.1f); 
            damageCollider.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Remplacer par ta méthode de dégâts joueur
            // collision.GetComponent<PlayerHealth>()?.TakeDamage(damageAmount);
            Debug.Log("Le joueur est électrocuté !");
        }
    }
}