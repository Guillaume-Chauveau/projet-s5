using UnityEngine;

public enum WeatherType
{
    Clear,
    Storm,
    MeteorShower // NOUVEAU
}

public class WeatherManager : MonoBehaviour
{
    public WeatherType currentWeather;
    public float minDuration = 10f;
    public float maxDuration = 30f;

    [Header("Contrôleurs")]
    public StormController stormController;
    public MeteorShowerController meteorController; // Référence au nouveau script

    private float timer;

    void Start()
    {
        stormController = GetComponent<StormController>();
        meteorController = GetComponent<MeteorShowerController>();
        ChangeWeather(WeatherType.MeteorShower);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0) PickNextWeather();
    }

    void PickNextWeather()
    {
        // Exemple de logique aléatoire pondérée simple
        // 0 = Clear, 1 = Storm, 2 = MeteorShower
        int randomPick = Random.Range(0, 3);
        ChangeWeather(WeatherType.MeteorShower);
        //ChangeWeather((WeatherType)randomPick);
    }

    void ChangeWeather(WeatherType newWeather)
    {
        currentWeather = newWeather;
        timer = Random.Range(minDuration, maxDuration);
        Debug.Log("Météo : " + newWeather);

        // 1. GESTION ORAGE (ON / OFF)
        if (stormController != null)
        {
            stormController.SetStormActive(newWeather == WeatherType.Storm);
        }

        // 2. GESTION MÉTÉORES (ONESHOT)
        // On ne l'active que si on entre dans l'état MeteorShower
        if (newWeather == WeatherType.MeteorShower && meteorController != null)
        {
            meteorController.TriggerMeteorShower();
        }
    }
}
