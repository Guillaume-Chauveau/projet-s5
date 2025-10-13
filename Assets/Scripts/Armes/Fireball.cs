using UnityEngine;
using UnityEngine.Tilemaps;

// Code de Damien JEGOU 

public class Fireball : Bullet
{
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        c1 = GetComponent<PolygonCollider2D>();
        rb = GetComponent<Rigidbody2D>();

        // Lancer l'animation de la boule de feu
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Launch");
        }
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Vérifie si l'objet entrant en collision a bien le tag "ennemy"
        if (collision.gameObject.CompareTag("Enemy"))
        {

            Ennemi Ennemi = collision.gameObject.GetComponent<Ennemi>();
            if (Ennemi != null)
            {
                Debug.Log("Collision avec un ennemi !");
                Ennemi.dealDammage(damage); // applique les degats
                // applique un effet de brûlure (dégâts sur la durée)
                Destroy(gameObject);
            }
        }
        else if (collision.GetComponent<TilemapCollider2D>() != null)
        {
            Debug.Log("Collision avec un obstacle !");
            Destroy(gameObject); // Détruit le projectile sans appliquer de dégâts
        }
    }
}
