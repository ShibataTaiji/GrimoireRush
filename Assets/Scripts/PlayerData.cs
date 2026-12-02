using Photon.Pun;


public class PlayerData
{
    public int HP = 100;
    public int AttackValue = 0;
    public int DefenseValue = 0;
    public int AddHP = 0;

    public void OnDie()
    {
        if (HP <= 0)
        {
            InGameManager.Instance.IsClick = false;
            HP = 0;
            FadeManager.Instance.FadeOutLoadScene("ResultScene");
        }
    }
}

public enum PlayerType
{
    Player1,
    Player2
}