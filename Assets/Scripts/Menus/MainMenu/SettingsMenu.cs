/**
 * -------------------------------------------------------------
 * Auteur : Antoine Benjamin Pierrot
 *
 * SetShakeForce & InitializeShakeForce : Clément Gelin
 * -------------------------------------------------------------
 */

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

// Classe SettingsMenu : gère le menu des paramètres du jeu (audio, affichage, plein écran)
public class SettingsMenu : MonoBehaviour
{
    const string ShakeStrengthKey = "ShakeStrength";

    // Référence au mixeur audio pour gérer le volume général
    public AudioMixer audioMixer;

    // Menu déroulant pour sélectionner la résolution d’écran
    public Dropdown resolutionDropdown;

    // Tableau contenant toutes les résolutions disponibles
    Resolution[] resolutions;

    [SerializeField] ShakeSettings shakeSettings;
    [SerializeField] Slider shakeForceSlider;

    // Méthode appelée à l'initialisation du script (avant Start, même si le GameObject est désactivé)
    private void Awake()
    {
        InitializeResolutions();
    }

    // Méthode appelée quand le GameObject est activé
    private void OnEnable()
    {
        // Réinitialise si nécessaire (par exemple si le GameObject a été désactivé puis réactivé)
        if (resolutions == null || resolutions.Length == 0)
        {
            InitializeResolutions();
        }

        InitializeShakeForce();
    }

    private void OnDisable()
    {
        if (shakeForceSlider != null)
        {
            shakeForceSlider.onValueChanged.RemoveListener(SetShakeForce);
        }
    }

    // Initialise les résolutions disponibles
    private void InitializeResolutions()
    {
        // Vérifie que le dropdown est bien assigné dans l'inspecteur Unity
        if (resolutionDropdown == null)
        {
            Debug.LogError("SettingsMenu: resolutionDropdown n'est pas assigné dans l'inspecteur!");
            return;
        }

        // Récupère toutes les résolutions disponibles sur l'écran actuel
        // et les simplifie pour éviter les doublons (même largeur/hauteur)
        resolutions = Screen.resolutions
            .Select(resolution => new Resolution { width = resolution.width, height = resolution.height })
            .Distinct()
            .ToArray();

        // Vide les anciennes options du menu déroulant
        resolutionDropdown.ClearOptions();

        // Crée une liste de chaînes pour afficher les résolutions sous forme de texte ("1920x1080", etc.)
        List<string> options = new List<string>();

        int currentResolutionIndex = 0;

        // Parcourt toutes les résolutions disponibles
        for (int i = 0; i < resolutions.Length; i++)
        {
            // Convertit la résolution en texte affichable
            string option = resolutions[i].width + "x" + resolutions[i].height;
            options.Add(option);

            // Vérifie si cette résolution correspond à celle actuellement utilisée par l'écran
            if (resolutions[i].width == Screen.width && resolutions[i].height == Screen.height)
            {
                currentResolutionIndex = i;
            }
        }

        // Ajoute toutes les résolutions disponibles au menu déroulant
        resolutionDropdown.AddOptions(options);

        // Sélectionne la résolution actuellement utilisée par défaut
        // Utilise SetValueWithoutNotify pour éviter de déclencher l'événement OnValueChanged
        resolutionDropdown.SetValueWithoutNotify(currentResolutionIndex);
        resolutionDropdown.RefreshShownValue();

        // Active le mode plein écran par défaut au lancement
        Screen.fullScreen = true;
    }

    public void SetShakeForce(float value)
    {
        if (shakeSettings != null)
        {
            shakeSettings.shakeStrength = value;
            PlayerPrefs.SetFloat(ShakeStrengthKey, value);
            PlayerPrefs.Save();
        }
    }

    // Initialise le slider de force de tremblement et charge la dernière valeur sauvegardée
    private void InitializeShakeForce()
    {
        if (shakeForceSlider == null || shakeSettings == null)
        {
            return;
        }

        if (PlayerPrefs.HasKey(ShakeStrengthKey))
        {
            shakeSettings.shakeStrength = PlayerPrefs.GetFloat(ShakeStrengthKey);
        }

        shakeForceSlider.SetValueWithoutNotify(shakeSettings.shakeStrength);
        shakeForceSlider.onValueChanged.AddListener(SetShakeForce);
    }

    // Méthode appelée pour ajuster le volume via le mixeur audio
    public void SetVolume(float volume)
    {
        // Modifie le paramètre "volume" du mixeur audio
        audioMixer.SetFloat("volume", volume);
    }

    // Méthode appelée pour activer ou désactiver le mode plein écran
    public void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }

    // Méthode appelée lorsque l’utilisateur choisit une résolution dans le menu déroulant
    public void SetResolution(int resolutionIndex)
    {
        // Vérifie que le tableau de résolutions est bien initialisé
        if (resolutions == null || resolutions.Length == 0)
        {
            Debug.LogError("SettingsMenu: Le tableau de résolutions n'est pas initialisé!");
            return;
        }

        // Vérifie que l'index est valide
        if (resolutionIndex < 0 || resolutionIndex >= resolutions.Length)
        {
            Debug.LogError($"SettingsMenu: Index de résolution invalide: {resolutionIndex} (max: {resolutions.Length - 1})");
            return;
        }

        // Récupère la résolution choisie
        Resolution resolution = resolutions[resolutionIndex];

        // Applique la résolution sélectionnée tout en conservant le mode plein écran actuel
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
}
