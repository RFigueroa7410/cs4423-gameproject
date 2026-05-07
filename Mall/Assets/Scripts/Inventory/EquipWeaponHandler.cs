using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class EquipWeaponHandler : MonoBehaviour
{
    public GameObject hotbarSlotParent;
    public Transform hand;
    public GameObject currentHandItem;
    int equippedHotbarIndex = -1;
    int prevHotbarIndex = -1;
    Creature player;
    List<Slot> hotbarSlots = new();
    PlayerInputActions inputActions;

    void Awake()
    {
        Debug.Log("hlo");
        player = GetComponentInParent<Creature>();
        hotbarSlots.AddRange(hotbarSlotParent.GetComponentsInChildren<Slot>());
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        inputActions.Inventory.Enable();
        inputActions.Inventory.HotbarSelect.performed += OnHotbarSelect;
    }

    void OnDisable()
    {
        inputActions.Inventory.HotbarSelect.performed -= OnHotbarSelect;
        inputActions.Inventory.Disable();
    }

    void OnHotbarSelect(InputAction.CallbackContext context)
    {
        Debug.Log("OnHotbarSelect fired. Control: " + context.control.displayName);

        if (int.TryParse(context.control.displayName, out int keyNumber))
        {
            Debug.Log("Parsed key number: " + keyNumber + " → index " + (keyNumber - 1));

            prevHotbarIndex = equippedHotbarIndex;
            equippedHotbarIndex = keyNumber - 1;

            Debug.Log("prev: " + prevHotbarIndex + " current: " + equippedHotbarIndex);

            if (prevHotbarIndex != equippedHotbarIndex)
            {
                Debug.Log("Calling EquipHandItem");
                EquipHandItem();
            }
            else
            {
                Debug.Log("Skipped - same index");
            }
        }
        else
        {
            Debug.Log("Failed to parse: " + context.control.displayName);
        }
    }

    GameObject SpawnItem(GameObject itemPrefab, Transform position)
    {
        GameObject spawnItem = Instantiate(itemPrefab, position);
        spawnItem.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        return spawnItem;
    }

    void EquipHandItem()
    {
        if (currentHandItem != null)
            Destroy(currentHandItem);

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        if (!equippedSlot.HasItem())
            return;

        ItemSO itemSO = equippedSlot.GetItem();
        if (itemSO.handItemPrefab == null)
            return;

        player.SetEquippedItem(itemSO);
        currentHandItem = SpawnItem(itemSO.handItemPrefab, hand);
    }
}