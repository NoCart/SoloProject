using System;
using UnityEngine;
using UnityEngine.UIElements;

public class BaseGadget : MonoBehaviour
{
    public GameObject playerObject;
    
    [NonSerialized] public Player player;
    [NonSerialized] public Rigidbody rb;
    void Start()
    {
        player = playerObject.GetComponent<Player>();
        rb = playerObject.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        transform.position = playerObject.transform.position;
        transform.rotation = playerObject.transform.rotation;
        GadgetUpdate();
    }

    private void FixedUpdate()
    {
       
        
       GadgetFixedUpdate();
    }

    public virtual void GadgetUpdate()
    {

    }

    public virtual void GadgetFixedUpdate()
    {

    }
}
