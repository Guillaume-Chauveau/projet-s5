using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

/////////////////////////////////
// Auteur : Simon LESIRE-OGREL //
/////////////////////////////////

public class MeleeWeapon : Weapon
{
    public float attackRange;
    public LayerMask EnnemiLayer;   
    private float lastAttackTime;
    public float nextTimeAttack;
    private WeaponEffect specialWeaponEffet;
    public Animator equippedWeaponAnimator; 
    public Camera camera;
    private float angle;
    private Vector2 direction;
    private PolygonCollider2D weaponCollider; 
    private bool isAttacking = false;
    
    public Ieffet effectOnHitPrefab; // prefab qui contient un composant dérivant de Ieffet (ex: effet_Brulure)
    public int effectStacks = 1;
    
    private void Start()
    {
        camera = Camera.main;
        lastAttackTime = Time.time;
        nextTimeAttack = 0;
        // lastAttackTime = -cooldown; // Astuce : permet d'attaquer dès le début du jeu        

        // Trouver le Collider sur le GameObject enfant.
        // GetComponentInChildren cherche le composant dans les enfants du Pivot.
        specialWeaponEffet = GetComponentInChildren<WeaponEffect>(); 

        weaponCollider = GetComponentInChildren<PolygonCollider2D>(); 
        equippedWeaponAnimator = GetComponentInChildren<Animator>();
        
        if (weaponCollider != null)
        {
            weaponCollider.isTrigger = true;
            weaponCollider.enabled = false; // désactivé par défaut.
        }
    }

    void Update()
    {
        updateOrientation();

        // On sépare la logique : Attaque automatique OU clic
        // Ici je garde votre logique automatique (appelé à chaque frame)
        if (CanAttack()) 
        {
            StartCoroutine(Attack());
        }

        updateOrientation();
    }

    // Cette fonction fait pointer l'arme sur la fonction.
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

    bool CanAttack()
    {
        // Si on attaque déjà OU si le cooldown n'est pas fini OU s'il n'y a pas d'animator.
        if (isAttacking || Time.time < nextTimeAttack || equippedWeaponAnimator == null)
        {
            return false;
        }
        return true;
    }

    IEnumerator Attack()
    {
        // Utilisation du cooldown du Pivot
        // if (Time.time - lastAttackTime < cooldown || equippedWeaponAnimator == null) return;
        // lastAttackTime = Time.time;

        // // Lance l'animation via l'Animator de l'ENFANT
        // equippedWeaponAnimator.SetTrigger("attack");

        // Vsi on est déjà en train d'attaquer on arrête tout de suite.
        //if (isAttacking) yield break;

        // Gestion du temps de recharge.
        if (Time.time < nextTimeAttack || equippedWeaponAnimator == null) yield break;
        
        // Empeche de relancer une attaque tant que celle-ci n'est pas finie
        isAttacking = true;

        // On lance l'animation
        equippedWeaponAnimator.SetTrigger("attack");

        yield return null;

        float animDuration = equippedWeaponAnimator.GetCurrentAnimatorStateInfo(0).length;

        float totalWaitTime = animDuration + cooldown;

        nextTimeAttack = Time.time + totalWaitTime;
        yield return new WaitForSeconds(animDuration);
        isAttacking = false;

    }

    public void DoDamage()
    {
        if (specialWeaponEffet != null)
        {
            specialWeaponEffet.damageValue = damage; // Récupère les dégâts.

            // On applique aux marteaux (et les lires magiques) l'effet élémentaire qui est asigné.
            specialWeaponEffet.effectPrefab = effectOnHitPrefab;
            specialWeaponEffet.effectStacks = effectStacks;
            specialWeaponEffet.LaunchImpact(); // lance la fonction de l'arme qui va gère la FACON dont seront fait les dégâts.
            
            // La zone d'impact est instantanée, le collider de mêlée est inutile/doit être désactivé.
            if (weaponCollider) weaponCollider.enabled = false; 
            return;
        }

        if (weaponCollider != null) weaponCollider.enabled = true;
    }

    public void EndDamage()
    {
        // Désactive le collider sur l'enfant.
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
        }
    }

    // Le OnTriggerEnter2D doit rester ici pour gérer les dégâts.
    // lorsque le collider de l'enfant touche un ennemi.
    public void OnTriggerEnter2D(Collider2D collision)
    {
        // On vérifie d'abord que l'objet en collision a le tag "Enemy" (très important!)
        if (collision.gameObject.CompareTag("Enemy"))
        {  
            // On essaie de récupérer le script Ennemi
            Ennemi ennemi = collision.gameObject.GetComponent<Ennemi>();
            
            // Si on arrive a récupéré le script 'ennemie.cs' du gameobject des ennemies
            if (ennemi != null)
            {
                // --- C'est ici que les dégâts sont appliqués ---
                ennemi.dealDammage(damage); 
                Debug.Log($"Coup porté sur {ennemi.name}! Dégâts infligés: {damage}");
            }
        }

        // Une exception pour les ennemies de type Boids.
        if (collision.gameObject.TryGetComponent(out Boid lesBoids))
        {
            lesBoids.dealDammage(damage); 
        }

        if (effectOnHitPrefab != null)
        {
            var manager = collision.gameObject.GetComponent<effetManager>();
            if (manager != null)
            {
                manager.AddEffect(effectOnHitPrefab, effectStacks); // Applique l'effet
            }
        }
    }
}