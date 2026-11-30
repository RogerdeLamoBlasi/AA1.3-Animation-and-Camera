
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    public float disappearTime = 5f;
    public Vector3 forceMin = new Vector3(-1, -1, 50);
    public Vector3 forceMax = new Vector3(1, 1, 100);
    public LayerMask layers;
    public float collisionForceMultiplier = 2f;
    public float radius = .1f;
    public GameObject bulletHole;
    [HideInInspector]
    public Rigidbody rb;

    Vector3 lastPos;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.AddRelativeForce(new Vector3(
        Random.Range(forceMin.x, forceMax.x),
        Random.Range(forceMin.y, forceMax.y),
        Random.Range(forceMin.z, forceMax.z)
    ), ForceMode.Impulse);

        Destroy(gameObject, disappearTime);
        lastPos = transform.position;
        transform.parent = null;
    }

    private void FixedUpdate()
    {
        Vector3 dir = transform.position - lastPos;

        if (dir.sqrMagnitude > 0.000001f)
        {
            RaycastHit hit;

            if (Physics.SphereCast(
                lastPos,
                radius,
                dir.normalized,
                out hit,
                dir.magnitude + radius,
                layers,
                QueryTriggerInteraction.Ignore
            ))
            {
                Hitted(hit);
                return;
            }
        }
        lastPos = transform.position;
    }

    void Hitted(RaycastHit hit)
    {
        if (hit.rigidbody)
        {
            hit.rigidbody.AddForceAtPosition(
                rb.linearVelocity * rb.mass * collisionForceMultiplier,
                hit.point
            );
        }

        if (bulletHole != null)
        {
            GameObject hole = Instantiate(
                bulletHole,
                hit.point,
                Quaternion.LookRotation(hit.normal)
            );
            Destroy(hole, 10f);
        }
        Destroy(gameObject);
    }
}