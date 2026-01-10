using UnityEngine;

public class DamageAura : MonoBehaviour
{
    [Header("Configuration Dégâts")]
    public int damageAmount = 5;      
    public float damageRate = 0.5f;   // Fréquence des dégâts

    [Header("Configuration Physique (Recul)")]
    public float knockbackForceX = 10f; // Force horizontale (Sens du boss)
    public float knockbackForceY = 5f;  // Force verticale (Pour soulever un peu le joueur)

    private float nextDamageTime;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                // 1. GESTION DES DÉGÂTS (Via Entity)
                Entity playerEntity = collision.GetComponent<Entity>();
                if (playerEntity != null)
                {
                    playerEntity.dealDammage(damageAmount);
                }

                // 2. GESTION DU RECUL (SENS DU BOSS)
                Rigidbody2D playerRb = collision.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    // A. On trouve le sens du boss
                    // lossyScale.x nous donne l'échelle globale. 
                    // Si le boss est flippé (-6), ça vaudra négatif. S'il est normal (6), positif.
                    // Mathf.Sign renvoie 1 si positif, -1 si négatif.
                    float direction = Mathf.Sign(transform.lossyScale.x);

                    // B. On crée le vecteur de force
                    // On pousse en X selon la direction, et un peu en Y pour que ça "tape" vraiment
                    Vector2 knockbackVector = new Vector2(direction * knockbackForceX, knockbackForceY);

                    // C. On applique la force (Impulse = coup sec)
                    // Optionnel : On reset la vélocité avant pour que le recul soit constant même si le joueur court contre le boss
                    playerRb.linearVelocity = Vector2.zero; 
                    playerRb.AddForce(knockbackVector, ForceMode2D.Impulse);

                    Debug.Log($"AURA : Pousse le joueur vers {(direction > 0 ? "Droite" : "Gauche")}");
                }

                nextDamageTime = Time.time + damageRate;
            }
        }
    }
}