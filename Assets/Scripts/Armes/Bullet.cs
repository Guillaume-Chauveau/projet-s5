using UnityEngine;
using UnityEngine.Tilemaps;

public class Bullet : MonoBehaviour
{
    public float speed;
    public Vector2 direction;
    public PolygonCollider2D parentCollider;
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
        Debug.Log($"[BULLET] Collision détectée avec: {collision.gameObject.name}, Tag: {collision.gameObject.tag}");
        
        // Vérifier d'abord si ce n'est pas le joueur (pour éviter de se tirer dessus)
        Player player = collision.gameObject.GetComponent<Player>();
        if (player != null)
        {
            Debug.Log("[BULLET] Collision avec le joueur - ignorée");
            return; // Ignorer la collision avec le joueur
        }
        
        // Vérifie si l'objet a le tag "Enemy" et le composant Ennemi
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Ennemi ennemi = collision.gameObject.GetComponent<Ennemi>();
            if (ennemi != null)
            {
                Debug.Log($"[BULLET] Dégâts appliqués à l'ennemi {collision.gameObject.name}: {damage} points");
                ennemi.dealDammage(damage);
                Destroy(gameObject);
                return;
            }
        }
        
        // Vérifie si c'est une entité (pour les Boids et autres ennemis sans tag "Enemy")
        Entity entity = collision.gameObject.GetComponent<Entity>();
        if (entity != null && player == null) // Double vérification pour ne pas toucher le joueur
        {
            Debug.Log($"[BULLET] Dégâts appliqués à l'entité {collision.gameObject.name}: {damage} points");
            entity.dealDammage(damage);
            Destroy(gameObject);
            return;
        }
        
        // Collision avec un obstacle (Tilemap)
        if (collision.GetComponent<TilemapCollider2D>() != null)
        {
            Debug.Log("[BULLET] Collision avec un obstacle - projectile détruit");
            Destroy(gameObject);
            return;
        }
        
        Debug.Log($"[BULLET] Collision non gérée avec {collision.gameObject.name}");
    }
}
