/**
 * -------------------------------------------------------------
 * Auteur : Christophe Sossou
 * -------------------------------------------------------------
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootBag : MonoBehaviour
{

    public GameObject droppedItemPrefab;
    public List<Loot> lootList = new List<Loot>();

    Loot GetDroppedItem() ///Choisi un des objet du lootbag 
    {
        int randomNumber = Random.Range(1,101);
        List<Loot> possibleItems = new List<Loot>();
        foreach (Loot item in lootList)
        {
            if(randomNumber <= item.dropChance)
            {
                possibleItems.Add(item);
                
            }
        }
        if(possibleItems.Count > 0)
        {
            Loot droppedItem = possibleItems[Random.Range(0, possibleItems.Count)];
            return droppedItem;
        }
        Debug.Log("No loot dropped");
        return null;
    }

    public void InstantiateLoot(Vector3 spawnPosition) ///Instantie l'objet choisi et le fait apparaître
    {
        Loot droppedItem = GetDroppedItem();
        if (droppedItem != null)
        {
            string tagScript = droppedItem.lootName;
            GameObject lootGameObject = Instantiate(droppedItemPrefab, spawnPosition, Quaternion.identity);
            var sr = lootGameObject.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sprite = droppedItem.lootSprite;

            var lootItemComp = lootGameObject.GetComponent<LootItem>();
            if (lootItemComp != null)
            {
                lootItemComp.LootItemType = tagScript;
            }
            else
            {
                Debug.LogWarning("Instantiated loot prefab missing LootItem component: " + lootGameObject.name);
            }
            Debug.Log("Dropped loot: " + tagScript);
        }
    }
}
