using System.Collections.Generic;


public class PlayerData
{
    public int HP => _hp;
    public Dictionary<PlayerType, PlayerData> Player = new();

    private PlayerType _type;
    private int _hp;
    private int _dience;
    private int _heal;
}

public enum PlayerType
{
    player1,
    player2
}