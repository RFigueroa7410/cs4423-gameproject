using System.Xml.Schema;
using NUnit.Framework;
using UnityEngine;

public class ActiveRagdollMuscle : MonoBehaviour
{
    public Transform targetBone;
    ConfigurableJoint joint;
    Quaternion initialRotation;

    void Start()
    {
        joint = GetComponent<ConfigurableJoint>();
        initialRotation = transform.localRotation;
    }
    public void FreeJoint()
    {
        JointDrive jointDrive = new JointDrive
        {
            positionSpring = 0f,
            positionDamper = 0f,
            maximumForce = 0f
        };
        joint.angularXDrive = joint.angularYZDrive = jointDrive;
    }

    void FixedUpdate()
    {
        // Calculate the rotation expressed by the joint's axis and secondary axis
        var right = joint.axis;
        var forward = Vector3.Cross(joint.axis, joint.secondaryAxis).normalized;
        var up = Vector3.Cross(forward, right).normalized;
        Quaternion worldToJointSpace = Quaternion.LookRotation(forward, up);

        // Transform into world space
        Quaternion resultRotation = Quaternion.Inverse(worldToJointSpace);

        // Counter-rotate and apply the new local rotation.
        // Joint space is the inverse of world space, so we need to invert our value
        
        resultRotation *= Quaternion.Inverse(targetBone.localRotation) * initialRotation;
        

        // Transform back into joint space
        resultRotation *= worldToJointSpace;

        // Set target rotation to our newly calculated rotation
        joint.targetRotation = resultRotation;
    }
}