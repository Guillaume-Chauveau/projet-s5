// Sobieszuk Adam - 2026

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSlash : MonoBehaviour
{
    [Header("Configuration")]
    public int damage = 25;
    public float lifetime = 1.0f; // Utilisé seulement si pas d'animation

    // Sécurité pour ne pas toucher le joueur 50 fois par seconde
    private bool hasDealtDamage = false; 

    void Start() {
        Animator anim = GetComponent<Animator>();

        if (anim) {
            // OPTION A : Mode Automatique (Synchronisé avec l'animation)
            StartCoroutine(DestroyAfterAnimation(anim));
        } else {
            // OPTION B : Mode Manuel (Chrono simple)
            Destroy(gameObject, lifetime);
        }
    }

    IEnumerator DestroyAfterAnimation(Animator anim) {
        // Petite attente technique pour que Unity lance bien l'état
        yield return new WaitForEndOfFrame();

        // On récupère la durée du clip en cours (Layer 0)
        AnimatorStateInfo info = anim.GetCurrentAnimatorStateInfo(0);
        float duration = info.length;

        // Sécurité si l'anim est bugguée ou vide
        if (duration < 0.1f) duration = lifetime;

        // On détruit l'objet à la fin exacte de l'anim
        Destroy(gameObject, duration);
    }

    // C'EST ICI QUE ÇA SE PASSE
    private void OnTriggerEnter2D(Collider2D collision) {
        
        // 1. Si on a déjà fait des dégâts, on arrête tout de suite
        if (hasDealtDamage) return; 

        // 2. On vérifie si l'objet touché est bien le joueur
        if (collision.CompareTag("Player")) {
            
            // 3. On tente de récupérer le script "Player" sur l'objet touché
            Player targetPlayer = collision.GetComponent<Player>();

            // 4. Si le script existe, on applique les dégâts
            if (targetPlayer != null) {
                targetPlayer.dealDammage(damage);
                
                Debug.Log("SLASH VFX a touché le joueur ! -" + damage);
                
                // 5. On verrouille pour ne pas retoucher à la frame suivante
                hasDealtDamage = true; 
            }
        }
    }
}