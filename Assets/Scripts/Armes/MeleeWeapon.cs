using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeWeapon : Weapon
{
    // --- Paramètres de l'arme ---
    public float attackRange;
    public LayerMask EnnemiLayer;
    private float lastAttackTime;
    // private HammerImpact hammerImpactScript;
    // private SnowBook snowBookScript;
    private WeaponEffect specialWeaponEffet;
    
    public Animator equippedWeaponAnimator; 
    
    // --- Partie arme qui suit le cursor ---
    public Camera camera;
    private float angle;
    private Vector2 direction;
    private PolygonCollider2D weaponCollider; 
    
    // public MeleeWeapon(string name, int level, int damage, int cooldown, float critical)
    // {
    //     this.name = name;
    //     this.level = level;
    //     this.damage = damage;
    //     this.cooldown = cooldown;
    //     this.critical = critical;
    // }

    private void Start()
    {
        camera = Camera.main;
        
        // Trouver le Collider sur le GameObject enfant.
        // GetComponentInChildren cherche le composant dans les enfants du Pivot.
        specialWeaponEffet = GetComponentInChildren<WeaponEffect>(); 

        weaponCollider = GetComponentInChildren<PolygonCollider2D>(); 
        equippedWeaponAnimator = GetComponentInChildren<Animator>();
        
        if (weaponCollider != null)
        {
            weaponCollider.isTrigger = true;
            weaponCollider.enabled = false; // désactivé par défaut
        }
    }


    void Update()
    {
        updateOrientation();
        Attack();
    }

    public override void addCooldown(float puissance)
    {
        // Permet d'attaquer immédiatement
        cooldown +=puissance;
    }


    // Cette fonction fait tourner le PIVOT (correct)
    void updateOrientation()
    {
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        mousePosition.z = -camera.transform.position.z;
        Vector3 worldMousePosition = camera.ScreenToWorldPoint(mousePosition);
        
        // La position du Pivot est utilisée comme point de référence
        direction = (Vector2)(worldMousePosition - transform.position);

        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        // Le -90 qui fonctionne : il tourne le Pivot pour que son Axe Y Local pointe vers le curseur
        transform.rotation = Quaternion.Euler(0, 0, angle); 
    }


void Attack()
{
    // Utilisation du cooldown du Pivot
    if (Time.time - lastAttackTime < cooldown || equippedWeaponAnimator == null) return;
    lastAttackTime = Time.time;

    // Lance l'animation via l'Animator de l'ENFANT
    equippedWeaponAnimator.SetTrigger("Attack");
}

public void DoDamage()
{
    if (specialWeaponEffet != null)
    {
        specialWeaponEffet.damageValue = damage; // Récupère les dégâts
        specialWeaponEffet.LaunchImpact(); // lance la fonction de l'arme qui va gère la FACON dont seront fait les dégâts
        
        // La zone d'impact est instantanée, le collider de mêlée est inutile/doit être désactivé
        if (weaponCollider) weaponCollider.enabled = false; 
        return;
    }

    if (weaponCollider != null) weaponCollider.enabled = true;
}

    public void EndDamage()
    {
        // Désactive le collider sur l'enfant
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
        }
    }

    // Le OnTriggerEnter2D doit rester ici pour gérer les dégâts 
    // lorsque le collider de l'enfant touche un ennemi.
    public void OnTriggerEnter2D(Collider2D collision)
    {
        // On vérifie d'abord que l'objet en collision a le tag "Enemy" (très important!)
        if (collision.gameObject.CompareTag("Enemy"))
        {  
            // On essaie de récupérer le script Ennemi
            Ennemi ennemi = collision.gameObject.GetComponent<Ennemi>();
            
            /*
            Ici et plus tard if ennemi == null alors ennemi.ennemi = collision.gameObject.GetComponent<Boss>();
            */
            
            // Si on arrive a récupéré le script 'ennemie.cs' du gameobject des ennemies
            if (ennemi != null)
            {
                // --- C'est ici que les dégâts sont appliqués ---
                ennemi.dealDammage(damage); 
                Debug.Log($"Coup porté sur {ennemi.name}! Dégâts infligés: {damage}");
            }
        }
    }
}