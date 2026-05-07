using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleMovementInputSystem : MonoBehaviour
{
    /// <summary>
    /// also vibe coded
    /// </summary>
    public Rigidbody hips;

    [Header("Input")]
    public InputActionReference moveAction;

    [Header("Movement")]
    public float moveForce = 50f;

    private Vector2 moveInput;

    void OnEnable()
    {
        moveAction.action.Enable();
    }

    void OnDisable()
    {
        moveAction.action.Disable();
    }

    void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        Vector3 forward = hips.transform.forward;
        Vector3 right = hips.transform.right;

        Vector3 moveDir = forward * moveInput.y + right * moveInput.x;
        hips.AddForce(moveDir * moveForce);
    }
}