using UnityEngine;

public class BulletEnnemy : MonoBehaviour
{
    public float speed;
    public Vector2 direction;
    public int damage;

    public PolygonCollider2D c1;
    public Rigidbody2D rb;


    private void Start()
    {
        c1 = GetComponent<PolygonCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Vérifie si l'objet entrant en collision a bien le tag "ennemy"
        if (collision.gameObject.CompareTag("Player"))
        {

            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            {
                Debug.Log("Collision avec le player !");
                player.dealDammage(damage); // applique les degats
                Destroy(gameObject);
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Collision"))
        {
            Debug.Log("Collision avec un obstacle !");
            Destroy(gameObject); // Détruit le projectile sans appliquer de dégâts
        }
    }
}
