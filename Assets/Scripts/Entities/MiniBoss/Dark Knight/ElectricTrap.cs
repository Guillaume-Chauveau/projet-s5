//Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class ElectricTrap : MonoBehaviour
{
    [Header("Configuration")]
    public int damageAmount = 15;
    public float totalLifetime = 2.0f; 
    public Collider2D damageCollider; // Trigger

    private void Start()
    {
        if (damageCollider) damageCollider.enabled = false;
        Destroy(gameObject, totalLifetime);
    }

    // A APPELER VIA ANIMATION EVENT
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
        // Vérification par Tag
        if (collision.CompareTag("Player"))
        {
            // Récupération dynamique du script Player
            Player target = collision.GetComponent<Player>();
            
            if (target != null)
            {
                target.dealDammage(damageAmount);
                Debug.Log("Le joueur est électrocuté !");
            }
        }
    }
}