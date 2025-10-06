using System;
using UnityEngine;
using UnityEngine.UI;

/*
public class WeaponButton : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Text nameText;
    [SerializeField] private Text statsText;
    [SerializeField] private Button button;

    private WeaponData weapon;
    private Action<WeaponData> onSelectCallback;

    // Appelé par le manager après instantiation
    public void Initialize(WeaponData w, Action<WeaponData> onSelect)
    {
        weapon = w;
        onSelectCallback = onSelect;

        if (iconImage) iconImage.sprite = w != null ? w.icon : null;
        if (nameText) nameText.text = w != null ? w.weaponName : "??";
        if (statsText) statsText.text = w != null ? BuildStatsString(w) : "A venir";

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onSelectCallback?.Invoke(weapon));
        }
    }

    private string BuildStatsString(WeaponData w)
    {
        return $"STATS :\nDAMAGE : {w.damage}\nATTACK SPEED : {w.attackSpeed}\nCOOLDOWN : {w.cooldown}";
    }

    public void Setup(WeaponData data)
    {
        // réutilise Initialize sans callback
        Initialize(data, null);
    }
}

*/