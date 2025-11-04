using UnityEngine;

public class Ennemi : Entity
{
    public int degats_base = 10;
    public float porteeAttaque_base = 1.5f;
    public float porteeFuite_base = 0;
    public float delaiAttaque_base = 5;

    public int degats;
    public float porteeAttaque;
    public float porteeFuite;
    public float delaiAttaque;
    public float distanceDetection = 500000;
    public string nom = "";
    
    public GameObject bulletPrefab; 
    
    private Animator animator;
    private SpriteRenderer sprite;

    [HideInInspector] public Player joueur;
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
            porteeFuite_base = Edata.porteeFuite_base;
            nom = Edata.nom;   

            bulletPrefab = Edata.bulletPrefab;
        }

        degats = degats_base;
        porteeAttaque = porteeAttaque_base;
        delaiAttaque = delaiAttaque_base;
        porteeFuite = porteeFuite_base;

     
        joueur = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();;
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

    public void JouerAnimationAfter(string etat, string old_etat)
    {
        if (animator == null) return;

        // Exemple : "Gobelin_Idle", "Gobelin_Attack", "Squelette_Dead" ...
        string animationName = nom + "_" + etat;
        string oldAnimationName = nom + "_" + old_etat;


        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        // Vérifie si l'animation "Animation1" est terminée (normalizedTime >= 1)
        if (state.IsName("oldAnimationName") && state.normalizedTime >= 1f) {
            // Lancer la prochaine animation seulement après la fin de la précédente
            animator.Play("animationName");
        }
    }



    public void dealDammage(int dammage)
    {
        if(dammage >= pv)
        {
            this.death();
        }
        else
        {
            base.dealDammage(dammage);
            this.JouerAnimation("Hurt");
        }
    }

    public void FlipVersJoueur(bool ok)
    {
        if (joueur == null) return;

        // Si le joueur est à gauche → flip X = true, sinon false
        if(ok){
            this.sprite.flipX = (joueur.transform.position.x < transform.position.x);
        }
        else{
            this.sprite.flipX = (joueur.transform.position.x > transform.position.x);
        }
        
        
    }

    public void death()
    {
        Destroy(gameObject);
    } 
}