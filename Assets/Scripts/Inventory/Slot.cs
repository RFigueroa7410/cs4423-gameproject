using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum slotType
    {
        Inventory,
        Vicinity,
        Hotbar,
        Equipped
    };
    public bool isHovering;
    public int itemQuantity;
    public slotType slot_type;
    float equippedOpacity;
    float normalOpacity;
    ItemSO heldItem;
    Image iconImage;
    TextMeshProUGUI quantityText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        iconImage = transform.GetChild(0).GetComponent<Image>();
        quantityText = transform.GetChild(2).GetComponent<TextMeshProUGUI>();
        
    }
    public bool HasItem()
    {
        return heldItem != null;
    }
    public ItemSO GetItem()
    {
        return heldItem;
    }
    public void SetItem(ItemSO item, int amount = 1)
    {
        heldItem = item;
        itemQuantity = amount;
        UpdateSlot();
    }
    public void UpdateSlot()
    {
        if(heldItem != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = heldItem.icon;
            quantityText.text = itemQuantity.ToString();
        }
        else
        {
            iconImage.enabled = false;
            quantityText.text = "";
        }
    }
    public int AddQuantity(int qtyToAdd)
    {
        itemQuantity += qtyToAdd;
        UpdateSlot();
        return itemQuantity;
    }
    public int RemoveQuantity(int qtyToAdd)
    {
        itemQuantity -= qtyToAdd;
        if(itemQuantity <= 0)
        {
            ClearSlot();
        }
        else
        {
            UpdateSlot();
        }
        
        return itemQuantity;
    }
    public void ClearSlot()
    {
        heldItem = null;
        itemQuantity = 0;
        UpdateSlot();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
    }
}
