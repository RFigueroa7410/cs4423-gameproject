using UnityEngine;

public class BoneMapper : MonoBehaviour
{
    public Transform animatedRoot;
    public Transform physicsRoot;

    void Start()
    {
        MapBones(animatedRoot, physicsRoot);
    }

    void MapBones(Transform anim, Transform phys)
    {
        foreach (Transform physChild in phys)
        {
            Transform animChild = anim.Find(physChild.name);

            if (animChild != null)
            {
                var muscle = physChild.GetComponent<ActiveRagdollMuscle>();
                if (muscle != null)
                {
                    muscle.targetBone = animChild;
                }

                MapBones(animChild, physChild);
            }
        }
    }
}