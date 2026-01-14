//Sobieszuk Adam - 2026

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSlash : MonoBehaviour
{
    [Header("Configuration")]
    public int damage = 25;
    public float lifetime = 1.0f;

    private bool hasDealtDamage = false; 

    void Start() {
        Animator anim = GetComponent<Animator>();
        if (anim) StartCoroutine(DestroyAfterAnimation(anim));
        else Destroy(gameObject, lifetime);
    }

    IEnumerator DestroyAfterAnimation(Animator anim) {
        yield return new WaitForEndOfFrame();
        AnimatorStateInfo info = anim.GetCurrentAnimatorStateInfo(0);
        float duration = info.length;
        if (duration < 0.1f) duration = lifetime;
        Destroy(gameObject, duration);
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (hasDealtDamage) return; 

        if (collision.CompareTag("Player")) {
            
            // Récupération dynamique
            Player target = collision.GetComponent<Player>();

            if (target != null) {
                target.dealDammage(damage);
                hasDealtDamage = true; 
                Debug.Log("SLASH VFX a touché le joueur ! -" + damage);
            }
        }
    }
}