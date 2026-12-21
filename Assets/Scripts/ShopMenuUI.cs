using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ShopMenu", menuName = "Custom/ShopMenu")]
public class ShopMenuUI : ScriptableObject
{

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float opacity = 0f;

    public List<ShopItemData> items;


}
