// Sobieszuk Adam - 2026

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
                // 1. GESTION DES DÉGÂTS (Via le script Player spécifique)
                Player targetPlayer = collision.GetComponent<Player>();

                if (targetPlayer != null)
                {
                    // Application des dégâts
                    targetPlayer.dealDammage(damageAmount);

                    // 2. GESTION DU RECUL (SENS DU BOSS)
                    // On récupère le Rigidbody du joueur trouvé
                    Rigidbody2D playerRb = targetPlayer.GetComponent<Rigidbody2D>();
                    
                    if (playerRb != null)
                    {
                        // A. On trouve le sens du boss via le Scale global de l'Aura (qui hérite du boss)
                        // Si Scale X positif = Regarde Droite. Si Négatif = Regarde Gauche.
                        float direction = Mathf.Sign(transform.lossyScale.x);

                        // B. On crée le vecteur de force
                        Vector2 knockbackVector = new Vector2(direction * knockbackForceX, knockbackForceY);

                        // C. On applique la force
                        // Reset de la vélocité pour un impact net (Unity 6 / 2023.3+)
                        playerRb.linearVelocity = Vector2.zero; 
                        playerRb.AddForce(knockbackVector, ForceMode2D.Impulse);

                        Debug.Log($"AURA : Dégâts appliqués + Recul vers {(direction > 0 ? "Droite" : "Gauche")}");
                    }

                    // Reset du timer seulement si on a touché un joueur valide
                    nextDamageTime = Time.time + damageRate;
                }
            }
        }
    }
}