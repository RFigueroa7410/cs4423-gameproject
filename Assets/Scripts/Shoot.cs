using UnityEngine.InputSystem;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    public float forceMagnitude;

    public Transform shootOrigin;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = new(shootOrigin.position, shootOrigin.forward);

            if (Physics.Raycast(ray, out RaycastHit hitInfo))
            {
                ActiveRagdollMuscle bodyPart = hitInfo.collider.GetComponentInParent<ActiveRagdollMuscle>();

                if (bodyPart != null)
                {
                    Vector3 forceDirection = bodyPart.transform.position - shootOrigin.position;
                    RagdollController body = bodyPart.GetComponentInParent<RagdollController>();
                    body.Hit(bodyPart, forceDirection, forceMagnitude);
                }
            }
        }
    }
    void OnDrawGizmos()
    {
        if (shootOrigin == null) return;

        Ray ray = new Ray(shootOrigin.position, shootOrigin.forward);

        if (Physics.Raycast(ray, out RaycastHit hitInfo))
        {
            // Green line to the hit point
            Gizmos.color = Color.green;
            Gizmos.DrawRay(shootOrigin.position, shootOrigin.forward * hitInfo.distance);

            // Yellow sphere at the hit point
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(hitInfo.point, 0.1f);
        }
        else
        {
            // Red line if nothing is hit
            Gizmos.color = Color.red;
            Gizmos.DrawRay(shootOrigin.position, shootOrigin.forward * 10f);
        }
    }
}