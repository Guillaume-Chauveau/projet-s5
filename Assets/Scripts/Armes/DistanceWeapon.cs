using UnityEngine;
using UnityEngine.InputSystem;

// Code de Damien JEGOU
public class DistanceWeapon : Weapon
{
    // Variables for the stats of the weapon
    public int bulletSpeed;
    public Ieffet effectOnHitPrefab; // prefab qui contient un composant dérivant de Ieffet (ex: effet_Brulure)
    public int effectStacks = 1;
    public int nbRebonds;
    public bool useBulletDistance;
    public int bulletDistance;


    // Variables for functionning
    public Camera mainCamera;
    protected Transform shootPoint;
    public GameObject bulletPrefab;
    protected Animator animator;
    public float defaultAngleAjustment;
    public float bulletDefaultAngleAjustment;
    protected float angle;
    protected Vector2 direction;
    protected float nextFireTime;
    protected Renderer renderer;

    void Start()
    {
        shootPoint = transform.Find("shootPoint"); // On cherche un enfant nommé "shootPoint"
        if (shootPoint == null)
        {
            Debug.LogError("ShootPoint not found! Please create an empty GameObject named 'shootPoint' as a child of the weapon.");
        }
        mainCamera = Camera.main;
        nextFireTime = 0; // Permet d'attaquer immédiatement au début
        animator = GetComponent<Animator>(); // Récupérer l'Animator attaché à l'arme
        renderer = GetComponent<Renderer>();
        if(renderer == null)
        {
            if(bulletPrefab != null)
            {
                SpriteRenderer bulletSR = bulletPrefab.GetComponent<SpriteRenderer>();
                SpriteRenderer newRenderer = gameObject.AddComponent<SpriteRenderer>();
                newRenderer.sprite = bulletSR.sprite;
                renderer = newRenderer;
                renderer.enabled = false;
            }
        }
        
        // Si l'arme n'a pas de renderer on lui met celui de son projectile et le desactive
        if(renderer == null)
        {
            // 1. On vérifie d'abord si on a bien un prefab de balle assigné
            if (bulletPrefab != null)
            {
                // 2. On récupère le visuel (SpriteRenderer) du prefab de la balle
                SpriteRenderer bulletSr = bulletPrefab.GetComponent<SpriteRenderer>();
                
                if (bulletSr != null)
                {
                    // 3. On ajoute un nouveau SpriteRenderer sur l'arme via le code
                    SpriteRenderer newRenderer = gameObject.AddComponent<SpriteRenderer>();
                    
                    // 4. On copie le sprite de la balle sur ce nouveau renderer
                    newRenderer.sprite = bulletSr.sprite;
                    
                    // 5. On met à jour la variable de classe pour la suite du script
                    renderer = newRenderer;

                    // 6. Comme demandé, on le désactive immédiatement
                    renderer.enabled = false;
                }
            }
        }
    }

    

    void Update()
    {
        updateOrientation(); // Met à jour l'orientation de l'arme vers la souris
        if (Time.time >= nextFireTime)
        {
            
            attack();
            nextFireTime = Time.time + cooldown; // Met à jour le temps du prochain tir
        }
        
    }

    public override void addCooldown(float puissance) // fonction de Guillaume CHAUVEAU
    {
        // Ajoute du cooldown à l'arme
        cooldown +=puissance;
    }

    protected void updateOrientation()
    {
        // Calcule la direction vers la souris
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        mousePosition.z = -mainCamera.transform.position.z;
        Vector3 worldMousePosition = mainCamera.ScreenToWorldPoint(mousePosition);
        direction = (Vector2)(worldMousePosition - transform.position);
        // Calcule l'angle en degrés
        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // Applique la rotation à l'arme en prenant en compte l'ajustement par défaut
        transform.rotation = Quaternion.Euler(0, 0, angle + defaultAngleAjustment);
        
        // Gère le flip de l'arme en fonction de l'angle
        angle = transform.eulerAngles.z;
        bool flip = angle > 90f && angle < 270f;

        Vector3 scale = transform.localScale;
        scale.y = flip ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        transform.localScale = scale;
    }

    public void attack()
    {
        
        Debug.Log("Shooting a bullet from " + shootPoint.position + " with speed " + bulletSpeed);
        
        // Crée une instance de la balle
        GameObject bullet = GameObject.Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, bulletDefaultAngleAjustment));
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        Bullet bulletScript = bullet.GetComponent<Bullet>(); // Récupère le script Bullet attaché à la balle
        if (bulletScript != null)
        {
            // Configure les propriétés de la balle
            bulletScript.damage = damage;
            bulletScript.speed = bulletSpeed;
            bulletScript.direction = direction;
            if (effectOnHitPrefab != null)
            {
                bulletScript.effectOnHitPrefab = effectOnHitPrefab;
                bulletScript.effectStacks = effectStacks;
            }
            bulletScript.rebondsRestants = nbRebonds;
            bulletScript.useBulletDistance = useBulletDistance;
            bulletScript.bulletDistance = bulletDistance;
            
        }
        else
        {
            Debug.LogError("Bullet script not found on bullet prefab!"); // Message d'erreur si le script Bullet n'est pas trouvé
        }
        if (rb != null)
        {
            rb.linearVelocity = shootPoint.right * bulletSpeed; // Applique la vitesse à la balle
        }
        
    }


    
    protected override void ApplySpecializedWeaponStats(WeaponStats stats, bool overwriteExisting)
    {
        if (stats == null)
        {
            return;
        }

        if (overwriteExisting || bulletSpeed == 0)
        {
            bulletSpeed = stats.BulletSpeed;
        }

        if ((overwriteExisting || bulletPrefab == null) && stats.ProjectilePrefab != null)
        {
            bulletPrefab = stats.ProjectilePrefab;
        }
    }
    
}
