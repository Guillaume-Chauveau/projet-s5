using UnityEngine;

public class GhoulSpell : MonoBehaviour
{
    [Header("Config")]
    public int damageAmount = 20;
    public float lifetime = 2f;      // Temps avant destruction auto
    public float hitRadius = 1.5f;   // Zone de dégâts
    public LayerMask playerLayer;

    private bool hasHit = false;

    private void Start()
    {
        // Sécurité : se détruit si l'anim bug ou dure trop longtemps
        Destroy(gameObject, lifetime);
    }

    // ---------------------------------------------------
    // ANIMATION EVENT : À placer sur la frame de l'impact
    // Nom : TriggerDamage
    // ---------------------------------------------------
    public void TriggerDamage()
    {
        if (hasHit) return;

        // Détection de zone
        Collider2D hit = Physics2D.OverlapCircle(transform.position, hitRadius, playerLayer);
        
        if (hit != null)
        {
            // On récupère le component Entity du joueur pour lui mettre les dégâts
            Entity playerEntity = hit.GetComponent<Entity>();
            if (playerEntity != null)
            {
                playerEntity.dealDammage(damageAmount);
                hasHit = true;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}