using UnityEngine;

public class Ennemi : Entity
{
    public int degats_base = 10;
    public float porteeAttaque_base = 1.5f;
    public float delaiAttaque_base = 5;

    public int degats;
    public float porteeAttaque;
    public float delaiAttaque;
    public float distanceDetection = 500000;
    public string nom = "";
    private Animator animator;
    private SpriteRenderer sprite;

    [HideInInspector] public Transform joueur;
    [HideInInspector] public float tempsDerniereAttaque = 0f;
    [HideInInspector] public AIAgent agent;

    public EnnemiState etatActuel;

    public new void Start()
    {
        base.Start();
     
        if (data is EnnemiData)
        {
            EnnemiData Edata  = (EnnemiData)data;
            degats_base = Edata.degats_base;
            porteeAttaque_base = Edata.porteeAttaque_base;
            delaiAttaque_base = Edata.delaiAttaque_base;
            distanceDetection = Edata.distanceDetection;
            nom = Edata.nom;   
        }

        degats = degats_base;
        porteeAttaque = porteeAttaque_base;
        delaiAttaque = delaiAttaque_base;

     
        joueur = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (joueur == null)
            Debug.LogError("Aucun objet avec le Tag 'Player' trouvé !");
        agent = GetComponent<AIAgent>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        ChangerEtat(new EnnemiIdleState(this));
    }

    public void Update()
    {
        if (etatActuel != null)
            etatActuel.Update();
    }


    public void ChangerEtat(EnnemiState nouvelEtat)
    {
        if (etatActuel != null)
            etatActuel.Exit();

        etatActuel = nouvelEtat;
        Debug.Log("etatActuel " + etatActuel);
        if (etatActuel != null)
        {
            etatActuel.Enter();
            Debug.Log("etatActuel " + etatActuel);
        }
    }

    public void JouerAnimation(string etat)
    {
        if (animator == null) return;

        // Exemple : "Gobelin_Idle", "Gobelin_Attack", "Squelette_Dead" ...
        string animationName = nom + "_" + etat;
        Debug.Log(animationName);

        animator.Play(animationName,0);
    }
    public void dealDammage(int dammage)
    {
        
        base.dealDammage(dammage);
        this.JouerAnimation("Hurt");
    }

    public void FlipVersJoueur()
    {
        if (joueur == null) return;

        // Si le joueur est à gauche → flip X = true, sinon false
        this.sprite.flipX = (joueur.position.x < transform.position.x);
        
    }
}