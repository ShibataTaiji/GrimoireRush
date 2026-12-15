using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PlayerData
{
    public float EXCoolTime = 0;
    public int MaxHP = 400;
    public int HP = 400;
    public int AttackValue = 0;
    public int AddHP = 0;
    public int MagicBookCount = 0;
    public int BuffMagnification = 2;
    public int AddHPVolume = 20;

    public void Update()
    {
        if (EXCoolTime > 0)
        {
            EXCoolTime -= Time.deltaTime;
            return;
        }

        EXCoolTime = 0;
    }

    public void AbbreviationCoolTime(float time,PlayerType type)
    {
        Player player = PhotonNetwork.CurrentRoom?.GetPlayer((int)type + 1);
        EXCoolTime = ExCooldownSync.GetRemaining(player);
        Debug.Log("時短前:" + EXCoolTime);
        Debug.Log("時短量" + time);
        EXCoolTime = Mathf.Max(0, EXCoolTime - time);
        Debug.Log("時短後:"+EXCoolTime);
        ExCooldownSync.NotifyUsed(EXCoolTime);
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