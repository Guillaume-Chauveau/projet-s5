/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 * -------------------------------------------------------------
 */

using UnityEngine;

public class Player : Entity
{

    public static Player Instance;

    public Transform tr;
    public Rigidbody2D rb;
    public ParticleSystem ps;
    public Animator animator;
    public SpriteRenderer sprite;
    public StaminaBar staminaBar;
    public CameraShake camShake;

    public float lastDash = 0;
    public float dashCoolDown = 0.25f;

    public PlayerSaveData saveData;

    [Header("Expérience")]
    public int expActuel;
    public int expMax;
    public int niveauActuel;
    
    private PlayerExperience playerExperience;

    /*
    [Header("Fusion d'armes")]
    public KeyCode fusionKey = KeyCode.F;
    public GameObject ak47Prefab; 
    */

    public bool invincibility = false;

    public LevelUpGestionnaireScript UILevelUp;

    public GameObject weapons;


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
        expMax = 100;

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
            base.dealDammage(dammage);
            if (GetComponent<PlayerHealth>() != null)
            {
                GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
            }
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
            camShake.TriggerShake(0.15f, 0.3f);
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

    public override void dealPoisonDammage(int dammage)
    {
        if (!invincibility){
            base.dealPoisonDammage(dammage);
            GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
        }

        Debug.Log("shake");
        if (camShake != null)
        {
            camShake.TriggerShake(0.15f, 0.3f);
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

    public override void dealPoisonDammage(int dammage)
    {
        if (!invincibility){
            base.dealPoisonDammage(dammage);
            GetComponent<PlayerHealth>().healthBar.SetHealth(pv);
        }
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

        /*
        // Vérifie si le joueur appuie sur la touche de fusion
        if (Input.GetKeyDown(fusionKey))
        {
            Debug.Log("CheckAndFuseWeapons");
            CheckAndFuseWeapons();
        }
        */
    }

    /*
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
    */

    private void recupExp(int expRecup) {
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
                recupExp(10);
                Destroy(collider.gameObject);
            }   

            if (collider.GetComponent<LootItem>().LootItemType == "ExpMoyen") {
                recupExp(20);
                Destroy(collider.gameObject);
            }

            if (collider.GetComponent<LootItem>().LootItemType == "ExpGros") {
                recupExp(30);
                Destroy(collider.gameObject);
            }

            if (collider.GetComponent<LootItem>().LootItemType == "Piece") {
                Inventory.instance.UpdateMoney(1);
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

    /*
    public void LootWeapon()
    {
        int totalWeight = 0;

        foreach (var loot in lootWeapon.poolSpawn)
        {
            totalWeight += loot.coef;
        }

        float randomValue = Random.Range(0, totalWeight);
        float cumulative = 0f;

        foreach (var loot in lootWeapon.poolSpawn)
        {
            cumulative += loot.coef;

            if (randomValue <= cumulative)
            {
                GiveLoot(loot.entity);
                return;
            }
        }
    }
    */

    public void GiveLoot(GameObject loot)
    {
        GameObject nouvelEnfant = Instantiate(loot);

        // Définir le parent du nouvel objet
        nouvelEnfant.transform.SetParent(weapons.transform);

        // Optionnel : réinitialiser la position locale
        nouvelEnfant.transform.position = tr.position;
        nouvelEnfant.transform.rotation = tr.rotation;

        PositionnerEnCercle();

    }

    void PositionnerEnCercle()
    {

        float rayon = 1f;
        int nombreFils = weapons.transform.childCount;
        float angleStep = 360f / nombreFils;

        for (int i = 0; i < nombreFils; i++)
        {
            Transform enfant = weapons.transform.GetChild(i);

            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 positionLocale = new Vector3(
                Mathf.Cos(angle) * rayon,
                Mathf.Sin(angle) * rayon,
                0f
            );

            enfant.localPosition = positionLocale;
        }
    }

}