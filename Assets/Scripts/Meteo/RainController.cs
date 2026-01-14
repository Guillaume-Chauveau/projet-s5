using UnityEngine;

// Code fait par Damien JEGOU
public class RainController : MonoBehaviour
{
    [Header("Configuration")]
    public GameObject rainPrefab; // GLISSE TON PREFAB ICI
    public Camera cam;

    [Header("Positionnement")]
    public float topOffset = 1.0f;   // Hauteur au-dessus de l'écran
    public float extraWidth = 5.0f;  // Marge sur les côtés
    public float depth = 10.0f;      // Distance devant la caméra (Z)

    // Variables privées pour gérer l'objet instancié
    private GameObject _rainInstance;
    private ParticleSystem _rainPS;

    void Start()
    {
        if (cam == null) cam = Camera.main;

        // 1. On instancie la pluie dès le début
        if (rainPrefab != null)
        {
            _rainInstance = Instantiate(rainPrefab);
            _rainInstance.name = "DynamicRainSystem";
            _rainPS = _rainInstance.GetComponent<ParticleSystem>();

            if (_rainPS == null)
            {
                Debug.LogError("Le Prefab de pluie n'a pas de ParticleSystem !");
                return;
            }

            // On s'assure qu'elle ne joue pas tout de suite
            _rainPS.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            
            // Simulation en World pour que les gouttes tombent droit
            var main = _rainPS.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
        }
    }

    void Update()
    {
        if (_rainInstance == null || cam == null) return;

        // --- POSITIONNEMENT ---
        Vector3 newPos = cam.transform.position;
        newPos.y += cam.orthographicSize + topOffset; 
        newPos.z = depth; 
        
        // On garde le X de la caméra pour centrer l'émetteur
        _rainInstance.transform.position = new Vector3(cam.transform.position.x, newPos.y, 0); 

        // --- REDIMENSIONNEMENT ---
        var shape = _rainPS.shape;

        // CORRECTION ICI : On utilise SingleSidedEdge au lieu de Edge
        if (shape.shapeType == ParticleSystemShapeType.SingleSidedEdge || shape.shapeType == ParticleSystemShapeType.Box)
        {
            float screenHeight = cam.orthographicSize * 2f;
            float screenWidth = screenHeight * cam.aspect;
            
            // Adapte la largeur de l'émission à la largeur de l'écran
            shape.radius = (screenWidth / 2f) + extraWidth;
            
            // Si tu utilises une Box au lieu d'un Edge, il faut régler le scale X
            if (shape.shapeType == ParticleSystemShapeType.Box)
            {
                Vector3 s = _rainInstance.transform.localScale;
                s.x = screenWidth + (extraWidth * 2);
                _rainInstance.transform.localScale = s;
            }
        }
    }

    public void SetRainActive(bool active)
    {
        if (_rainPS == null) return;

        if (active)
        {
            if (!_rainPS.isPlaying)
            {
                _rainPS.Play();
            }
        }
        else
        {
            if (_rainPS.isPlaying)
            {
                _rainPS.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}