using UnityEngine;
using UnityEngine.InputSystem;

public class Explosive : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float explosionRadius = 5f;
    public float explosionForce = 2000f;
    public float upwardsModifier = 1.5f;

    [Header("Debug")]
    public bool explodeOnStart = false;

    void Start()
    {
        if (explodeOnStart)
            Explode();
    }
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("explode");
            Explode();
        }
    }
    public void Explode()
    {
        Vector3 explosionPosition = transform.position;

        Collider[] hits = Physics.OverlapSphere(
            explosionPosition,
            explosionRadius
        );

        foreach (Collider hit in hits)
        {
            IExplodable explodable =
                hit.GetComponentInParent<IExplodable>();
                
            if (explodable != null)
            {
                explodable.Explode(
                    transform.position,
                    explosionForce,
                    explosionRadius,
                    upwardsModifier
                );
            }
        }

        // Optional: destroy explosive object
        //Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
