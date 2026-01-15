/**
 * -------------------------------------------------------------
 * Auteur : Ethan Guillot
 * Contributeur : Christophe Sossou (Système d'exp et intéractions avec les objets dropables (OnTriggerEnter2D))
 * -------------------------------------------------------------
 */

using UnityEngine;

public class Player : Entity
{

    public static Player Instance;

    [Header("Player objects")]
    public Transform tr;
    public Rigidbody2D rb;
    public ParticleSystem ps;
    public Animator animator;
    public SpriteRenderer sprite;

    public StaminaBar staminaBar;
    
    public CameraShake camShake;

    public LevelUpGestionnaireScript UILevelUp;

    public GameObject weapons;

    [Header("Dash states")]

    public float lastDash = 0;
    public float dashCoolDown = 0.25f;

    [Header("Save Data")]

    public PlayerSaveData saveData;

    [Header("Expérience")]

    public int expActuel = 0;
    public int expMax = 100;
    public int niveauActuel = 0;
    
    private PlayerExperience playerExperience;

    public bool invincibility = false;

    void Awake()
    {

        // Empêche les duplicatas au changement de scène

        GameObject balise = GameObject.FindGameObjectWithTag("BaliseLevel");
        GameObject balise2 = GameObject.FindGameObjectWithTag("BaliseStart");
        GameObject balise3 = GameObject.FindGameObjectWithTag("BaliseShop");
        if (balise == null && balise2 == null && balise3 == null)
        {
            Instance = null;
            Destroy(gameObject);
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
    }    

    public void Start()
    {
        base.Start();

        loadSave();

        tr = transform;
        rb = GetComponent<Rigidbody2D>();
        ps = GetComponent<ParticleSystem>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();

        playerExperience = GetComponent<PlayerExperience>();

        stateMachine = new PlayerStateMachine(this);

        weapons = GameObject.FindGameObjectWithTag("weaponsList");

        if (GetComponent<PlayerHealth>() != null)
        {
            PlayerHealth ph = GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.healthBar.SetMaxHealth(pv_max);
            }
        }

        if (staminaBar != null)
        {
            staminaBar.SetMaxStamina(stamina_max);
        }

        // Weapon Selection Logic
        if (GameSession.Instance != null)
        {
            if (GameSession.Instance.selectedWeapon != null)
            {
                Debug.Log($"[Player] Spawning weapon: {GameSession.Instance.selectedWeapon.weaponName}");
                GameObject weaponPrefab = GameSession.Instance.selectedWeapon.weaponPrefab;
                if (weaponPrefab != null)
                {
                    GameObject weaponInstance = Instantiate(weaponPrefab, weapons.transform);
                    weaponInstance.transform.localPosition = Vector3.zero;
                    weaponInstance.transform.localScale = GameSession.Instance.selectedWeapon.spawnScale;
                    
                }
                else
                {
                    Debug.LogError("[Player] Selected weapon prefab is NULL!");
                }
            }
            else
            {
                Debug.LogWarning("[Player] No weapon selected in GameSession.");
            }
        }
        else
        {
            Debug.LogWarning("[Player] GameSession Instance is NULL.");
        }

        PositionnerEnCercle();

        if (playerExperience != null) playerExperience.SetExp(expActuel);
        if (playerExperience != null) playerExperience.SetExpToLevel(expMax);
        if (playerExperience != null) playerExperience.SetLevel(niveauActuel);
    }

    public override void dealDammage(int dammage)
    {
        if (!invincibility){
            int rand = UnityEngine.Random.Range(0, 100);
            if (Mathf.Min(luck, 50) <= rand){
                base.dealDammage(dammage);
                if (GetComponent<PlayerHealth>() != null)
                {
                    GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
                }
            }
        }
        Debug.Log("shake");
        if (camShake != null)
        {
            camShake.TriggerShake(0.10f, 0.1f);
        }
    }

