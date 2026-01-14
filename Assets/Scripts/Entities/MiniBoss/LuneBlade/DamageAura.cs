//Sobieszuk Adam - 2026

using UnityEngine;

public class DamageAura : MonoBehaviour
{
    [Header("Configuration Dégâts")]
    public int damageAmount = 5;      
    public float damageRate = 0.5f;   

    [Header("Configuration Physique (Recul)")]
    public float knockbackForceX = 10f; 
    public float knockbackForceY = 5f;  

    private float nextDamageTime;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                // 1. Récupération dynamique du Player pour les dégâts
                Player target = collision.GetComponent<Player>();

                if (target != null)
                {
                    target.dealDammage(damageAmount);

                    // 2. Gestion du recul
                    Rigidbody2D playerRb = target.GetComponent<Rigidbody2D>();
                    if (playerRb != null)
                    {
                        float direction = Mathf.Sign(transform.lossyScale.x);
                        Vector2 knockbackVector = new Vector2(direction * knockbackForceX, knockbackForceY);
                        
                        playerRb.linearVelocity = Vector2.zero; 
                        playerRb.AddForce(knockbackVector, ForceMode2D.Impulse);
                    }

                    nextDamageTime = Time.time + damageRate;
                }
            }
        }
    }
}