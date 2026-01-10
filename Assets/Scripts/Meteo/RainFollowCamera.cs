using UnityEngine;

// Code fait par Damien JEGOU

[RequireComponent(typeof(ParticleSystem))]
public class RainFollowCamera : MonoBehaviour
{
    [Header("Référence")]
    public Camera cam;

    [Header("Réglages")]
    public float topOffset = 1.0f;   // Distance au-dessus du bord haut de l'écran
    public float extraWidth = 15.0f;  // Marge sur les côtés (pour éviter les trous si la cam bouge vite)

    private ParticleSystem ps;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        if (cam == null) cam = Camera.main;

        // Configuration automatique recommandée
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World; // Important pour que la pluie ne "glisse" pas avec la caméra
    }

    void Update()
    {
        if (cam == null) return;

        AlignWithCamera();
    }

    void AlignWithCamera()
    {
        // 1. POSITIONNEMENT
        // On place l'objet au centre horizontal de la caméra, mais tout en haut
        Vector3 newPos = cam.transform.position;
        
        // cam.orthographicSize est la moitié de la hauteur de l'écran
        newPos.y += cam.orthographicSize + topOffset;
        
        // On force le Z pour être devant tout (optionnel, dépend de ta gestion des layers)
        newPos.z = 0; 
        
        transform.position = newPos;

        // 2. REDIMENSIONNEMENT DE LA SHAPE (EDGE)
        var shape = ps.shape;
        
        // Calcul de la largeur de l'écran : Hauteur * Ratio
        float screenHeight = cam.orthographicSize * 2f;
        float screenWidth = screenHeight * cam.aspect;

        // Le "Radius" d'une Shape Edge correspond à la MOITIÉ de sa longueur totale
        // On ajoute une marge (extraWidth) pour être sûr de couvrir les bords
        shape.radius = (screenWidth / 2f) + extraWidth;
    }
}