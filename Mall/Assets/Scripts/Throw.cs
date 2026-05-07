using UnityEngine;


public class ThrowableLauncher : MonoBehaviour
{
    /// <summary>
    /// i think this is vibe coded too idr
    /// </summary>
    [Header("Throw Setup")]
    public GameObject explosivePrefab;
    public Transform throwPoint;

    [Header("Throw Force")]
    public float throwForce = 15f;
    public float upwardArc = 2f;

    public void Throw()
    {
        if (explosivePrefab == null || throwPoint == null)
            return;

        GameObject explosive = Instantiate(
            explosivePrefab,
            throwPoint.position,
            Quaternion.identity
        );

        Rigidbody rb = explosive.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 throwDirection =
                throwPoint.forward +
                (throwPoint.up * upwardArc);

            rb.AddForce(
                throwDirection.normalized * throwForce,
                ForceMode.Impulse
            );
        }
    }
}
