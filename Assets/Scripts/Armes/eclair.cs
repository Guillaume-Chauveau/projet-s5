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

            Entity Ennemi = collision.gameObject.GetComponent<Entity>();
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
        if (enemies == null || enemies.Length == 0) // Aucun ennemi trouvé
        {
            Debug.Log("Aucun ennemi trouvé.");
            return null;
        }

        if(enemies.Length == 0) // Un seul ennemi trouvé
        {
            if (enemies[0] == actualCible) return null; // Si c'est l'ennemi actuel, on ne peut pas rebondir dessus
            return enemies[0];
        }

        // Cherche l'ennemi le plus proche qui n'est pas la cible actuelle
        GameObject closestEnemy = null;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == actualCible) continue;
            if (enemies[i] == null) continue;
            float d = Vector3.Distance(transform.position, enemies[i].transform.position);
            if (d < bestDistance)
            {
                bestDistance = d;
                closestEnemy = enemies[i];
            }
        }

        return closestEnemy;
    }

    private void rebond() {
        // Gère le rebond vers la prochaine cible
        nextCible = EnnemisPlusProche();
        if (nextCible == null) // Pas de cible trouvée
        {
            Destroy(gameObject);
            return;
        }
        rebondsRestants -= 1; // Décrémente le nombre de rebonds restants
    }
}
