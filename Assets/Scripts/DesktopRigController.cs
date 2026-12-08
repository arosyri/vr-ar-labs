using UnityEngine;
using UnityEngine.InputSystem;

public class DesktopRigController : MonoBehaviour
{
    public float speed = 3f;
    public float mouseSensitivity = 0.1f;

    private float yaw;
    private float pitch;

    void Start()
    {
        if (Application.isEditor)
        {
            enabled = false;
            return;
        }

        Vector3 p = transform.position;
        p.y = 1.6f;
        transform.position = p;

        yaw = transform.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue() * mouseSensitivity;
        yaw += mouse.x;
        pitch = Mathf.Clamp(pitch - mouse.y, -80f, 80f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 direction = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) direction += Vector3.forward;
        if (Keyboard.current.sKey.isPressed) direction += Vector3.back;
        if (Keyboard.current.dKey.isPressed) direction += Vector3.right;
        if (Keyboard.current.aKey.isPressed) direction += Vector3.left;

        transform.position += Quaternion.Euler(0f, yaw, 0f) * direction * speed * Time.deltaTime;
    }
}