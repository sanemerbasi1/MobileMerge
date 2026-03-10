using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewItemData", menuName = "Merge Game/Item Data")]
public class ItemData : ScriptableObject
{
    public string typeID; 
    public Sprite itemSprite;
    public int level;
    public bool isProducer; 

    [Tooltip("The data for the item this becomes after merging")]
    public ItemData nextLevelData; 

    [Tooltip("Items this producer can spawn")]
    public List<ItemData> possibleSpawns; 
}