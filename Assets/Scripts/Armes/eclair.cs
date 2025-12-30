using UnityEngine;
using UnityEngine.Tilemaps;

// Code de Damien JEGOU 

public class Eclair : Bullet
{
    private Animator animator;
    /*[Header("Effet � appliquer au contact (optionnel)")]
    public Ieffet effectOnHitPrefab; // prefab qui contient un composant d�rivant de Ieffet (ex: effet_Brulure)
    public int effectStacks = 1;
    public GameObject nextCible;
    public GameObject actualCible;
    public int rebondsRestants = 3;*/
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        c1 = GetComponent<PolygonCollider2D>();
        rb = GetComponent<Rigidbody2D>();

        // Lancer l'animation de la boule de feu
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(nextCible == null)
        {
            rb.linearVelocity = direction.normalized * speed;
        }
        else
        {
            Vector2 directionToCible = (nextCible.transform.position - transform.position).normalized;
            rb.linearVelocity = directionToCible * speed;
            float angle = Mathf.Atan2(directionToCible.y, directionToCible.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // V?rifie si l'objet entrant en collision a bien le tag "ennemy"
        if (collision.gameObject.CompareTag("Enemy"))
        {

            Ennemi Ennemi = collision.gameObject.GetComponent<Ennemi>();
            if (Ennemi != null)
            {
                Debug.Log("Collision avec un ennemi !");
                actualCible = collision.gameObject;
                Ennemi.dealDammage(damage); // applique les degats
                // applique un effet (ex: brulure) si configur�
                var manager = collision.gameObject.GetComponent<effetManager>();
                if (manager != null && effectOnHitPrefab != null)
                {
                    manager.AddEffect(effectOnHitPrefab, effectStacks);
                    Debug.Log(collision.gameObject.name + " re�oit l'effet '" + effectOnHitPrefab.nom + "' x" + effectStacks + " (projectile)");
                }
                if(rebondsRestants > 0)
                {
                    Debug.Log("Rebond vers une nouvelle cible ! il y a " + rebondsRestants + " rebonds");
                    rebond();
                }
                else
                {
                    Destroy(gameObject);
                }
                    
            }
        }
        else if (collision.GetComponent<TilemapCollider2D>() != null)
        {
            Debug.Log("Collision avec un obstacle !");
            Destroy(gameObject); // D?truit le projectile sans appliquer de d?g?ts
        }
    }


    GameObject EnnemisPlusProche()
    {
        // Renvoie un tableau contenant tous les objets actifs avec le tag "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if(enemies.Length == 0)
        {
            Debug.Log("Aucun ennemi trouv�.");
            return null;
        }

        if(enemies.Length == 0)
        {
            return null;
        }
        if(enemies[0] == actualCible && enemies.Length == 1)
        {
            return null;
        }else if(enemies[0] == actualCible)
        {
            enemies[0] = enemies[1];
        }
        GameObject closestEnemy = enemies[0];

        for (int i = 1; i < enemies.Length; i++)
        {
            float currentDistance = Vector3.Distance(transform.position, closestEnemy.transform.position);
            float newDistance = Vector3.Distance(transform.position, enemies[i].transform.position);
            if (newDistance < currentDistance & enemies[i] != actualCible)
            {
                closestEnemy = enemies[i];
            }
        }

        return closestEnemy;
    }

    private void rebond() {
        // TO DO chercher l'ennemi le plus proche et envoyer l'eclair vers lui
        nextCible = EnnemisPlusProche();
        if (nextCible == null)
        {
            Destroy(gameObject);
            return;
        }
        rebondsRestants -= 1;
    }
}
