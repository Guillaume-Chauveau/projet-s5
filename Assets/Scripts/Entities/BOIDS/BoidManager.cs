using UnityEngine;
using System.Collections.Generic;

public class BoidManager : Ennemi
{
    [Header("BOIDS")]
    public Boid boidPrefab;
    public int initialCount = 20;
    public float spawnRadius = 10f;
    public float spawnCooldown = 3f;
    private float lastSpawn = 0;
    public List<Boid> boids = new List<Boid>();

    void Start()
    {
        for (int i = 0; i < initialCount; i++)
            AddBoid();
    }

    public void AddBoid()
    {
        Vector3 pos = transform.position + Random.insideUnitSphere * spawnRadius;
        Boid newBoid = Instantiate(boidPrefab, pos, Quaternion.identity);
        newBoid.manager = this;
        boids.Add(newBoid);
    }

    public void Update()
    {
        if(lastSpawn + spawnCooldown < Time.time)
        {
            lastSpawn = Time.time;
            AddBoid();
        }
    }

    public void death()
    {
        GetComponent<LootBag>().InstantiateLoot(transform.position);
        GetComponent<LootBag>().InstantiateLoot(transform.position);

        if (boids != null)
        {
            foreach (Boid b in boids)
            {
                if (b != null)
                {
                    Boid boid = b.gameObject.GetComponent<Boid>();
                    boid.death();
                }
            }
        }

        Destroy(gameObject);
    }
}
