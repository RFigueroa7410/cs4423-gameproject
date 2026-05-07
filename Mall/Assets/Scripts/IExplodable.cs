using UnityEngine;

public interface IExplodable
{
    void Explode(
        Vector3 explosionCenter,
        float force,
        float radius,
        float upwardsModifier
    );
}