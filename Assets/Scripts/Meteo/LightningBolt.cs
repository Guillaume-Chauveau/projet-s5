using UnityEngine;
using System.Collections.Generic;

// Code fait par Damien JEGOU
public class LightningBolt : MonoBehaviour
{
    [Header("Combat")]
    public int damage = 6;

    public Ieffet effectOnHitPrefab;
    public int effectStacks = 1;
    
    // On garde la variable privée car on va la remplir automatiquement
    private CapsuleCollider2D myCollider;

    void Start()
    {
        // 1. On récupère le collider qui est sur le MÊME objet que ce script
        myCollider = GetComponent<CapsuleCollider2D>();

        if (myCollider == null)
        {
            Debug.LogError("Attention : Il manque un CapsuleCollider2D sur l'éclair !");
        }
    }

    // ---------------------------------------------------------
    // EVENT D'ANIMATION : DÉGÂTS (Frame d'impact)
    // ---------------------------------------------------------
    public void ApplyDamageInstant()
    {
        if (myCollider == null) return;

        // Préparer une liste pour stocker tout ce que la capsule touche
        List<Collider2D> hits = new List<Collider2D>();
        
        // Cette fonction regarde INSTANTANÉMENT ce qu'il y a dans la capsule
        // Elle ne dépend pas de la physique (Rigidbody), c'est une vérification géométrique
        myCollider.Overlap(new ContactFilter2D().NoFilter(), hits);

        // Cette liste sert à se souvenir des entités déjà touchées PAR CET ÉCLAIR PRÉCIS
        // (Utile si un ennemi a 2 colliders, ex: corps + tête, pour ne pas prendre 2x les dégâts)
        HashSet<Ennemi> damagedEntities = new HashSet<Ennemi>();
        HashSet<Player> damagedPlayers = new HashSet<Player>();
        HashSet<Entity> damagedEntitiesGeneral = new HashSet<Entity>();

        foreach (Collider2D hit in hits)
        {
            // On essaie de récupérer le script Entity sur l'objet touché
            /*Ennemi ennemi = hit.gameObject.GetComponent<Ennemi>();

            // SI c'est une entité ET qu'on ne l'a pas encore blessée dans cette boucle
            if (ennemi != null && !damagedEntities.Contains(ennemi))
            {
                // On applique les dégâts
                ennemi.dealDammage(damage);

                if (effectOnHitPrefab != null)
                {
                    var manager = ennemi.gameObject.GetComponent<effetManager>();
                    if (manager != null)
                    {
                        manager.AddEffect(effectOnHitPrefab, effectStacks);
                        Debug.Log($"[BULLET] {ennemi.gameObject.name} reçoit l'effet '{effectOnHitPrefab.nom}' x{effectStacks} (projectile)");
                    }
                }
                
                // On l'ajoute à la liste "Déjà touché"
                damagedEntities.Add(ennemi);
            }

            // On essaie de récupérer le script Player sur l'objet touché
            Player player = hit.gameObject.GetComponent<Player>();
            // SI c'est le joueur ET qu'on ne l'a pas encore blessé dans cette boucle
            if (player != null && !damagedPlayers.Contains(player))
            {
                // On applique les dégâts
                player.dealDammage(damage);
                
                if (effectOnHitPrefab != null)
                {
                    var manager = player.gameObject.GetComponent<effetManager>();
                    if (manager != null)
                    {
                        manager.AddEffect(effectOnHitPrefab, effectStacks);
                        Debug.Log($"[BULLET] {player.gameObject.name} reçoit l'effet '{effectOnHitPrefab.nom}' x{effectStacks} (projectile)");
                    }
                }

                // On l'ajoute à la liste "Déjà touché"
                damagedPlayers.Add(player);
            }*/

            // On essaie de récupérer le script Entity sur l'objet touché
            Entity entity = hit.gameObject.GetComponent<Entity>();
            // SI c'est une entité ET qu'on ne l'a pas encore blessée dans cette boucle
            if (entity != null && !damagedEntitiesGeneral.Contains(entity))
            {
                // On applique les dégâts
                entity.dealDammage(damage);
                
                if (effectOnHitPrefab != null)
                {
                    var manager = entity.gameObject.GetComponent<effetManager>();
                    if (manager != null)
                    {
                        manager.AddEffect(effectOnHitPrefab, effectStacks);
                        Debug.Log($"[BULLET] {entity.gameObject.name} reçoit l'effet '{effectOnHitPrefab.nom}' x{effectStacks} (projectile)");
                    }
                }

                // On l'ajoute à la liste "Déjà touché"
                damagedEntitiesGeneral.Add(entity);
            }
        }
    }

    // ---------------------------------------------------------
    // EVENT D'ANIMATION : FIN (Dernière frame)
    // ---------------------------------------------------------
    public void OnAnimationFinish()
    {
        Destroy(gameObject);
    }
}