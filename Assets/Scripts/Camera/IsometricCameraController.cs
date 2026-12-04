
using UnityEngine;
using UnityEngine.InputSystem;

public class IsometricCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float distance = 9f;
    [SerializeField] private float height = 7f;
    [SerializeField] private float lookHeight = 1f;

    [SerializeField] private float rotationSpeed = 0.2f;
    [SerializeField] private float zoomSpeed = 1f;
    [SerializeField] private float minDistance = 5f;
    [SerializeField] private float maxDistance = 14f;

    private float yaw = 45f;
    private float pitch = 35f;

    private void LateUpdate()
    {
        if (target == null) return;

        HandleInput();

        Quaternion rotation = Quaternion.Euler(
            pitch, yaw, 0f
        );

        Vector3 offset = rotation * new Vector3(
            0f, 0f, -distance
        );

        Vector3 lookPoint =
            target.position + Vector3.up * lookHeight;

        transform.position = lookPoint + offset;
        transform.LookAt(lookPoint);
    }

    private void HandleInput()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();

            yaw += delta.x * rotationSpeed;
            pitch -= delta.y * rotationSpeed;

            pitch = Mathf.Clamp(pitch, 20f, 65f);
        }

        float scroll =
            Mouse.current.scroll.ReadValue().y;

        distance -= scroll * zoomSpeed * 0.01f;

        distance = Mathf.Clamp(
            distance,
            minDistance,
            maxDistance
        );
    }
}
