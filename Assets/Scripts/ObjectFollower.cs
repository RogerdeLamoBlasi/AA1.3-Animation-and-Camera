using UnityEngine;

public class ObjectFollower : MonoBehaviour
{
    public Transform follow;
    public Vector3 offset = new Vector3(0.65f, 0f, -3.5f);
    public float followSpeed = 5;
    public float sphereRadius = 0.3f;
    public LayerMask collisionLayers;
    public float aimRightOffset = 0.3f;

    void LateUpdate()
    {
        if (follow == null)
            return;

        Vector3 targetPosition = follow.position
                               + follow.right * offset.x
                               + follow.up * offset.y
                               + follow.forward * offset.z;

        Vector3 direction = targetPosition - follow.position;
        float distance = direction.magnitude;

        RaycastHit hit;

        if (Physics.SphereCast(
            follow.position,
            sphereRadius,
            direction.normalized,
            out hit,
            distance,
            collisionLayers))
        {
            float correctedDistance = Mathf.Max(hit.distance - sphereRadius, 0);
            transform.position = follow.position
                               + direction.normalized * correctedDistance;
        }
        else
        {
            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                followSpeed * Time.deltaTime
            );
        }
        Vector3 aimTarget = follow.position + follow.right * aimRightOffset;
        transform.LookAt(aimTarget);
    }
}
