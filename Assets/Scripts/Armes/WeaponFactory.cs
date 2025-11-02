using UnityEngine;

public class WeaponFactory : MonoBehaviour
{
    //private TextAsset jsonFile = Resources.Load<TextAsset>("Weapon/weapons");
    //private string jsonText;

    void Start()
    {
        //jsonText = jsonFile.text;
    }

    /*private static Weapon createDistanceWeapon(WeaponData data)
    {
        GameObject prefab = Resources.Load<GameObject>(data.prefabPath);
        Weapon weapon = new DistanceWeapon(data.name, 1, data.damage, data.cooldown, data.bulletSpeed, data.critical);

        return weapon;
    }*/
    public static Weapon createWeapon(WeaponData data)
    {
        return null;
        switch (data.type)
        {
            case "distance":
                if (data.isSpecial)
                {
                    return null; //createSpecialDistanceWeapon(data); ;
                }
                else
                {
                    return null;// createDistanceWeapon(data);
                }
                break;
            case "melee":
                if (data.isSpecial)
                {
                    return null; //createSpecialMeleeWeapon(data);
                }
                else
                {
                    return null; // createMeleeWeapon(data);
                }
                break;
        }
    }
}
