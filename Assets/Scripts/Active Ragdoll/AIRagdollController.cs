using UnityEngine;

public class AIRagdollController : MonoBehaviour
{
    public Rigidbody hips;

    [Header("Movement")]
    public Transform target;
    public float moveForce = 60f;
    public float maxSpeed = 3f;
    public float stopDistance = 1.5f;

    [Header("Rotation")]
    public float turnTorque = 400f;
    public float uprightTorque = 800f;
    /// <summary>
    ///this entire script was vibe coded
    /// </summary>
    private void FixedUpdate()
    {
        if (target == null || hips == null)
            return;

        // Direction to player
        Vector3 toTarget =
            target.position - hips.position;

        toTarget.y = 0f;

        if (toTarget.sqrMagnitude < 0.01f)
            return;

        Vector3 direction =
            toTarget.normalized;

        // Always face player
        RotateTowards(direction);

        // Only move if not close enough
        float distance =
            toTarget.magnitude;

        if (distance > stopDistance)
        {
            MoveTowards(direction);
        }

        // Stay upright
        KeepUpright();
    }

    private void MoveTowards(
        Vector3 direction)
    {
        Vector3 velocity =
            hips.linearVelocity;

        Vector3 flatVelocity =
            new Vector3(
                velocity.x,
                0f,
                velocity.z
            );

        Vector3 desiredVelocity =
            direction * maxSpeed;

        Vector3 velocityChange =
            desiredVelocity -
            flatVelocity;

        hips.AddForce(
            velocityChange * moveForce,
            ForceMode.Acceleration
        );
    }

    private void RotateTowards(
        Vector3 direction)
    {
        Vector3 forward =
            -hips.transform.up;

        forward.y = 0f;
        forward.Normalize();

        Vector3 torque =
            Vector3.Cross(
                forward,
                direction
            );

        hips.AddTorque(
            Vector3.up *
            torque.y *
            turnTorque,
            ForceMode.Acceleration
        );
    }

    private void KeepUpright()
    {
        Vector3 tiltTorque =
            Vector3.Cross(
                -hips.transform.up,
                Vector3.up
            );

        hips.AddTorque(
            tiltTorque *
            uprightTorque,
            ForceMode.Acceleration
        );
    }
    private void OnDrawGizmos()
    {
        if (hips == null) return;

        // Red = current forward being used for rotation
        Gizmos.color = Color.red;
        Gizmos.DrawRay(hips.position, hips.transform.forward * 2f);

        // Blue = right axis
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(hips.position, hips.transform.right * 2f);

        // Yellow for up
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(hips.position, hips.transform.up * 2f);
        // Green = direction to target
        if (target != null)
        {
            Gizmos.color = Color.green;
            Vector3 toTarget = (target.position - hips.position);
            toTarget.y = 0;
            Gizmos.DrawRay(hips.position, toTarget.normalized * 2f);
        }
    }
}