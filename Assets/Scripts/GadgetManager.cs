using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GadgetManager : MonoBehaviour
{
    public Player player;

    private List<GameObject> gadgets = new List<GameObject>();

    public void Start()
    {
        GameManager.createGadget += CreateGadget;
        GameManager.removeGadget += RemoveGadget;
    }
    public void CreateGadget(GameObject gadgetPrefab)
    {
        GameObject gadget = GameObject.Instantiate(gadgetPrefab);
        BaseGadget gadgetComponent = gadget.GetComponent<BaseGadget>();
        gadgetComponent.playerObject = player.gameObject;
        gadgets.Add(gadget);
    }

    public void RemoveGadget(GameObject gadgetPrefab)
    {
        for (int i = gadgets.Count - 1; i >= 0; i--) {
            GameObject currentGadget = gadgets[i];
            if (currentGadget.name.Replace("(Clone)", "") == gadgetPrefab.name)
            {
                GameObject.Destroy(currentGadget);
                gadgets.RemoveAt(i);
            }

        }
    }

    public void OnDestroy()
    {
        GameManager.createGadget -= CreateGadget;
        GameManager.removeGadget -= RemoveGadget;
    }
}
