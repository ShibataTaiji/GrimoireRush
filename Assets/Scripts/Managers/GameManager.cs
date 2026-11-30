using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GameManager>();

                if (_instance == null)
                {
                    GameObject obj = new GameObject("GameManager");
                    _instance = obj.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    private int HP;
    private int _attackValue;
   
    public void AddAttackValue(int value)
    {
        _attackValue += value;
    }
    
    public void AddBuff()
    {
        _attackValue += _attackValue / 2;
    }
}

public class PlayerState
{
    public int Hp = 100;
    public int Attack;
    public string PlayerNumber; 
}
