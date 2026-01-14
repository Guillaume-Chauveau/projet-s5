using UnityEngine;
using UnityEngine.Tilemaps;

// Code de Damien JEGOU
public class VaguePoison : Bullet
{
    /*[Header("Effet � appliquer au contact (optionnel)")]
    public Ieffet effectOnHitPrefab; // prefab qui contient un composant d�rivant de Ieffet (ex: effet_Brulure)
    public int effectStacks = 1;
    public int bulletDistance;
    private Vector3 startPosition;*/

    private void Start()
    {
        c1 = GetComponent<PolygonCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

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
                Debug.Log("Collision avec un ennemi !");
                Ennemi.dealDammage(damage); // applique les degats
                // applique un effet (ex: brulure) si configur�
                var manager = collision.gameObject.GetComponent<effetManager>();
                if (manager != null && effectOnHitPrefab != null)
                {
                    manager.AddEffect(effectOnHitPrefab, effectStacks);
                    Debug.Log(collision.gameObject.name + " re�oit l'effet '" + effectOnHitPrefab.nom + "' x" + effectStacks + " (projectile)");
                }

                Destroy(gameObject);
            }
        }
        else if (collision.GetComponent<TilemapCollider2D>() != null)
        {
            Debug.Log("Collision avec un obstacle !");
            Destroy(gameObject); // D?truit le projectile sans appliquer de d?g?ts
        }
    }
}
