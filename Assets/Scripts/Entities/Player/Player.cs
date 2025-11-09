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

    [Header("Fusion d'armes")]
    public KeyCode fusionKey = KeyCode.F;
    public GameObject ak47Prefab; 

    public void Start()
    {
        base.Start();
        tr = transform;
        rb = GetComponent<Rigidbody2D>();
        ps = GetComponent<ParticleSystem>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        stateMachine = new PlayerStateMachine(this);
    }

    public override void dealDammage(int dammage)
    {
        base.dealDammage(dammage);
        GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
    }

    public override void Update()
    {
        base.Update();
        // Vérifie si le joueur appuie sur la touche de fusion
        if (Input.GetKeyDown(fusionKey))
        {
            CheckAndFuseWeapons();
        }
    }
    private void CheckAndFuseWeapons()
    {
        // Cherche les armes requises parmi les enfants du joueur
        Bow bow = GetComponentInChildren<Bow>();
        Fireball fireball = GetComponentInChildren<Fireball>();

        if (bow != null && fireball != null)
        {
            // Mémorise la position de l'une des armes pour placer l'AK47
            Vector3 weaponPosition = bow.transform.position;
            Quaternion weaponRotation = bow.transform.rotation;

            // Détruit les deux armes
            Destroy(bow.gameObject);
            Destroy(fireball.gameObject);

            // Instancie l'AK47
            if (ak47Prefab != null)
            {
                GameObject ak47 = Instantiate(ak47Prefab, weaponPosition, weaponRotation);
                ak47.transform.SetParent(transform, true);
                Debug.Log("Armes fusionnées ! Bow + Fireball -> AK47");
            }
            else
            {
                Debug.LogError("AK47Prefab non assigné dans l'Inspector du Player!");
            }
        }
    }
}