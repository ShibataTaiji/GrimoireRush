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

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject); // シーン遷移時に破棄されないように設定
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    public void AddAttackValue(int value)
    {
        _attackValue += value;
    }
    
    public void AddBuff()
    {
        _attackValue += _attackValue / 2;
    }
}
