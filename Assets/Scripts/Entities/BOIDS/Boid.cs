using UnityEngine;
using System.Collections.Generic;

public class Boid : MonoBehaviour
{
    public float speed = 5f;
    public float neighborDistance = 3f;
    public float separationDistance = 1f;

    public Rigidbody2D rb;

    [HideInInspector] public BoidManager manager;

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector3 v1 = Cohesion();
        Vector3 v2 = Separation();
        Vector3 v3 = Alignment();

        Vector3 velocity = v1 + v2 + v3 + rb.linearVelocity;
        rb.linearVelocity = ((Vector2)velocity.normalized) * speed;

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
}
