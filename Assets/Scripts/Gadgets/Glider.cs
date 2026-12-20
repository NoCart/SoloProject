using UnityEngine;

public class NewMonoBehaviourScript : BaseGadget
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void GadgetFixedUpdate()
    {
        if (rb.linearVelocity.y < 0)
        {
            //rb.AddForce(Vector3.up * Mathf.Abs(rb.linearVelocity.y / 2), ForceMode.Acceleration);
            float dot = Vector3.Dot(rb.transform.up, Vector3.up);
            dot = Mathf.Clamp(dot, -1, 1);
            dot = 1f - Mathf.Abs(dot);
            print("DOT: " + dot);
            rb.AddForce(-rb.transform.right * Mathf.Abs(rb.linearVelocity.magnitude) * dot, ForceMode.Acceleration);
        }
    }
}
