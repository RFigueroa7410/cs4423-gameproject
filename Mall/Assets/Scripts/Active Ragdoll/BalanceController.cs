using UnityEngine;

public class BalanceController : MonoBehaviour
{
    public enum BALANCE_MODE
    {
        UPRIGHT_TORQUE,
        MANUAL_TORQUE,
        STABILIZER_JOINT,
        FREEZE_ROTATIONS,
        NONE,
    }
    public Rigidbody PhysTorso;
    public Transform AnimatedTorso;
    [Header("--- GENERAL ---")]
    public float moveLean = 8f;
    [SerializeField] private BALANCE_MODE _balanceMode = BALANCE_MODE.STABILIZER_JOINT;
    public BALANCE_MODE BalanceMode { get { return _balanceMode; } }
    public float customTorsoAngularDrag = 0.05f;

    [Header("--- UPRIGHT TORQUE ---")]
    public float uprightTorque = 10000;
    [Tooltip("Defines how much torque percent is applied given the inclination angle percent [0, 1]")]
    public AnimationCurve uprightTorqueFunction;
    public float rotationTorque = 500;

    [Header("--- MANUAL TORQUE ---")]
    public float manualTorque = 500;
    public float maxManualRotSpeed = 5;

    private Vector2 _torqueInput;

    [Header("--- STABILIZER JOINT ---")]
    public float _positionSpring = 1000;
    public float _positionDamper = 50; 
    public float _maximumForce = 800;
    private GameObject _stabilizerGameobject;
    private Rigidbody _stabilizerRigidbody;
    private ConfigurableJoint _stabilizerJoint;

    [Header("--- FREEZE ROTATIONS ---")]
    [SerializeField] private float freezeRotationSpeed = 5;

    // --- ROTATION ---

    public Vector3 TargetDirection { get; set; }
    public Vector3 animatedUpAxis = Vector3.up;
    private Quaternion _targetRotation;



    private void Start()
    {
        UpdateTargetRotation();
        InitializeStabilizerJoint();
        StartBalance();
    }

    /// <summary> Creates the stabilizer GameObject with a Rigidbody and a ConfigurableJoint,
    /// and connects this last one to the torso. </summary>
    private void InitializeStabilizerJoint()
    {
        _stabilizerGameobject = new GameObject("Stabilizer", typeof(Rigidbody), typeof(ConfigurableJoint));
        _stabilizerGameobject.transform.parent = PhysTorso.transform.parent;
        _stabilizerGameobject.transform.rotation = PhysTorso.rotation;

        _stabilizerJoint = _stabilizerGameobject.GetComponent<ConfigurableJoint>();
        _stabilizerRigidbody = _stabilizerGameobject.GetComponent<Rigidbody>();
        _stabilizerRigidbody.isKinematic = true;

        var joint = _stabilizerGameobject.GetComponent<ConfigurableJoint>();
        joint.connectedBody = PhysTorso;
    }

    private void FixedUpdate()
    {
        UpdateTargetRotation();
        ApplyCustomDrag();

        switch (_balanceMode)
        {
            case BALANCE_MODE.UPRIGHT_TORQUE:
                Vector3 desiredUp;
                
                if (AnimatedTorso != null)
                {
                    desiredUp = AnimatedTorso.TransformDirection(animatedUpAxis);
                }
                else
                {
                    desiredUp = Vector3.up;
                }
                Debug.DrawRay(PhysTorso.position, desiredUp, Color.green);
                var balancePercent = Vector3.Angle(
                    PhysTorso.transform.up,
                    desiredUp
                ) / 180;

                var rot = Quaternion.FromToRotation(
                    PhysTorso.transform.up,
                    desiredUp
                ).normalized;

                PhysTorso.AddTorque(new Vector3(rot.x, rot.y, rot.z)
                                                            * uprightTorque * balancePercent);

                var directionAnglePercent = Vector3.SignedAngle(PhysTorso.transform.forward,
                                    TargetDirection, Vector3.up) / 180;
                PhysTorso.AddRelativeTorque(0, directionAnglePercent * rotationTorque, 0);
                break;

            case BALANCE_MODE.FREEZE_ROTATIONS:
                var smoothedRot = Quaternion.Lerp(PhysTorso.rotation,
                                   _targetRotation, Time.fixedDeltaTime * freezeRotationSpeed);
                PhysTorso.MoveRotation(smoothedRot);

                break;

            case BALANCE_MODE.STABILIZER_JOINT:
                // Move stabilizer to player torso (useless, but improves clarity)
                _stabilizerRigidbody.MovePosition(PhysTorso.position);
                _stabilizerRigidbody.MoveRotation(_targetRotation);

                break;

            case BALANCE_MODE.MANUAL_TORQUE:
                if (PhysTorso.angularVelocity.magnitude < maxManualRotSpeed)
                {
                    var force = _torqueInput * manualTorque;
                    PhysTorso.AddRelativeTorque(force.y, 0, force.x);
                }

                break;

            default: break;
        }
        
    }
    
