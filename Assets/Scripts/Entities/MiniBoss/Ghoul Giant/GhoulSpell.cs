//Sobieszuk Adam - 2026

using UnityEngine;

public class GhoulSpell : MonoBehaviour
{
    [Header("Config")]
    public int damageAmount = 20;
    public float lifetime = 2f;      
    public float hitRadius = 1.5f;   
    public LayerMask playerLayer;

    private bool hasHit = false;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // ANIMATION EVENT
    public void TriggerDamage()
    {
        if (hasHit) return;

        // On cherche ce qu'on touche dans le rayon
        Collider2D hit = Physics2D.OverlapCircle(transform.position, hitRadius, playerLayer);
        
        if (hit != null)
        {
            // Si l'objet touché est le joueur, on récupère son script
            Player target = hit.GetComponent<Player>();
            
            if (target != null)
            {
                target.dealDammage(damageAmount);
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