using UnityEngine;
// Code fait par Damien JEGOU
//Liste des différentes météo possible
public enum WeatherType
{
    Clear,
    Storm,
    MeteorShower,
    Rain
}

public class WeatherManager : MonoBehaviour
{
    public WeatherType currentWeather; // Météo actuelle
    // Durée minimale et maximale pour chaque météo
    [Header("Durée des Météos (en secondes)")]
    public float minDuration = 10f;
    public float maxDuration = 30f;

    [Header("Probabilités (Coefficients)")]
    [Tooltip("Plus le chiffre est haut, plus cette météo a de chances d'arriver.")]
    public float clearChance = 50f;        // Beau temps (très fréquent)
    public float rainChance = 30f;         // Pluie (fréquent)
    public float stormChance = 10f;        // Orage (rare)
    public float meteorShowerChance = 5f;  // Météores (très rare)

    [Header("Contrôleurs")] // Références aux autres scripts de météo
    public StormController stormController;
    public MeteorShowerController meteorController;
    public RainController rainController;

    private float timer; // Compteur pour la durée restante de la météo actuelle

    void Start()
    {
        // On récupère les composants s'ils sont sur le même objet
        stormController = GetComponent<StormController>();
        meteorController = GetComponent<MeteorShowerController>();
        rainController = GetComponent<RainController>();
        
        // On lance une première météo aléatoire selon les coefficients
        PickNextWeather();
    }

    void Update()
    {
        timer -= Time.deltaTime; // On décrémente le timer
        if (timer <= 0) PickNextWeather(); // Si le temps est écoulé, on choisit une nouvelle météo
    }

    void PickNextWeather()
    {
        // 1. Calculer la somme totale des poids
        float totalWeight = clearChance + stormChance + meteorShowerChance + rainChance;

        // 2. Tirer un nombre aléatoire entre 0 et le total
        float randomPoint = Random.Range(0, totalWeight);

        // 3. Trouver à qui appartient ce nombre (Algorithme de la "Roulette Wheel")
        
        // Test Beau Temps
        if (randomPoint < clearChance)
        {
            ChangeWeather(WeatherType.Clear);
            return;
        }
        randomPoint -= clearChance; // On retire la part du beau temps et on continue

        // Test Pluie
        if (randomPoint < rainChance)
        {
            ChangeWeather(WeatherType.Rain);
            return;
        }
        randomPoint -= rainChance;

        // Test Orage
        if (randomPoint < stormChance)
        {
            ChangeWeather(WeatherType.Storm);
            return;
        }
        randomPoint -= stormChance;

        // Test Météores (Si on arrive ici, c'est forcément les météores ou un reste d'arrondi)
        ChangeWeather(WeatherType.MeteorShower);
    }

    void ChangeWeather(WeatherType newWeather)
    {
        currentWeather = newWeather;
        timer = Random.Range(minDuration, maxDuration);
        Debug.Log($"Nouvelle Météo : {newWeather} (Durée : {timer:F1}s)");

        // 1. GESTION ORAGE
        if (stormController != null)
            stormController.SetStormActive(newWeather == WeatherType.Storm);

        // 2. GESTION METEORITES (OneShot)
        if (newWeather == WeatherType.MeteorShower && meteorController != null)
            meteorController.TriggerMeteorShower();

        // 3. GESTION PLUIE
        if (rainController != null)
        {
            // Il pleut si c'est 'Rain' OU 'Storm'
            bool isRaining = (newWeather == WeatherType.Rain || newWeather == WeatherType.Storm);
            rainController.SetRainActive(isRaining);
            Debug.Log($"Pluie Active : {isRaining}");
        }
    }
}