using UnityEngine;

public class PickupTrigger : MonoBehaviour
{
    public Inventory inventory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnTriggerEnter(Collider other)
    {
        if (inventory == null)
        {
            Debug.Log("Inventory Not Initialized");
            return;
        }

        if (!other.CompareTag("Item"))
        {
            return;
        }
 
        Item item = other.GetComponent<Item>();
        
        if(item == null)
        {
            Debug.Log("item not found");
            return;
        }
        if (item.itemProximity == Item.ItemProximity.vicinity)
        {
            return;
        }
        item.itemProximity = Item.ItemProximity.vicinity;
        inventory.HandlePickup(item);
    }
    void OnTriggerExit(Collider other)
    {
        if (inventory == null)
        {
            Debug.Log("Inventory Not Initialized");
            return;
        }
        if (!other.CompareTag("Item"))
        {
            return;
        }
        Item item = other.GetComponent<Item>();
        if (item == null)
        {
            Debug.Log("item not found");
            return;
        }
        item.itemProximity = Item.ItemProximity.tooFar;
        inventory.HandleWalkAway();
    }
}


