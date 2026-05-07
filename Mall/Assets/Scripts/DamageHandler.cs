using UnityEngine;

public class DamageHandler : MonoBehaviour
{
    public Health health;
    
    public void OnTriggerEnter(Collider other)
    {
        if (!health.gameObject.activeInHierarchy)
        {
            return;
        }
        if (!other.CompareTag("Damager"))
        {
            return;
        }
        health.receiveDamage();

    }


}
