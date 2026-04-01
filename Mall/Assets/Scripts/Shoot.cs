using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameManager gameManager;
    public float forceMagnitude;

    [SerializeField]
    private float _maximumForceTime;

    public Camera _camera;

    void Awake()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hitInfo))
            {
                Zombie zombie = hitInfo.collider.GetComponentInParent<Zombie>();

                if (zombie != null)
                {
                    gameManager.updateKillCnt();
                    Vector3 forceDirection = zombie.transform.position - _camera.transform.position;
                    forceDirection.y = 0.4f;

                    forceDirection.Normalize();
                    forceDirection = Quaternion.Euler(0, -90, 0) * forceDirection;
                    Vector3 force = forceMagnitude * forceDirection;

                    zombie.TriggerRagdoll(force, hitInfo.point);
                }
            }
        }
    }
}