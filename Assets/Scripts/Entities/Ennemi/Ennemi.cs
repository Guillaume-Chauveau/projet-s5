/**
 * -------------------------------------------------------------
 * Auteur : Ethan et Guillaume
 * -------------------------------------------------------------
 */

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
    
    public AudioClip sonDeMort;

    public GameObject bulletPrefab; 

    /*
    [Header("Centralized Stats")]
    [SerializeField]
    private EnemyStats enemyStatsDefinition;

    [SerializeField]
    private bool applyEnemyStatsOnStart;
    */
    
    private Animator animator;
    private SpriteRenderer sprite;

    [HideInInspector] public Player joueur;
    [HideInInspector] public float tempsDerniereAttaque = 0f;
    [HideInInspector] public AIAgent agent;

    public EnnemiState etatActuel;

    public HealthBar healthBar;

    void Awake()
    {
        GameObject balise = GameObject.FindGameObjectWithTag("BaliseLevel");   
        if (balise == null)
        {
            Destroy(gameObject);
        }
    }    

    public new void Start()
    {
        base.Start();

        if (data is EnnemiData legacyData)
        {
            ApplyLegacyEnemyData(legacyData, true);
        }
        /*
        if (applyEnemyStatsOnStart && enemyStatsDefinition != null)
        {
            ApplyCharacterStats(enemyStatsDefinition, true);
        }
        */

        RefreshRuntimeStats();

        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
        {
            joueur = playerGO.GetComponent<Player>();
            if (joueur == null)
                Debug.LogError("Le GameObject Player existe mais n'a pas de composant Player !");
        }
        else
        {
            Debug.LogError("Aucun objet avec le Tag 'Player' trouvé !");
        }
        agent = GetComponent<AIAgent>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        ChangerEtat(new EnnemiIdleState(this));

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(pv_max);
            healthBar.SetHealth(pv);
        }
    }

    public void Update()
    {
        //joueur = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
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
        string animationName = etat;
        Debug.Log(animationName);

        animator.Play(animationName,0);
    }

    public void JouerAnimationAfter(string etat, string old_etat)
    {
        if (animator == null) return;

        // Exemple : "Gobelin_Idle", "Gobelin_Attack", "Squelette_Dead" ...
        string animationName = etat;
        string oldAnimationName = old_etat;


        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        // Vérifie si l'animation "Animation1" est terminée (normalizedTime >= 1)
        if (state.IsName("oldAnimationName") && state.normalizedTime >= 1f) {
            // Lancer la prochaine animation seulement après la fin de la précédente
            animator.Play("animationName");
        }
    }




    public void Freeze(float duration)
    {
        ChangerEtat(new EnnemiFrozenState(this, duration));
    }

    public override void dealDammage(int dammage)
    {
        if(dammage >= pv|| pv<=0)
        {
            this.death();
        }
        else
        {
            base.dealDammage(dammage);
            this.JouerAnimation("Hurt");
        }

        if (healthBar != null)
        {
            healthBar.SetHealth(pv);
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

    public override void death()
    {
        if (effetManager != null)
        {
            effetManager.RemoveAllEffects();
        }

        GetComponent<LootBag>().InstantiateLoot(transform.position);

        if (sonDeMort != null)
        {
            PlaySound2D(sonDeMort, 1.0f);
        }

        if (sprite != null) sprite.enabled = false;
        if (GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false;
        
        if (healthBar != null) healthBar.gameObject.SetActive(false);

        etatActuel = null;

        float delaiDestruction = (sonDeMort != null) ? sonDeMort.length : 0.1f;
        Destroy(gameObject, delaiDestruction);
    }

    private void PlaySound2D(AudioClip clip, float volume)
    {
        GameObject tempGO = new GameObject("TempAudio_" + clip.name);
        AudioSource audioSource = tempGO.AddComponent<AudioSource>();
        
        // Configuration pour un son 2D
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.spatialBlend = 0f; // 0 = 2D, 1 = 3D
        audioSource.playOnAwake = false;
        
        audioSource.Play();
        
        // Détruit le GameObject temporaire après la lecture
        Destroy(tempGO, clip.length);
    }

    /*

    protected override void ApplyExtendedCharacterStats(CharacterStats stats, bool overwriteExisting)
    {
        base.ApplyExtendedCharacterStats(stats, overwriteExisting);

        var enemyStats = stats as EnemyStats;
        if (enemyStats == null)
        {
            return;
        }

        enemyStatsDefinition = enemyStats;

        if (enemyStats.LegacyEnemyData != null)
        {
            ApplyLegacyEnemyData(enemyStats.LegacyEnemyData, overwriteExisting);
        }

        if (overwriteExisting || degats_base == 0)
        {
            degats_base = enemyStats.BaseDamage;
        }

        if (overwriteExisting || Mathf.Approximately(porteeAttaque_base, 0f))
        {
            porteeAttaque_base = enemyStats.AttackRange;
        }

        if (overwriteExisting || Mathf.Approximately(porteeFuite_base, 0f))
        {
            porteeFuite_base = enemyStats.FleeRange;
        }

        if (overwriteExisting || Mathf.Approximately(delaiAttaque_base, 0f))
        {
            delaiAttaque_base = enemyStats.AttackDelay;
        }

        if (overwriteExisting || distanceDetection <= 0f)
        {
            distanceDetection = enemyStats.DetectionDistance;
        }

        if ((overwriteExisting || string.IsNullOrEmpty(nom)) && !string.IsNullOrEmpty(enemyStats.DisplayName))
        {
            nom = enemyStats.DisplayName;
        }

        if ((overwriteExisting || bulletPrefab == null) && enemyStats.BulletPrefab != null)
        {
            bulletPrefab = enemyStats.BulletPrefab;
        }

        RefreshRuntimeStats();
    }

    */

    private void ApplyLegacyEnemyData(EnnemiData legacyData, bool overwriteExisting)
    {
        if (legacyData == null)
        {
            return;
        }

        if (overwriteExisting || degats_base == 0)
        {
            degats_base = legacyData.degats_base;
        }

        if (overwriteExisting || Mathf.Approximately(porteeAttaque_base, 0f))
        {
            porteeAttaque_base = legacyData.porteeAttaque_base;
        }

        if (overwriteExisting || Mathf.Approximately(porteeFuite_base, 0f))
        {
            porteeFuite_base = legacyData.porteeFuite_base;
        }

        if (overwriteExisting || Mathf.Approximately(delaiAttaque_base, 0f))
        {
            delaiAttaque_base = legacyData.delaiAttaque_base;
        }

        if (overwriteExisting || distanceDetection <= 0f)
        {
            distanceDetection = legacyData.distanceDetection;
        }

        if ((overwriteExisting || string.IsNullOrEmpty(nom)) && !string.IsNullOrEmpty(legacyData.nom))
        {
            nom = legacyData.nom;
        }

        if ((overwriteExisting || bulletPrefab == null) && legacyData.bulletPrefab != null)
        {
            bulletPrefab = legacyData.bulletPrefab;
        }
    }

    private void RefreshRuntimeStats()
    {
        degats = degats_base;
        porteeAttaque = porteeAttaque_base;
        delaiAttaque = delaiAttaque_base;
        porteeFuite = porteeFuite_base;
    }

/*

#if UNITY_EDITOR
    [ContextMenu("Apply Centralized Enemy Stats (Editor)")]
    private void ApplyEnemyStatsFromContext()
    {
        if (enemyStatsDefinition != null)
        {
            ApplyCharacterStats(enemyStatsDefinition, true);
        }
    }
#endif
*/

}