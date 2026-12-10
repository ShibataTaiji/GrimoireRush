using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDataBase", menuName = "Scriptable Objects/ItemDataBase")]
public class ItemDataBase : ScriptableObject
{
    public List<ItemData> ItemDatas;
    public List<ItemData> HaveItem;
    private int _haveItemID;

    public void ChangePart(Item item)
    {
        _haveItemID = (int)item.Type;
    }

    public void ResetHaveItem()
    {
        HaveItem.Clear();
    }

    public Sprite GetTypeIcon(PartType type)
    {
        foreach (var itemData in ItemDatas)
        {
            if (itemData.ItemType == type)
            {
                return itemData.ItemIcon;
            }
        }

        return null;
    }

    public PartType GetType(Sprite sprite)
    {
        foreach (var itemData in ItemDatas)
        {
            if (itemData.ItemIcon == sprite)
            {
                return itemData.ItemType;
            }
        }

        return PartType.Null;
    }

    public Sprite GetIcon(int id)
    {
        var type = (PartType)id;
        foreach (var itemData in ItemDatas)
        {
            if (itemData.ItemType == type)
            {
                return itemData.ItemIcon;
            }
        }

        return null;
    }
}

[Serializable]
public class ItemData
{
    public Sprite ItemIcon;
    public PartType ItemType;
}
