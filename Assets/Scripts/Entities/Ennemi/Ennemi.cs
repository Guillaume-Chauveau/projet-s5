using UnityEngine;

public class Ennemi : Entity
{
    public int degats = 10;
    public float porteeAttaque = 1.5f;
    public float delaiAttaque = 5;
    public float distanceDetection = 500000;
    public string nom = "";
    private Animator animator;


    [HideInInspector] public Transform joueur;
    [HideInInspector] public float tempsDerniereAttaque = 0f;
    [HideInInspector] public AIAgent agent;

    private IState etatActuel;

    public new void Start()
    {
        base.Start();
        joueur = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (joueur == null)
            Debug.LogError("Aucun objet avec le Tag 'Player' trouvé !");
        agent = GetComponent<AIAgent>();
        animator = GetComponent<Animator>();
        ChangerEtat(new IdleState());
    }

    public void Update()
    {
        if (etatActuel != null)
            etatActuel.Update(this);
    }


    public void ChangerEtat(IState nouvelEtat)
    {
        if (etatActuel != null)
            etatActuel.Exit(this);

        etatActuel = nouvelEtat;
        Debug.Log("etatActuel " + etatActuel);
        if (etatActuel != null)
        {
            etatActuel.Enter(this);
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
        if (joueur.position.x < transform.position.x)
        {
            transform.localScale = new Vector3(-8, 8,8); // Flip vers la gauche
        }
        else
        {
            transform.localScale = new Vector3(8, 8,8); // Vers la droite
        }
    }
}