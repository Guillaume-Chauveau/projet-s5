using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public int money;
    public Text moneyText;

    public List<Items> content = new List<Items>();

    public static Inventory instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Il y a plus d'une instance de Inventory dans la scène");
            return;
        }

        instance = this;
        UpdateTextMoney();
    }

    public void UpdateTextMoney()
    {
        moneyText.text = money.ToString();
    }

}
