using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerCamera : MonoBehaviour
{
    // Public Properties
    public Transform playerTransform;
    public Transform mainMenuTransform;
    public float cameraDistance = 5f;
    public float sensitivity = 10f;


    // Internal Values
    bool inMainMenu = false;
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

    private void Awake()
    {
        GameManager.openMainMenu += OnMainMenuOpen;
        GameManager.closeMainMenu += OnMainMenuClose;
        cameraObject = GameObject.Find("Main Camera");
    }
    private void Start()
    {
    }

    private void OnDestroy()
    {
        GameManager.openMainMenu -= OnMainMenuOpen;
        GameManager.closeMainMenu -= OnMainMenuClose;
    }
    // Update is called once per frame
    void Update()
    {
        if (inMainMenu)
        {
            transform.rotation = mainMenuTransform.rotation;
            transform.position = mainMenuTransform.position;
            return;
        }
        // Moving
        transform.position = playerTransform.position;
        

        // Rotating
        yaw += mouseDelta.x * Time.deltaTime * sensitivity;
        pitch = Mathf.Clamp(pitch + mouseDelta.y * Time.deltaTime * sensitivity, -90f, 90f);

        Vector3 eulerRotation = transform.rotation.eulerAngles;
        eulerRotation.y = yaw;
        eulerRotation.x = pitch;
        transform.rotation = Quaternion.Euler(eulerRotation);

        RaycastHit hit;
        if (Physics.SphereCast(new Ray(transform.position, -transform.forward), 0.4f, out hit, cameraDistance, 256))
        {
            cameraObject.transform.position = hit.point + hit.normal * 0.4f;
        }
        else
        {
            cameraObject.transform.position = transform.position - (transform.forward * cameraDistance);
        }


    }

    public void OnMainMenuOpen()
    {
        inMainMenu = true;
    }
    public void OnMainMenuClose()
    {
        yaw = 90;
        pitch = 0;
        inMainMenu = false;
    }
}
