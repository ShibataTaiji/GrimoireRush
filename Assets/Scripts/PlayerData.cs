using UnityEngine;

public class PlayerData
{
    public float EXCoolTime = 5;
    public int MaxHP = 400;
    public int HP = 400;
    public int AttackValue = 0;
    public int AddHP = 0;
    public int MagicBookCount = 0;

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
}

public enum PlayerType
{
    Player1,
    Player2
}