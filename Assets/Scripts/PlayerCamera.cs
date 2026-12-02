using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerCamera : MonoBehaviour
{
    // Public Properties
    public Transform playerTransform;
    public float cameraDistance = 5f;
    public float sensitivity = 10f;


    // Internal Values
    float yaw = 0f;
    float pitch = 0f;
    GameObject cameraObject;

    // Input Variables

    Vector2 mouseDelta;
    public void setDelta(Vector2 value)
    {
        mouseDelta = value;
    }

    public Quaternion getRotation()
    {
        return transform.rotation;
    }

    private void Start()
    {
        cameraObject = GameObject.Find("Main Camera");
    }
    // Update is called once per frame
    void Update()
    {
        // Moving
        transform.position = playerTransform.position;
        

        // Rotating
        yaw += mouseDelta.x * Time.deltaTime * sensitivity;
        pitch = Mathf.Clamp(pitch + mouseDelta.y * Time.deltaTime * sensitivity, -90f, 90f);

        Vector3 eulerRotation = transform.rotation.eulerAngles;
        eulerRotation.y = yaw;
        eulerRotation.x = pitch;
        transform.rotation = Quaternion.Euler(eulerRotation);
        
        
        //cameraObject.transform.position = (Vector3.back) * cameraDistance;


    }
}
