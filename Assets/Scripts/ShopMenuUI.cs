using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ShopMenu", menuName = "Custom/ShopMenu")]
public class ShopMenuUI : ScriptableObject
{

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float opacity = 0f;

    public List<ShopItemData> items;

    public void ResetItems()
    {
        for (int i = 0; i < items.Count; i++)
        {
            items[i].purchased = false;
            items[i].equipped = false;
        }
    }

}
