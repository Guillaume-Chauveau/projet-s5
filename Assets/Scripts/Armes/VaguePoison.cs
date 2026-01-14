using UnityEngine;
using UnityEngine.Tilemaps;

// Code de Damien JEGOU
public class VaguePoison : Bullet
{
    

    private void Start()
    {
        c1 = GetComponent<PolygonCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position; // enregistre la position de depart du projectile

    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = direction.normalized * speed;
        if (Vector2.Distance(transform.position, startPosition) >= bulletDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // V?rifie si l'objet entrant en collision a bien le tag "ennemy"
        if (collision.gameObject.CompareTag("Enemy"))
        {

            Entity Ennemi = collision.gameObject.GetComponent<Entity>();
            if (Ennemi != null)
            {
                Ennemi.dealDammage(damage); // applique les degats
                // applique un effet 
                var manager = collision.gameObject.GetComponent<effetManager>();
                if (manager != null && effectOnHitPrefab != null)
                {
                    manager.AddEffect(effectOnHitPrefab, effectStacks);
                }

                Destroy(gameObject);
            }
        }
        else if (collision.GetComponent<TilemapCollider2D>() != null)
        {
            Destroy(gameObject); // D?truit le projectile sans appliquer de d?g?ts
        }
    }
}
