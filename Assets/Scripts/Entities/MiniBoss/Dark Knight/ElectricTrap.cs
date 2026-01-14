// Sobieszuk Adam - 2026

using System.Collections;
using UnityEngine;

public class ElectricTrap : MonoBehaviour
{
    [Header("Configuration")]
    public int damageAmount = 15;
    public float totalLifetime = 2.0f; 
    public Collider2D damageCollider; // Assure-toi que c'est un Trigger

    private void Start()
    {
        // On désactive le collider au départ pour ne pas blesser avant l'animation d'éclair
        //if (damageCollider) damageCollider.enabled = false;
        
        // Auto-destruction après X secondes
        Destroy(gameObject, totalLifetime);
    }

    // ---------------------------------------------------------
    // A APPELER VIA ANIMATION EVENT SUR LE PREFAB
    // (À placer au moment précis où l'éclair frappe le sol)
    // ---------------------------------------------------------
    public void TriggerDamageFrame()
    {
        StartCoroutine(DamageFrameRoutine());
    }

    IEnumerator DamageFrameRoutine()
    {
        /*
        if (damageCollider != null)
        {
            damageCollider.enabled = true; // Active la zone de dégâts
            yield return new WaitForSeconds(0.1f); // Reste actif 0.1s
            damageCollider.enabled = false; // Désactive
        }
        */

        yield return new WaitForSeconds(0.1f); // Reste actif 0.1s
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Récupération sécurisée du script Player
            Player targetPlayer = collision.GetComponent<Player>();

            if (targetPlayer != null)
            {
                targetPlayer.dealDammage(damageAmount);
                Debug.Log("Le joueur est électrocuté ! -" + damageAmount);
            }
        }
    }
}