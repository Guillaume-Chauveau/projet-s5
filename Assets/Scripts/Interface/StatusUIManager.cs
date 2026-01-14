/**
 * -------------------------------------------------------------
 * Auteur : Clément Gelin
 * -------------------------------------------------------------
 */


using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class StatusUIManager : MonoBehaviour
{
    [System.Serializable]
    public struct StatusIconLink
    {
        public StatusEffectType type;
        public GameObject iconObject;
    }

    public List<StatusIconLink> statusIcons;

    void Start()
    {
        foreach (var link in statusIcons)
        {
            if (link.iconObject != null)
                link.iconObject.SetActive(false);
        }
    }

    public void ToggleIcon(StatusEffectType type, bool isActive)
    {
        foreach (var link in statusIcons)
        {
            if (link.type == type)
            {
                if (link.iconObject != null)
                    link.iconObject.SetActive(isActive);
                return;
            }
        }
    }
}