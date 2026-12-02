using Photon.Pun;
using Unity.Collections;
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
    public bool IsClick = false;
    public PlayerData PlayerData => _playerData;

    public PlayerType MyType()
    {
        return PhotonNetwork.LocalPlayer.ActorNumber == 1
            ? PlayerType.Player1
            : PlayerType.Player2;
    }

    public PlayerType GetPlayerType(Photon.Realtime.Player player)
    {
        int index = System.Array.IndexOf(PhotonNetwork.PlayerList, player);
        return index == 0 ? PlayerType.Player1 : PlayerType.Player2;
    }

    public bool isCheckMyType(PlayerType type) =>  MyType() == type;
    public ItemSpawner ItemSpawner => _itemSpawner;

    [SerializeField]
    private ItemSpawner _itemSpawner;
    [SerializeField]
    private PlayerUI[] _playersUI;
    private PlayerData _playerData = new PlayerData();

    private void Start()
    {
        foreach (var playerUI in _playersUI)
        {
            playerUI.StartAction(this);
        }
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
    
    public void Reset()
    {
        _playerData.AttackValue = 0;
        _playerData.DefenseValue = 0;
        _playerData.AddHP = 0;
    }

    public void AddDamage(int value)
    {
        value -= _playerData.DefenseValue;

        if (value > 0)
        {
            _playerData.HP -= value;
        }
    }

    public void AddDefense(int value)
    {
        _playerData.DefenseValue += value;
    }

    public void AddHeal(int value)
    {
        _playerData.AddHP += value;
    }

    public void AddAttackValue(int value)
    {
        _playerData.AttackValue += value;
    }
    
    public void AddBuff()
    {
        _playerData.AttackValue += _playerData.AttackValue / 2;
    }

    public void AddItem()
    {
        foreach(var player in _playersUI)
        {
            if (player.Type == MyType())
            {
                player.Display.AddItem(this);
            }
        }
    }
}
