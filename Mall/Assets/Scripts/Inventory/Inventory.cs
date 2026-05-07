using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public Image dragIcon;
    public GameObject hotbarSlotParent;
    public GameObject inventorySlotParent;
    //public GameObject vicintySlotParent;
   
    [Header("Input")]
    public InputActionReference dragAction;
    Slot draggedSlot = null;
    bool isDragging = false;
    public List<Slot> inventorySlots = new List<Slot>();
    public List<Slot> hotbarSlots = new List<Slot>();
    //public List<Slot> vicinitySlots = new List<Slot>();
    public List<Slot> allSlots = new List<Slot>();

    void Awake()
    {
        inventorySlots.AddRange(inventorySlotParent.GetComponentsInChildren<Slot>());
        hotbarSlots.AddRange(hotbarSlotParent.GetComponentsInChildren<Slot>());
        //vicinitySlots.AddRange(vicintySlotParent.GetComponentsInChildren<Slot>());

        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotbarSlots);
        //allSlots.AddRange(vicinitySlots);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        
        UpdateDragItemPosition();
    }
    void OnEnable()
    {
        dragAction.action.Enable();

        dragAction.action.started += OnDragStarted;
        dragAction.action.canceled += OnDragReleased;
    }
    void OnDisable()
    {
        dragAction.action.started -= OnDragStarted;
        dragAction.action.canceled -= OnDragReleased;

        dragAction.action.Disable();

    }

    public void AddItem(List<Slot> slots, ItemSO itemToAdd, int qty)
    {
        int remaining = qty;
        foreach(Slot slot in slots)
        {
            if (slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                int currentAmount = slot.itemQuantity;
                int maxStack = itemToAdd.maxStackSize;

                if(currentAmount < maxStack)
                {
                    int spaceLeft = maxStack - currentAmount;
                    int qtyToAdd = Mathf.Min(spaceLeft, remaining);

                    slot.SetItem(itemToAdd, currentAmount + qtyToAdd);
                    remaining -= qtyToAdd;

                    if(remaining <= 0)
                    {
                        return;
                    }
                }
            }
        }
        foreach (Slot slot in slots)
        {
            if (!slot.HasItem())
            {
                int qtyLeft = Mathf.Min(itemToAdd.maxStackSize, remaining);
                slot.SetItem(itemToAdd, qtyLeft);
                remaining -= qtyLeft;
                
                if (remaining <= 0)
                {
                    return;
                }
            }
        }
        if(remaining > 0)
        {
            Debug.Log("Inventory Full! Could not add " + remaining + " of " + itemToAdd.itemName);
        }
    }
    void OnDragStarted(InputAction.CallbackContext context)
    {
        Debug.Log("dragstarted");

        StartDrag();
    }
    void StartDrag()
    {     
        Slot hovered = GetHoveredSlots();
        if (hovered != null && hovered.HasItem())
        {
            
            draggedSlot = hovered;
            isDragging = true;
            dragIcon.sprite = hovered.GetItem().icon;
            dragIcon.color = new Color(1,1,1, 0.5f);
            dragIcon.enabled = true;
            
        }

           
    }
    void OnDragReleased(InputAction.CallbackContext context)
    {
        Debug.Log("dragreleased");
        EndDrag();
    }
    void EndDrag()
    {
        if (!isDragging)
        {
            return;
        }

        Slot hovered = GetHoveredSlots();

        if (hovered != null)
        {
            Drop(draggedSlot, hovered);
        }
        dragIcon.enabled = false;
        draggedSlot = null;
        isDragging = false;

    }
    Slot GetHoveredSlots()
    {
        foreach (Slot s in allSlots)
        {
            if(s.isHovering)
            {
                return s;
            }
        }
        return null;
    }
    
    void Drop(Slot from, Slot to)
    {
        if(from == to)
        {
            return;
        }
        if(to.HasItem() && to.GetItem() == from.GetItem()) //stack items
        {
            int max = to.GetItem().maxStackSize;
            int space = max - to.itemQuantity;

            if(space > 0)
            {
                int move = Mathf.Min(space, from.itemQuantity);

                to.SetItem(to.GetItem(), to.itemQuantity + move);
                from.SetItem(from.GetItem(), from.itemQuantity - move);

                if(from.itemQuantity <= 0)
                    from.ClearSlot();
                return;
            }
        }
        if(to.HasItem()) //swap items
        {
            ItemSO tempItem = to.GetItem();
            int tempAmount = to.itemQuantity;

            to.SetItem(from.GetItem(), from.itemQuantity);
            from.SetItem(tempItem, tempAmount);
            return;
        }

        to.SetItem(from.GetItem(), from.itemQuantity);
        from.ClearSlot();
    }
    void UpdateDragItemPosition()
    {
        if (isDragging)
        {
            dragIcon.transform.position = Mouse.current.position.ReadValue();
        }
    }
    
    public void HandleWalkAway()
    {
        
    }
    public void HandlePickup(Item pickup)
    {
        AddItem(allSlots, pickup.item, pickup.quantity);
        Destroy(pickup.gameObject);
    }
   

    GameObject SpawnItem(GameObject itemPrefab, Transform position)
    {
        GameObject spawnItem = Instantiate(itemPrefab, position);
        spawnItem.transform.localPosition = Vector3.zero;
        spawnItem.transform.localRotation = Quaternion.identity;
        return spawnItem;
    }
   
}
