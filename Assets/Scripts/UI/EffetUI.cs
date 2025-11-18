using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Crée un Canvas en haut à droite et affiche la liste des effets appliqués au Player.
// Placez ce script sur n'importe quel GameObject de la scène ou laissez vide — il s'auto-instancie.
public class EffetUI : MonoBehaviour
{
    [Tooltip("Si non renseigné, on cherchera l'objet taggé 'Player'.")]
    public Entity playerEntity;

    // Référence interne au manager d'effets
    private effetManager manager;

    // UI
    private Canvas uiCanvas;
    private RectTransform panelRect;
    private List<Text> entryTexts = new List<Text>();

    private bool initialized = false;

    void Start()
    {
        // essayer de récupérer la référence au player (si assignée dans l'inspector, on la garde)
        if (playerEntity == null)
        {
            var go = GameObject.FindWithTag("Player");
            if (go != null) playerEntity = go.GetComponent<Entity>();
        }

        // Ne pas désactiver le script : on va attendre que le Player et son effetManager soient prêts.
        // L'initialisation complète se fera dans Update dès que possible.
    }

    void Update()
    {
        // Si on n'a pas de player, on retente la recherche par tag
        if (playerEntity == null)
        {
            var go = GameObject.FindWithTag("Player");
            if (go != null) playerEntity = go.GetComponent<Entity>();
        }

        if (playerEntity == null) return; // toujours rien

        // essayer d'avoir le manager : soit exposé par Entity, soit présent sur le GameObject
        if (manager == null)
        {
            manager = playerEntity.effetManager;
            if (manager == null && playerEntity.gameObject != null)
            {
                manager = playerEntity.gameObject.GetComponent<effetManager>();
            }
        }

        if (manager == null) return; // attendre encore

        // Initialiser l'UI une seule fois
        if (!initialized)
        {
            CreateCanvasTopRight();
            initialized = true;
        }

        // actualiser l'affichage
        RefreshUI();
    }

    private void CreateCanvasTopRight()
    {
        // Canvas
        var canvasGO = new GameObject("EffetCanvas");
        uiCanvas = canvasGO.AddComponent<Canvas>();
        uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        DontDestroyOnLoad(canvasGO);

        // Panel placé en haut à droite
        var panelGO = new GameObject("EffetPanel");
        panelGO.transform.SetParent(canvasGO.transform, false);
        panelRect = panelGO.AddComponent<RectTransform>();

        // Anchor top-right
        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.anchoredPosition = new Vector2(-10f, -10f);
        panelRect.sizeDelta = new Vector2(200f, 200f);

        var image = panelGO.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.25f);

        var layout = panelGO.AddComponent<VerticalLayoutGroup>();
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.spacing = 4f;

        var fitter = panelGO.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private void RefreshUI()
    {
        var effects = manager.GetActiveEffects();

        // Ajuster le nombre de lignes
        while (entryTexts.Count < effects.Count)
        {
            var t = CreateEntryText();
            entryTexts.Add(t);
        }

        while (entryTexts.Count > effects.Count)
        {
            var last = entryTexts[entryTexts.Count - 1];
            if (last != null) Destroy(last.gameObject);
            entryTexts.RemoveAt(entryTexts.Count - 1);
        }

        // Mettre à jour le contenu
        for (int i = 0; i < effects.Count; i++)
        {
            var e = effects[i];
            var text = entryTexts[i];
            if (e == null)
            {
                text.text = "(null)";
                continue;
            }

            string name = string.IsNullOrEmpty(e.nom) ? e.GetType().Name : e.nom;
            text.text = $"{name} x{e.stacks} ({e.remainingDuration:F1}s)";
        }
    }

    private Text CreateEntryText()
    {
        var go = new GameObject("EffetEntry");
        go.transform.SetParent(panelRect, false);
        var rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(180f, 20f);

        var txt = go.AddComponent<Text>();
        // Unity 2020+ recommande LegacyRuntime.ttf as builtin font. On some platforms Arial.ttf is invalid.
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            // fallback: try to create a dynamic font from the OS (most platforms have Arial)
            font = Font.CreateDynamicFontFromOSFont("Arial", 14);
        }
        if (font == null)
        {
            Debug.LogWarning("EffetUI: impossible de charger une police par défaut. Le texte pourrait ne pas s'afficher correctement.");
        }

        txt.font = font;
        txt.fontSize = 14;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleLeft;

        return txt;
    }
}
