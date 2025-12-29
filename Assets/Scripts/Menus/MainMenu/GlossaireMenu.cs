using UnityEngine;

public class MenuToggle : MonoBehaviour
{
    public void ToggleObject(GameObject panel)
    {
        // Si le panel est actif, il le désactive. S'il est désactivé, il l'active.
        bool currentState = panel.activeSelf;
        panel.SetActive(!currentState);
    }
}