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
            // On attend une frame pour être sûr que l'Animator est initialisé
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

    private void OnTriggerEnter2D(Collider2D collision) {
        if (hasDealtDamage) return; // On a déjà touché, on arrête.

        if (collision.CompareTag("Player")) {
            // Appliquer les dégâts (adaptez selon votre script de vie du joueur)
            // collision.GetComponent<PlayerHealth>()?.TakeDamage(damage);

            collision.GetComponent<Player>()?.dealDammage(damage);
            
            Debug.Log("SLASH VFX a touché le joueur ! -" + damage);
            
            hasDealtDamage = true; // On verrouille pour ce coup-ci
        }
    }
}
