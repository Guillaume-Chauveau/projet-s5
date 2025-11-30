using UnityEngine;

public class XpPickup : MonoBehaviour
{
    public int xpAmount = 20;

    // Version 2D
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("COLLISION DÉTECTÉE AVEC : " + other.name); // 1. Est-ce qu'on touche quelque chose ?
        
        if (other.CompareTag("Player"))
        {
            Debug.Log("C'EST BIEN LE JOUEUR !"); // 2. Est-ce que le Tag est bon ?
            
            PlayerExperience playerXp = other.GetComponent<PlayerExperience>();
            if (playerXp != null)
            {
                Debug.Log("SCRIPT XP TROUVÉ, ON AJOUTE L'XP"); // 3. Est-ce que le script est trouvé ?
                playerXp.GainExperience(xpAmount);
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("ERREUR : Le joueur a le bon Tag mais pas le script PlayerExperience !");
            }
        }
        else
        {
            Debug.Log("Ce n'est pas le joueur (Mauvais Tag ? Tag actuel : " + other.tag + ")");
        }
    }

}