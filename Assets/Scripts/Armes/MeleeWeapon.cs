using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeWeapon : Weapon
{
    // --- Paramètres de l'arme ---
    public float attackRange;
    public LayerMask EnnemiLayer;
    private float lastAttackTime;

    private HammerImpact hammerImpactScript; // Pour avoir une référence sur le marteau.
    
    // NOUVELLE RÉFÉRENCE: L'Animator de l'arme équipée (la Lance Enfant)
    public Animator equippedWeaponAnimator; 
    
    // --- Audio ---
    private AudioSource audioSource; // Pour jouer les sons d'attaque
    public AudioClip attackSound; // Son d'attaque (peut être assigné dans l'inspecteur)
    
    // --- Partie arme qui suit le cursor ---
    public Camera camera;
    private float angle;
    private Vector2 direction;
    
    // RÉFÉRENCE AU COLLIDER DE L'ENFANT (Lance)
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

        // Vérifier si l'arme équipée a le script HammerImpact
        hammerImpactScript = GetComponentInChildren<HammerImpact>();
        
        // Initialiser l'AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }
        
        // 1. Trouver le Collider sur le GameObject enfant (la Lance)
        // 'GetComponentInChildren' cherche le composant dans les enfants du Pivot.
        weaponCollider = GetComponentInChildren<PolygonCollider2D>(); 

        // 2. Vérifier si l'Animator a été assigné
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
        
        // Jouer le son d'attaque
        PlayAttackSound();
    }

    public void DoDamage()
    {
        // Logique conditionnelle : Si le script du marteau est trouvé...
        if (hammerImpactScript != null)
        {
            // 1. Marteau : Transférer les dégâts et lancer l'impact de zone.
            hammerImpactScript.damageValue = damage; // Transfert des dégâts
            hammerImpactScript.LaunchImpact();
            
            // IMPORTANT : Désactiver le collider de la lance s'il était actif, car l'attaque est finie.
            if (weaponCollider != null) 
            {
                weaponCollider.enabled = false; 
            }
        }
        else
        {
            // 2. Autre arme, utiliser le collider de mêlée normal.
            if (weaponCollider != null)
            {
                weaponCollider.enabled = true;
                Debug.Log("Prêt à attaquer avec le collider !");
            }
        }
    }


    // public void DoDamage()
    // {
    //     // Logique conditionnelle : Si le script du marteau est trouvé...
    //     if (hammerImpactScript != null)
    //     {
    //         // 1. Marteau : Transférer les dégâts et lancer l'impact de zone.
    //         hammerImpactScript.damageValue = damage; // Transfert des dégâts
    //         hammerImpactScript.LaunchImpact();
            
    //         // IMPORTANT : Désactiver le collider de la lance s'il était actif, car l'attaque est finie.
    //         if (weaponCollider != null) 
    //         {
    //             weaponCollider.enabled = false; 
    //         }
    //     }
    //     else
    //     {
    //         // 2. Autre arme, utiliser le collider de mêlée normal.
    //         if (weaponCollider != null)
    //         {
    //             weaponCollider.enabled = true;
    //             Debug.Log("Prêt à attaquer avec le collider !");
    //         }
    //     }
    // }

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
        Debug.Log($"Collision détectée avec: {collision.gameObject.name}");
        
        // Première vérification: si l'objet a le tag "Enemy"
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // On essaie de récupérer le script Ennemi
            Ennemi Ennemi = collision.gameObject.GetComponent<Ennemi>();
            
            if (Ennemi != null)
            {
                // --- C'est ici que les dégâts sont appliqués ---
                Ennemi.dealDammage(damage); 
                
                Debug.Log($"Coup porté sur {Ennemi.name}! Dégâts infligés: {damage}");
                
                // Si vous ne voulez pas que le coup touche plusieurs ennemis, 
                // vous pouvez désactiver le collider immédiatement après le premier impact.
                // weaponCollider.enabled = false; 
                return; // On sort après avoir appliqué les dégâts
            }
        }
        // Deuxième vérification: si c'est une entité (inclut les Boids et autres ennemis sans tag "Enemy")
        Entity entity = collision.gameObject.GetComponent<Entity>();
        if (entity != null)
        {
            // Vérifier que ce n'est pas le joueur
            if (entity.GetComponent<Player>() == null)
            {
                // --- Appliquer les dégâts à l'entité ---
                entity.dealDammage(damage);
                
                Debug.Log($"Coup porté sur l'entité {entity.gameObject.name}! Dégâts infligés: {damage}");
                
                // Si vous ne voulez pas que le coup touche plusieurs ennemis, 
                // vous pouvez désactiver le collider immédiatement après le premier impact.
                // weaponCollider.enabled = false; 
            }
        }
    }
    
    private void PlayAttackSound()
    {
        if (audioSource != null && attackSound != null)
        {
            audioSource.PlayOneShot(attackSound);
        }
    }
    
    public void PlayAttackSoundPublic()
    {
        PlayAttackSound();
    }
}