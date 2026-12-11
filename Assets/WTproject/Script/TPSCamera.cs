using UnityEngine;
using UnityEngine.InputSystem;

public class TPSCamera : MonoBehaviour
{
    [SerializeField] private float sensitivity = 0.2f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 70f;

    private float yaw;
    private float pitch;

    private InputAction lookAction;

    private void Start()
    {
        var input = FindObjectOfType<PlayerInput>();

        lookAction =
            input.currentActionMap.FindAction("Look");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector2 lookInput =
            lookAction.ReadValue<Vector2>();

        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation =
            Quaternion.Euler(pitch, yaw, 0f);
    }
}