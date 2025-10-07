using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeWeaponBehavior : MonoBehaviour
{
    //CAMERA
    public float defaultAngleAjustment = 135;
    public Camera camera;
    private Animator animator;
    private float angle;
    private Vector2 direction;
    private PolygonCollider2D c;

    // FIN CAMERA

    // ARME
    [Header("Stats de l'arme")]
    public int damage = 10;
    public float attackRange = 1f;      // Rayon de l'attaque
    public LayerMask EnnemiLayer;        // Layer des ennemis
    public float cooldown = 3f;

    [Header("Direction du joueur")]
    public Transform playerTransform;   // Référence au joueur pour connaître sa position
    public Vector2 attackOffset = new Vector2(1f, 0f); // Décalage devant le joueur

    private float lastAttackTime;

    public Animator weaponAnimator; // modification

    // FIN ARME


    private void Start()
    {
        camera = Camera.main;
        animator = GetComponentInChildren<Animator>();
        c = GetComponent<PolygonCollider2D>();
    }


    void Update()
    {
        //CAMERA
        updateOrientation();

        //ARME
        Attack();
    }



    void updateOrientation()
    {
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldMousePosition = camera.ScreenToWorldPoint(mousePosition);
        direction = (Vector2)(worldMousePosition - transform.position);

        angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + defaultAngleAjustment);
    }

    void Attack() //modification
    {
        if (Time.time - lastAttackTime < cooldown) return;
        lastAttackTime = Time.time;

        //Lance l'animation via le trigger
        weaponAnimator.SetTrigger("Attack");

        //DoDamage();
    }

    public void DoDamage()//modification
    {
        // Calcul de la position de l'attaque en fonction de l'offset
        Vector2 attackPos = (Vector2)playerTransform.position + attackOffset;

        // Détection des ennemis dans le rayon
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPos, attackRange, EnnemiLayer);

        foreach (Collider2D hit in hitEnemies)
        {
            Ennemi Ennemi = hit.GetComponent<Ennemi>();
            if (Ennemi != null)
            {
                Ennemi.dealDammage(damage);
                Debug.Log("Attaque directionnelle sur " + Ennemi.name);
            }
        }
    }

    // Affiche le rayon d'attaque dans l'éditeur
    void OnDrawGizmosSelected()
    {
        if (playerTransform == null) return;

        Gizmos.color = Color.red;
        Vector2 attackPos = (Vector2)playerTransform.position + attackOffset;
        Gizmos.DrawWireSphere(attackPos, attackRange);
    }
    

    
}





