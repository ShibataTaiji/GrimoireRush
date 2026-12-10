using UnityEngine;

public class PlayerData
{
    public float EXCoolTime = 5;
    public int MaxHP = 400;
    public int HP = 400;
    public int AttackValue = 0;
    public int AddHP = 0;
    public int MagicBookCount = 0;
    public int BuffMagnification = 2;
    public int AddHPVolume = 20;


    public void SetCoolTime(int time)
    {
        EXCoolTime = time;
    }

    public void Update()
    {
        if (EXCoolTime > 0)
        {
            EXCoolTime -= Time.deltaTime;
            return;
        }

        EXCoolTime = 0;
    }

    public void ResetCounter()
    {
        MagicBookCount = 0;
    }

    public void PullVolume(Sprite sprite)
    {
        var data = InGameManager.Instance.ItemDataBase;
        PartType type = data.GetType(sprite);
        Debug.Log(type);

        switch (type)
        {
            case PartType.Attack:
                AttackValue -= 10;
                break;
            case PartType.Heal:
                AddHP -= AddHPVolume;
                break;
        }
    }
}

public enum PlayerType
{
    Player1,
    Player2
}