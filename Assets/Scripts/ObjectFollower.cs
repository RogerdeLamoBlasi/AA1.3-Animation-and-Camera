using UnityEngine;

public class ObjectFollower : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0.65f, 0f, -3.5f);
    public float speed = 5;
    public float radius = 0.3f;
    public LayerMask layers;
    public float aimOffset = 0.3f;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 position = target.position
                         + target.right * offset.x
                         + target.up * offset.y
                         + target.forward * offset.z;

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

        Vector3 lookTarget = target.position + target.right * aimOffset;
        transform.LookAt(lookTarget);
    }
}
