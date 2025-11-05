using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotation : MonoBehaviour
{

    public Transform followObject;
    public float rotationSpeed = 100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        if (followObject == null) return;

        transform.position = followObject.position;

        float mouseX = (Gamepad.current != null) ? Input.GetAxis("RightStickX") : Input.GetAxis("Mouse X");
        float mouseY = (Gamepad.current != null) ? -Input.GetAxis("RightStickY") : Input.GetAxis("Mouse Y");

        // Rotate around the Y-axis (horizontal)
        transform.Rotate(Vector3.up, mouseX * rotationSpeed * Time.deltaTime);

        // Rotate around the X-axis (vertical), clamping to prevent flipping
        float currentRotationX = transform.localEulerAngles.x;
        float newRotationX = currentRotationX - mouseY * rotationSpeed * Time.deltaTime;

        // Adjust for negative angles for clamping
        if (newRotationX > 180) newRotationX -= 360;

        // Clamp the vertical rotation
        newRotationX = Mathf.Clamp(newRotationX, -90f, 90f);

        transform.localEulerAngles = new Vector3(newRotationX, transform.localEulerAngles.y, 0);
    }
}
