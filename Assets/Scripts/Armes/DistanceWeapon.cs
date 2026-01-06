using UnityEngine;
using UnityEngine.InputSystem;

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
        shootPoint = transform.Find("shootPoint");
        if (shootPoint == null)
        {
            Debug.LogError("ShootPoint not found! Please create an empty GameObject named 'shootPoint' as a child of the weapon.");
        }
        mainCamera = Camera.main;
        nextFireTime = 0;
        animator = GetComponent<Animator>();
        renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
        }
    }

    /*public DistanceWeapon(string name, int level, int damage, int cooldown, int bulletSpeed, float critical)
    {
        this.name = name;
        this.level = level;
        this.damage = damage;
        this.cooldown = cooldown;
        this.bulletSpeed = bulletSpeed;
        this.critical = critical;
    }*/

    void Update()
    {
        updateOrientation();
        if (Time.time >= nextFireTime)
        {
            if (renderer != null)
            {
                renderer.enabled = true;
            }
            attack();
            nextFireTime = Time.time + cooldown;
        }
        
    }

    public override void addCooldown(float puissance)
    {
        // Permet d'attaquer immédiatement
        cooldown +=puissance;
    }

    protected void updateOrientation()
    {
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        mousePosition.z = -mainCamera.transform.position.z;
        Vector3 worldMousePosition = mainCamera.ScreenToWorldPoint(mousePosition);
        direction = (Vector2)(worldMousePosition - transform.position);

        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + defaultAngleAjustment);
        
        angle = transform.eulerAngles.z;
        bool flip = angle > 90f && angle < 270f;

        Vector3 scale = transform.localScale;
        scale.y = flip ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        transform.localScale = scale;
    }

    public void attack()
    {
        
        Debug.Log("Shooting a bullet from " + shootPoint.position + " with speed " + bulletSpeed);
        
        GameObject bullet = GameObject.Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation * Quaternion.Euler(0, 0, bulletDefaultAngleAjustment));
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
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
            Debug.LogError("Bullet script not found on bullet prefab!");
        }
        if (rb != null)
        {
            rb.linearVelocity = shootPoint.right * bulletSpeed;
        }
        if (renderer != null)
        {
            renderer.enabled = false;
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
