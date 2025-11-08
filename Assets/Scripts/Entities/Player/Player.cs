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

    public int expActuel;
    public int expMax;
    public int niveauActuel;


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

        GetComponent<PlayerHealth>().healthBar.SetMaxHealth(pv_max);
    }

    public override void dealDammage(int dammage)
    {
        base.dealDammage(dammage);
        GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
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