using UnityEngine;
//Guillaume Chauveau
// Attacher à un prefab d'ennemi pour appliquer un effet au joueur lors d'un coup
public class EffectOnHit : MonoBehaviour
{
    public Ieffet effectPrefab; // assigner un prefab (GameObject) contenant le composant Ieffet
    public int stacks = 1;
}
