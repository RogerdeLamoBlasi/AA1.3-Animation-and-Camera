using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectFollower : MonoBehaviour
{
    public Transform target;
    public Transform player;
    public Vector3 offset = new Vector3(0.65f, 0, -3.5f);
    public float speed = 5;
    public float radius = 0.3f;
    public LayerMask layers;
    public float aimOffset = 0.3f;
    public float sensitivity = 2;
    public float minPitch = -30;
    public float maxPitch = 60;

    float yaw;
    float pitch = 10;

    void Start()
    {
        if (player == null && target != null)
            player = target.parent;

        if (player != null)
            yaw = player.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (player == null)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked &&
            Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            yaw += mouseDelta.x * sensitivity * Time.deltaTime;
            pitch -= mouseDelta.y * sensitivity * Time.deltaTime;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            player.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }

    void LateUpdate()
    {
        if (target == null || player == null)
            return;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 position = target.position + rotation * offset;
        Vector3 direction = position - target.position;
        float distance = direction.magnitude;

        RaycastHit hit;
        if (Physics.SphereCast(
            target.position,
            radius,
            direction.normalized,
            out hit,
            distance,
            layers))
        {
            float newDistance = Mathf.Max(hit.distance - radius, 0);

            transform.position = target.position
                               + direction.normalized * newDistance;
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                position,
                speed * Time.deltaTime
            );
        }

        transform.rotation = rotation;
    }
}
