using UnityEngine;

// Liste des météos possibles
public enum WeatherType
{
    Clear,  // Beau temps
    Storm   // Orage
}

public class WeatherManager : MonoBehaviour
{
    [Header("Configuration du Cycle")]
    public WeatherType currentWeather = WeatherType.Clear;
    public float minDuration = 10f; // Durée minimale d'une météo
    public float maxDuration = 30f; // Durée maximale

    [Header("Références")]
    public StormController stormController; // Lien vers le script de l'orage

    private float timer;

    void Start()
    {
        // On initialise le cycle
        stormController = GetComponent<StormController>();
        ChangeWeather(WeatherType.Clear);
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            PickNextWeather();
        }
    }

    void PickNextWeather()
    {
        // Alterne simplement entre Beau temps et Orage pour l'instant
        if (currentWeather == WeatherType.Clear)
        {
            ChangeWeather(WeatherType.Storm);
        }
        else
        {
            ChangeWeather(WeatherType.Clear);
        }
    }

    void ChangeWeather(WeatherType newWeather)
    {
        currentWeather = newWeather;
        timer = Random.Range(minDuration, maxDuration);
        Debug.Log($"Changement de météo : {newWeather} (Prochain changement dans {timer:F1}s)");

        // Active ou désactive le contrôleur d'orage
        if (stormController != null)
        {
            stormController.SetStormActive(newWeather == WeatherType.Storm);
        }
    }
}