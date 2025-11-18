using UnityEngine;
using System.Collections.Generic;

public class BoidManager : MonoBehaviour
{
    public Boid boidPrefab;
    public int initialCount = 20;
    public float spawnRadius = 10f;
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

    void Update()
    {
        // Ex : appuie sur la touche espace pour ajouter un nouveau boid
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AddBoid();
        }
    }
}
