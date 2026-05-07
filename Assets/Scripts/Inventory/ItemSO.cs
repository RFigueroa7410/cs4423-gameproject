using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "New Item")]
public class ItemSO : ScriptableObject
{
    public enum ItemType
    {
        Consumable,
        Shootable,
        Equipable,
        Throwable
    }
    public ItemType itemType;
    public string itemName;
    public Sprite icon;
    public int maxStackSize;
    public GameObject ItemPrefab;
    public GameObject handItemPrefab;
}
