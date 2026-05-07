using UnityEngine;

public class SimpleAIMovement : MonoBehaviour
{
    public Transform target;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 5f;
    public float stopDistance = 1.5f;

    void Update()
    {
        if (target == null)
            return;

        // Direction to target
        Vector3 direction =
            target.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        // Rotate toward target
        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

        // Move toward target
        float distance =
            direction.magnitude;

        if (distance > stopDistance)
        {
            transform.position +=
                transform.forward *
                moveSpeed *
                Time.deltaTime;
        }
    }
}