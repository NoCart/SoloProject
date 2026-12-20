using UnityEngine;

public class Jetpack : BaseGadget
{
    public float thrust = 30f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void GadgetFixedUpdate()
    {
        
       if (player.jumpPressed == true)
        {
            rb.AddForce(rb.transform.up * thrust, ForceMode.Acceleration);
        }
    }
}
