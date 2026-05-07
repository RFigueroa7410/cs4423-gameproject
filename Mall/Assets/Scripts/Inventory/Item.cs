using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemProximity
    {
        tooFar,
        vicinity,
        inventory
    }
    public ItemProximity itemProximity = ItemProximity.tooFar;
    public ItemSO item;
    public int quantity;

}
