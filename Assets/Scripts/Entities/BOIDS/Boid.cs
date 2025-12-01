using UnityEngine;
using System.Collections.Generic;

public class Boid : Entity
{
    public float neighborDistance = 3f;
    public float playerDistance = 9f;
    public float separationDistance = 1f;
    public float innertie = 1.25f;

    public float hitCoolDown = 1f;
    public float lastHit = 0f;

    public int dammage = 1;

    public Rigidbody2D rb;

    [HideInInspector] public BoidManager manager;
    [HideInInspector] public Player joueur;

    public HealthBar healthBar;

    public void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody2D>();
        joueur = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(pv_max);
            healthBar.SetHealth(pv);
        }
    }

    void Update()
    {
        Vector3 v1 = Cohesion();
        Vector3 v2 = Separation();
        Vector3 v3 = Alignment();
        Vector3 v4 = (Vector3)rb.linearVelocity * innertie;
        Vector3 v5 = PlayerDirection();

        Vector3 velocity = v1 + v2 + v3 + v4 + v5;
        rb.linearVelocity = ((Vector2)velocity.normalized) * speed;

    }

    public override void dealDammage(int dammage)
    {
        base.dealDammage(dammage);

        if (healthBar != null)
        {
            healthBar.SetHealth(pv);
        }
    }

    public override void death()
    {
        manager.boids.Remove(this);
        Destroy(gameObject);
    }

    Vector3 PlayerDirection()
    {
        float d = Vector3.Distance(transform.position, joueur.transform.position);
        if (d < playerDistance)
        {
            return  (joueur.transform.position - transform.position).normalized * 0.5f;;
        }
        return Vector3.zero;
    }

    Vector3 Cohesion()
    {
        Vector3 center = Vector3.zero;
        int count = 0;

        foreach (Boid other in manager.boids)
        {
            if (other == this) continue;
            float d = Vector3.Distance(transform.position, other.transform.position);
            if (d < neighborDistance)
            {
                center += other.transform.position;
                count++;
            }
        }

        if (count > 0)
        {
            center /= count;
            return (center - transform.position).normalized * 0.5f;
        }
        return Vector3.zero;
    }

    Vector3 Separation()
    {
        Vector3 avoid = Vector3.zero;
        foreach (Boid other in manager.boids)
        {
            if (other == this) continue;
            float d = Vector3.Distance(transform.position, other.transform.position);
            if (d < separationDistance)
            {
                avoid += (transform.position - other.transform.position);
            }
        }
        return avoid.normalized;
    }

    Vector3 Alignment()
    {
        Vector3 avgVelocity = Vector3.zero;
        int count = 0;

        foreach (Boid other in manager.boids)
        {
            if (other == this) continue;
            float d = Vector3.Distance(transform.position, other.transform.position);
            if (d < neighborDistance)
            {
                avgVelocity += other.transform.forward;
                count++;
            }
        }

        if (count > 0)
        {
            avgVelocity /= count;
            return avgVelocity.normalized * 0.5f;
        }
        return Vector3.zero;
    }

    private void OnTriggerEnter2D(Collider2D collider) {
        Debug.Log("triger");
        if (collider.GetComponent<Player>() != null) {
            Debug.Log("player");
            Player p = collider.GetComponent<Player>();
            if (this.lastHit + this.hitCoolDown < Time.time)
            {
                p.dealDammage(this.dammage);
                this.lastHit = Time.time;
            }
        }
    }
}
