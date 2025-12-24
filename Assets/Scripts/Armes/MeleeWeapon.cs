using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeWeapon : Weapon
{
    // --- Paramètres de l'arme ---
    public float attackRange;
    public LayerMask EnnemiLayer;
    private float lastAttackTime;
    private HammerImpact hammerImpactScript;
    private SnowBook snowBookScript;
    
    public Animator equippedWeaponAnimator; 
    
    // --- Partie arme qui suit le cursor ---
    public Camera camera;
    private float angle;
    private Vector2 direction;
    private PolygonCollider2D weaponCollider; 
    
    public MeleeWeapon(string name, int level, int damage, int cooldown, float critical)
    {
        this.name = name;
        this.level = level;
        this.damage = damage;
        this.cooldown = cooldown;
        this.critical = critical;
    }

    private void Start()
    {
        camera = Camera.main;

        hammerImpactScript = GetComponentInChildren<HammerImpact>();
        snowBookScript= GetComponentInChildren<SnowBook>();
        
        // Trouver le Collider sur le GameObject enfant.
        // GetComponentInChildren cherche le composant dans les enfants du Pivot.
        weaponCollider = GetComponentInChildren<PolygonCollider2D>(); 

        // On vérifie si l'Animator a été assigné.
        if (equippedWeaponAnimator == null){
             // On suppose que l'Animator est aussi sur l'enfant, on essaie de le trouver
             equippedWeaponAnimator = GetComponentInChildren<Animator>();
             if (equippedWeaponAnimator == null){
                 Debug.LogError("L'Animator de l'arme équipée doit être assigné sur le Pivot ou trouvé sur l'enfant !");
             }
        }
        
        if (weaponCollider == null)
        {
            Debug.LogWarning("Aucun PolygonCollider2D trouvé sur l'arme !");
        }
        else{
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
    // 1. VÉRIFICATION DU MARTEAU
    if (hammerImpactScript != null)
    {
        hammerImpactScript.damageValue = damage;
        hammerImpactScript.LaunchImpact();
        
        // La zone d'impact est instantanée, le collider de mêlée est inutile/doit être désactivé
        if (weaponCollider) weaponCollider.enabled = false; 
    }
    // 2. VÉRIFICATION DU SNOWBOOK (Utilisation de ELSE IF pour l'exclusivité)
    else if (snowBookScript != null)
    {
        snowBookScript.damageValue = damage; 
        snowBookScript.LaunchImpact();
        
        // La zone d'impact est instantanée, le collider de mêlée est inutile/doit être désactivé
        if (weaponCollider) weaponCollider.enabled = false; 
    }
    // 3. ARMES PAR DÉFAUT (Lance, Épée) : Utilisées si aucune arme spécialisée n'est trouvée.
    else 
    {
        // Active le collider de mêlée normal (Lance, Épée...)
        if (weaponCollider != null)
        {
            weaponCollider.enabled = true;
            Debug.Log("Prêt à attaquer avec le collider !");
        }
    }
}

    public void EndDamage()
    {
        // Désactive le collider sur l'enfant
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
            Debug.Log("Collider désactivé — fin de l'attaque.");
        }
    }

    // Le OnTriggerEnter2D doit rester ici pour gérer les dégâts 
    // lorsque le collider de l'enfant touche un ennemi.
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO");
        // On vérifie d'abord que l'objet en collision a le tag "Enemy" (très important!)
        if (collision.gameObject.CompareTag("Enemy"))
        {  
            // On essaie de récupérer le script Ennemi
            Ennemi ennemi = collision.gameObject.GetComponent<Ennemi>();
            
            if (ennemi != null)
            {
                // --- C'est ici que les dégâts sont appliqués ---
                ennemi.dealDammage(damage); 
                
                Debug.Log($"Coup porté sur {ennemi.name}! Dégâts infligés: {damage}");
            }
        }
    }
}