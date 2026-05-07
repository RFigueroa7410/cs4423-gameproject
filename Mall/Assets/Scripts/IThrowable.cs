using UnityEngine;

public interface IThrowable
{
    void Throw(
        Camera camera,
        float force,
        float upwardsModifier
    );
}