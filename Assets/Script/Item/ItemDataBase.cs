using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDataBase", menuName = "Scriptable Objects/ItemDataBase")]
public class ItemDataBase : ScriptableObject
{
    public List<ItemData> ItemDatas;

    public void JudgeItemData()
    {
        foreach(var item in ItemDatas)
        {

        }
    }
}

[Serializable]
public class ItemData
{
    public Sprite ItemIcon;
    public string ItemName;
}