    private void UpdateTargetRotation()
    {
        Vector3 upReference = AnimatedTorso != null
        ? AnimatedTorso.up
        : Vector3.up;
        
        if (TargetDirection != Vector3.zero)
            _targetRotation = Quaternion.LookRotation(TargetDirection, upReference)
            * Quaternion.Euler(moveLean,0,0);
        else if (AnimatedTorso != null)
            _targetRotation = AnimatedTorso.rotation;
        else
            _targetRotation = Quaternion.identity;
    }

    private void ApplyCustomDrag()
    {
        var angVel = PhysTorso.angularVelocity;
        angVel -= (Mathf.Pow(angVel.magnitude, 2) * customTorsoAngularDrag) * angVel.normalized;
        PhysTorso.angularVelocity = angVel;
    }

    public void SetBalanceMode(BALANCE_MODE balanceMode)
    {
        if (_balanceMode == balanceMode)
        {
#if UNITY_EDITOR
            Debug.LogWarning("SetBalanceMode was called but the mode selected was the same as " +
                            "the current one. No changes made."); ;
#endif
            return;
        }

        StopBalance();
        _balanceMode = balanceMode;
        StartBalance();
    }

    /// <summary> Starts to balance depending on the balance mode selected </summary>
    private void StartBalance()
    {
        switch (_balanceMode)
        {
            case BALANCE_MODE.UPRIGHT_TORQUE:
                break;

            case BALANCE_MODE.FREEZE_ROTATIONS:
                PhysTorso.constraints = RigidbodyConstraints.FreezeRotation;
                break;

            case BALANCE_MODE.STABILIZER_JOINT:
                JointDrive jointDrive = new JointDrive
                {
                    positionSpring = _positionSpring,
                    positionDamper = _positionDamper,
                    maximumForce = _maximumForce
                };
                _stabilizerJoint.angularXDrive = _stabilizerJoint.angularYZDrive = jointDrive;
                break;

            case BALANCE_MODE.MANUAL_TORQUE:
                break;

            default: break;
        }
    }

    /// <summary> Cleans up everything that was being used for the current balance mode. </summary>
    public void StopBalance()
    {
        switch (_balanceMode)
        {
            case BALANCE_MODE.UPRIGHT_TORQUE:
                break;

            case BALANCE_MODE.FREEZE_ROTATIONS:
                PhysTorso.constraints = 0;
                break;

            case BALANCE_MODE.STABILIZER_JOINT:

                JointDrive jointDrive = new JointDrive
                {
                    positionSpring = 0,
                    positionDamper = 0,
                    maximumForce = 0
                };
                _stabilizerJoint.angularXDrive = _stabilizerJoint.angularYZDrive = jointDrive;
                break;

            case BALANCE_MODE.MANUAL_TORQUE:
                break;

            default: break;
        }
    }

    public void ManualTorqueInput(Vector2 torqueInput)
    {
        _torqueInput = torqueInput;
    }
}
