using System;
using UnityEngine;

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
