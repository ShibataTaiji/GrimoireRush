using Photon.Pun;
using UnityEngine;

public class InGameManager : MonoBehaviour
{
    private static InGameManager _instance;

    public static InGameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<InGameManager>();

                if (_instance == null)
                {
                    GameObject obj = new GameObject("GameManager");
                    _instance = obj.AddComponent<InGameManager>();
                }
            }
            return _instance;
        }
    }

    private int _hp = 100;
    private int _attackValue;

    public PlayerType MyType { get; private set; }

    void Start() // InGameシーンで実行
    {
        MyType = PhotonNetwork.LocalPlayer.ActorNumber == 1
            ? PlayerType.Player1
            : PlayerType.Player2;

        Debug.Log($"自分は {MyType}");
    }

    public static PlayerType GetMyType()
    {
        return PhotonNetwork.LocalPlayer.ActorNumber == 1
            ? PlayerType.Player1
            : PlayerType.Player2;
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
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