    public override void dealDammageItem(int dammage)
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
        Debug.Log("shake");
        if (camShake != null)
        {
            camShake.TriggerShake(0.10f, 0.1f);
        }
    }

    public override void dealPoisonDammage(int dammage)
    {
        if (!invincibility){
            base.dealPoisonDammage(dammage);
            GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
        }
        Debug.Log("shake");
        if (camShake != null)
        {
            camShake.TriggerShake(0.10f, 0.1f);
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

    public override void changePoisonReduction(int poisonNulifie)
    {
        base.changePoisonReduction(poisonNulifie);
    }

    public override void heal(int healAmount)
    {
        base.heal(healAmount);
        GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
    }

    public override void death()
    {

        // retire les effet a la mort
        if (effetManager != null)
        {
            effetManager.RemoveAllEffects();
        }

        GameOverManager.instance.OnPlayerDeath();
        loadSave();
        
    }

    // a suprimé après la démo car fixe temporaire en abasance d'intreface pour les fusion
    public override void Update()
    {
        GameObject balise = GameObject.FindGameObjectWithTag("BaliseLevel");
        GameObject balise2 = GameObject.FindGameObjectWithTag("BaliseStart");
        GameObject balise3 = GameObject.FindGameObjectWithTag("BaliseShop");
        if (balise == null && balise2 == null && balise3 == null)
        {
            Instance = null;
            Destroy(gameObject);
        }


        base.Update();

        if (staminaBar != null)
        {
            staminaBar.SetStamina(stamina);
        }

    }

    public void recupExp(int expRecup) {
        if ((expActuel + expRecup) >= expMax) {
            niveauActuel += 1;
            expActuel = (expActuel + expRecup) - expMax;
            expMax += expMax / 2;

            //temp loot systeme
            //LootWeapon();
            UILevelUp.Activate();
            if (playerExperience != null) playerExperience.SetExp(expActuel);
            if (playerExperience != null) playerExperience.SetExpToLevel(expMax);
            if (playerExperience != null) playerExperience.SetLevel(niveauActuel);

        } else {
            expActuel += expRecup;
            if (playerExperience != null) playerExperience.SetExp(expActuel);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider) {
        if (collider.GetComponent<LootItem>() != null){
            if (collider.GetComponent<LootItem>().LootItemType == "ExpPetit") {
                recupExp(20);
                Destroy(collider.gameObject);
            }   

            if (collider.GetComponent<LootItem>().LootItemType == "ExpMoyen") {
                recupExp(30);
                Destroy(collider.gameObject);
            }

            if (collider.GetComponent<LootItem>().LootItemType == "ExpGros") {
                recupExp(40);
                Destroy(collider.gameObject);
            }

            if (collider.GetComponent<LootItem>().LootItemType == "Piece") {
                Inventory.instance.UpdateMoney(5);
                Destroy(collider.gameObject);
            }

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

    private void OnDestroy()
    {
        save();
        return;
    }

    public void save()
    {
        if(saveData != null)
        {
            saveData.pv = pv;
            saveData.pv_max = pv_max;
            saveData.pc = pc;
            saveData.pc_max = pc_max;
            saveData.speed = speed;
            saveData.def = def;
            saveData.luck = luck;
            saveData.stamina = stamina;
            saveData.stamina_max = stamina_max; 

            saveData.expActuel = expActuel;
            saveData.expMax = expMax;
            saveData.niveauActuel = niveauActuel;
        }

    }

    public void loadSave()
    {
        if(saveData != null)
        {
            pv = saveData.pv;
            pv_max = saveData.pv_max;
            pc = saveData.pc;
            pc_max = saveData.pc_max;
            speed = saveData.speed;
            def = saveData.def;
            luck = saveData.luck;
            stamina = saveData.stamina;
            stamina_max = saveData.stamina_max;

            expActuel = saveData.expActuel;
            expMax = saveData.expMax;
            niveauActuel = saveData.niveauActuel;

        }

    }

    public void resetSave()
    {
        if(saveData != null)
        {
            saveData.pv = data.pv_max;
            saveData.pv_max = data.pv_max;
            saveData.pc = data.pc_max;
            saveData.pc_max = data.pc_max;
            saveData.speed = data.speed;
            saveData.def = data.def;
            saveData.luck = data.luck;
            saveData.stamina = data.stamina_max;
            saveData.stamina_max = data.stamina_max; 

            saveData.expActuel = 0;
            saveData.expMax = 60;
            saveData.niveauActuel = 1;
        }

    }

    public void resetPosition()
    {
        transform.position = Vector3.zero;
    }

    public void GiveLoot(GameObject loot)
    {
        GameObject nouvelEnfant = Instantiate(loot);

        // Définir le parent du nouvel objet
        nouvelEnfant.transform.SetParent(weapons.transform);

        // Optionnel : réinitialiser la position locale
        nouvelEnfant.transform.position = tr.position;
        nouvelEnfant.transform.rotation = tr.rotation;

        nouvelEnfant.transform.localScale = loot.transform.localScale;

        PositionnerEnCercle();

    }

    void PositionnerEnCercle()
    {

        float rayon = 0.3f;

        Weapon[] foundWeapons = GetComponentsInChildren<DistanceWeapon>(true);

        int nombreFils = foundWeapons.Length;
        float angleStep = 360f / nombreFils;

        int i = 0;

        // Pour chaque script trouvé, on récupère son GameObject
        foreach (Weapon w in foundWeapons)
        {

            Transform enfant = w.gameObject.transform;

            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 positionLocale = new Vector3(
                Mathf.Cos(angle) * rayon,
                Mathf.Sin(angle) * rayon,
                0f
            );

            enfant.localPosition = positionLocale;
            i++;
        }

    }

}