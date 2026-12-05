using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDataBase", menuName = "Scriptable Objects/ItemDataBase")]
public class ItemDataBase : ScriptableObject
{
    public List<ItemData> ItemDatas;
    public List<ItemData> HaveItem;
    public PartType Type => _clickPart;
    private PartType _clickPart;

    public void ChangePart(Item item)
    {
        _clickPart = item.Type;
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

    public Sprite GetIcon()
    {
        foreach (var itemData in ItemDatas)
        {
            if (itemData.ItemType == _clickPart)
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
