using UnityEngine;

public class Player : Entity
{

    public Transform tr;
    public Rigidbody2D rb;
    public ParticleSystem ps;
    public Animator animator;
    public SpriteRenderer sprite;

    public float lastDash = 0;
    public float dashCoolDown = 0.25f;


    [Header("Expérience")]
    public int expActuel;
    public int expMax;
    public int niveauActuel;

    [Header("Fusion d'armes")]
    public KeyCode fusionKey = KeyCode.F;
    public GameObject ak47Prefab;

    public static Player instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Il y a plus d'une instance du joueur dans la scène");
            return;
        }

        instance = this;
    }

    public void Start()
    {
        base.Start();
        tr = transform;
        rb = GetComponent<Rigidbody2D>();
        ps = GetComponent<ParticleSystem>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        stateMachine = new PlayerStateMachine(this);

        expActuel = 0;
        expMax = 60;
        niveauActuel = 1;

        if (GetComponent<PlayerHealth>() != null)
        {
            GetComponent<PlayerHealth>().healthBar.SetMaxHealth(pv_max);
        }
    }

    public override void dealDammage(int dammage)
    {
        base.dealDammage(dammage);
        if (GetComponent<PlayerHealth>() != null)
        {
            GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
        }

    }

    public override void healDammage(int heal)
    {
        base.healDammage(heal);
        if (GetComponent<PlayerHealth>() != null) { 
        GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
        }

    }

    public override void dealDammageMalus(int damage)
    {
        base.dealDammageMalus(damage);
        if (GetComponent<PlayerHealth>() != null)
        {
            GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
        }
    }
    public override void addDef(int bonusDef)
    {
        base.addDef(bonusDef);
    }

    public override void addSpeed(float bonusSpeed)
    {
        base.addSpeed(bonusSpeed);
    }

    public override void replenishStamina(float bonusStamina)
    {
        base.replenishStamina(bonusStamina);
    }

    public override void addLuck(int bonusLuck)
    {
        base.addLuck(bonusLuck);
    }

    public override void death()
    {
        // retire les effet a la mort
        if (effetManager != null)
        {
            effetManager.RemoveAllEffects();
        }

        GameOverManager.instance.OnPlayerDeath();
    }

    // a suprimé après la démo car fixe temporaire en abasance d'intreface pour les fusion
    public override void Update()
    {
        base.Update();
        // Vérifie si le joueur appuie sur la touche de fusion
        if (Input.GetKeyDown(fusionKey))
        {
            Debug.Log("CheckAndFuseWeapons");
            CheckAndFuseWeapons();
        }
    }

    private void CheckAndFuseWeapons()
    {
    // Cherche les armes (inclut les enfants inactifs) et vérifie qu'elles sont actives
    Bow bow = GetComponentInChildren<Bow>(true);
    // Le FireballShooter prefab n'a pas de classe FireballShooter; il dérive de DistanceWeapon.
    // Récupère le premier DistanceWeapon qui n'est pas le Bow (s'il existe)
    DistanceWeapon fireballWeapon = null;
    DistanceWeapon[] distWeapons = GetComponentsInChildren<DistanceWeapon>(true);
    foreach (var w in distWeapons)
    {
        if (w != null && w.GetComponent<Bow>() == null)
        {
            fireballWeapon = w;
            break;
        }
    }

    if (bow != null && bow.gameObject.activeInHierarchy && fireballWeapon != null && fireballWeapon.gameObject.activeInHierarchy)
        {
            // Mémorise la position de l'une des armes pour placer l'AK47
            Vector3 weaponPosition = bow.transform.position;
            Quaternion weaponRotation = bow.transform.rotation;

            // Détruit les deux armes
            Destroy(bow.gameObject);
            Destroy(fireballWeapon.gameObject);

            // Instancie l'AK47
            if (ak47Prefab != null)
            {
                // Instancie l'AK47 et le colle au joueur
                GameObject ak47 = Instantiate(ak47Prefab);
                Transform parent = tr;
                ak47.transform.SetParent(parent, false);
                // Snap local transform so it's fixed to the mount
                ak47.transform.localPosition = Vector3.zero;
                ak47.transform.localRotation = Quaternion.identity;

                Debug.Log("Armes fusionnées ! Bow + Fireball -> AK47 (fixe au joueur)");
            }
            else
            {
                //Debug.LogError("AK47Prefab non assigné dans l'Inspector du Player!");
            }
        }
        else{
            //Debug.Log("Pas d'arc et boulle de feu");
        }
        
    }
    private void recupExp(int expRecup) {
        if ((expActuel + expRecup) >= expMax) {
            niveauActuel += 1;
            expActuel = (expActuel + expRecup) - expMax;
            expMax += expMax / 2;
        } else {
            expActuel += expRecup;
        }
    }

    private void OnTriggerEnter2D(Collider2D collider) {
        if (collider.GetComponent<ExpPetit>() != null) {
            recupExp(10);
            Destroy(collider.gameObject);
        }

        if (collider.GetComponent<ExpMoyen>() != null) {
            recupExp(20);
            Destroy(collider.gameObject);
        }

        if (collider.GetComponent<ExpGros>() != null) {
            recupExp(30);
            Destroy(collider.gameObject);
        }

        if (collider.GetComponent<Pickable>() != null) {
            
            Pickable obj = collider.gameObject.GetComponent<Pickable>();// à assigner dans l’inspecteur

            // Instanciation de l’enfant
            GameObject nouvelEnfant = Instantiate(obj.Prefab);

            // Définir le parent du nouvel objet
            nouvelEnfant.transform.SetParent(tr);

            // Optionnel : réinitialiser la position locale
            nouvelEnfant.transform.position = tr.position;
            nouvelEnfant.transform.rotation = tr.rotation;

            Destroy(collider.gameObject);
        }
    }
}