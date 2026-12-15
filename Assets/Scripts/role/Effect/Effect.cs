using UnityEngine;

[System.Serializable]
public class Effect
{
    [Header("攻撃力、回復量など")]
    public int Value = 0;
    [Header("役の効果")]
    public EffectType Type;
    public EffectExecutor Executor;

    public void SetExcecutor()
    {
        Executor = new(Type, Value);
    }
}

public class EffectExecutor
{
    public IEffect State => state;

    private Damage damage = new();
    private Heal heal = new();
    private DamageDealtMultiplier damageDealtMultiplier = new();
    private HealMultiplier healMultiplier = new();
    private TimeSaving timeSaving = new();
    private EffectType _type;
    private int _value;
    private IEffect state;

    public EffectExecutor(EffectType type, int value)
    {
        _type = type;
        _value = value;
    }

    public void ChangeState(Role role)
    {
        switch (_type)
        {
            case EffectType.Damage:
                state = damage;
                break;
            case EffectType.Heal:
                state = heal;
                break;
            case EffectType.DamageDealtMultiplier:
                state = damageDealtMultiplier;
                break;
            case EffectType.HealMultiplier:
                state = healMultiplier;
                break;
            case EffectType.TimeSaving:
                state = timeSaving;
                break;
        }

        state.OnEnter(_value);
    }
}

public class TimeSaving : IEffect
{
    public void OnEnter(int value)
    {
        InGameManager.Instance.PlayerData.AbbreviationCoolTime(
            value,
            InGameManager.Instance.MyType());
    }
}

public class Damage : IEffect
{
    public void OnEnter(int value)
    {
        InGameManager.Instance.AttackMotion(value);
        InGameManager.Instance.AddAttackValue(value);
    }
}

public class Heal : IEffect
{
    public void OnEnter(int value)
    {
        InGameManager.Instance.AddHP(value);
    }
}

public class DamageDealtMultiplier : IEffect
{
    public void OnEnter(int value)
    {
        InGameManager.Instance.DamageDealt = value;
    }
}

public class HealMultiplier : IEffect
{
    public void OnEnter(int value)
    {
        InGameManager.Instance.HealMultiplier = value;
    }
}

public interface IEffect
{
    public void OnEnter(int value);
}