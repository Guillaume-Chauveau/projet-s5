using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public Vector2 direction;
    public PolygonCollider2D parentCollider;
    public int damage;

    private PolygonCollider2D c1;
    private Rigidbody2D rb;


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
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy != null)
        {
            Debug.Log("Collision avec un ennemi !");
            enemy.TakeDamage(damage); // applique les dégâts
            Destroy(gameObject);
        }
    }
}
