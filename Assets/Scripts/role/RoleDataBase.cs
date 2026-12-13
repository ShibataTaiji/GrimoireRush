using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "RoleDataBase", menuName = "Scriptable Objects/RoleDataBase")]
public class RoleDataBase : ScriptableObject
{
    public List<Role> Roles;
}

[System.Serializable]
public class Role
{
    [TextArea]
    public string Name;
    [TextArea]
    public string EffectSentence;
    public List<Effect> Effects;
    public PartType[] Types = new PartType[3];

    public bool Matches(IList<PartType> slots,TextMeshProUGUI text)
    {
        var a = Types.OrderBy(x => x);
        var b = slots.OrderBy(x => x);

        if (!a.SequenceEqual(b)) return false;

        if (text != null)
        {
            text.text = Name;
        }
        return true;
    }

    public void OnApply()
    {
        foreach(var effect in Effects)
        {
            effect.Executor.ChangeState(this);
        }
    }
}

public enum EffectType
{
    Damage,
    Heal,
    Buff,
    TimeSaving,
    DamageDealtMultiplier,
    HealMultiplier
}