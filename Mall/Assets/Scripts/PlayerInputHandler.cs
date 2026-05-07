using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Creature playerCreature;
    public ThrowableLauncher throwableLauncher;
    public GameObject inventory;
    public FirstPersonCamera playerCamera;
    public EquipWeaponHandler equipWeaponHandler;
    public bool isEnabled = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Quaternion rotation = Quaternion.Euler(0,90,0);
        Vector3 aVector = Vector3.forward;
        Vector3 bVector = rotation * aVector;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isEnabled)
        {
            return;
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            inventory.SetActive(!inventory.activeSelf);
            bool inventoryOpen = inventory.activeSelf;

            Cursor.lockState = inventoryOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = inventoryOpen;
        }
        if (inventory.activeSelf)
        {
            return;
        }
        Vector3 direction = new Vector3(0, 0, 0);
        if (Keyboard.current.wKey.isPressed)
        {
            direction.z += 1;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            direction.x -= 1;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            direction.z -= 1;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            direction.x += 1;
        }
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            playerCreature.Jump();
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {   
            if(throwableLauncher.enabled == true)
                    throwableLauncher.Throw();
            Animator anim = equipWeaponHandler.currentHandItem?.GetComponentInChildren<Animator>();
            anim?.SetTrigger("Shoot");
        }
        direction = playerCamera.cameraTransform.TransformDirection(direction);
        if(!playerCreature.noclipEnabled)
        {
            direction.y = 0;
        }
        playerCreature.Move(direction);

        // Camera Control
        playerCamera.AdjustRotation(Mouse.current.delta.x.value, Mouse.current.delta.y.value);
        playerCreature.RotatePlayerForCamera(playerCamera.cameraTransform);

    }
}
