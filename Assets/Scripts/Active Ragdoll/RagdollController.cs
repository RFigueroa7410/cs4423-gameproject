using UnityEngine;
using UnityEngine.InputSystem;

public class RagdollController : MonoBehaviour, IExplodable
{
    BalanceController _balanceController;
    ActiveRagdollMuscle[] _muscles;
    Rigidbody[] rbodies;
    AIRagdollController ragdollController;
    SimpleAIMovement animatorController;
    public Animator _animator;
    public bool isDead;
    int hp = 3;
  
    void Awake()
    {
        _balanceController = GetComponentInParent<BalanceController>();
        _muscles = GetComponentsInChildren<ActiveRagdollMuscle>();
        rbodies = GetComponentsInChildren<Rigidbody>();
        ragdollController = GetComponentInParent<AIRagdollController>();
        animatorController = GetComponentInChildren<SimpleAIMovement>();
    }
    void EnableFreeRagdoll()
    {
        
        _balanceController.StopBalance();
        foreach (var bodypart in _muscles)
        {
            bodypart.FreeJoint();
            //bodypart.enabled = false;
        }

    }
    public void Explode(
        Vector3 explosionCenter,
        float force,
        float radius,
        float upwardsModifier
    )
        
    {
        Debug.Log("zombie explode");
        Die();
        foreach (Rigidbody rb in rbodies)
        {
            rb.AddExplosionForce(
                force,
                explosionCenter,
                radius,
                upwardsModifier,
                ForceMode.Impulse
            );
        }
    }
    public void Hit(ActiveRagdollMuscle bodyPart, Vector3 forceDirection, float forceMagnitude)
    {
        hp--;
        forceDirection.Normalize();
        Vector3 force = forceMagnitude * forceDirection;
        Rigidbody hitRigidbody = bodyPart.GetComponentInParent<Rigidbody>();
        hitRigidbody.AddForce(force, ForceMode.Impulse);
        if (hp <= 0)
            Die();
    }
    void Die()
    {   
        if (isDead)
        {
            return;
        }
        isDead = true;
        _animator.enabled = false;
        ragdollController.enabled = false;
        animatorController.enabled = false;
        EnableFreeRagdoll();
    }
}
