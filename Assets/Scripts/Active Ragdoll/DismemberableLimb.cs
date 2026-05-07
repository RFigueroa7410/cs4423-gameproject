using UnityEngine;

public class DismemberableLimb : MonoBehaviour
{
    public ActiveRagdollMuscle muscle;
    public SkinnedMeshRenderer[] meshes;

    public bool isSevered = false;

    void OnJointBreak(float force)
    {
        Sever();
    }
    void Sever()
    {
        if (isSevered)
        {
            return;
        }
        isSevered = true;
        if (muscle != null)
        {
            muscle.enabled = false;
        }
        if (meshes != null)
        {
            foreach(SkinnedMeshRenderer mesh in meshes)
            {
                mesh.enabled = false;
            }
        }
        Debug.Log($"{gameObject.name} severed.");
    }
}
