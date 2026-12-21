using System;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "ShopItemData", menuName = "Custom/ShopItemData")]
public class ShopItemData : ScriptableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string itemName;
    public int price;
    public GameObject gadget;
    public bool purchased = false;
    public bool equipped = false;

    [NonSerialized] public Button itemButton;
    [NonSerialized] public RunStats stats;

    public void OnButtonPressed()
    {
        if (purchased == false)
        {
            AttemptPurchase();
        }
        else
        {
            EquipItem();
        }
    }

    public void AttemptPurchase()
    {
        if (price > stats.money)
        {
            Console.WriteLine(stats.money);
            return;
        }
        stats.money -= price;
        itemButton.text = "Equip";
        purchased = true;
    }

    public void EquipItem()
    {
        equipped = !equipped;
        if (equipped)
        {
            GameManager.createGadget(gadget);
            itemButton.text = "Remove";
        }
        else
        {
            GameManager.removeGadget(gadget);
            itemButton.text = "Equip";
        }
    }

    public void OnDestroy()
    {
        itemButton.clicked -= OnButtonPressed;
    }
}
