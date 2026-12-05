using DG.Tweening;
using Photon.Pun;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameManager : MonoBehaviourPunCallbacks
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

    public bool isCheckMyType(PlayerType type) => MyType() == type;
    public int AttackValue => _playerData.AttackValue;
    public int MyID => _myID;
    public ItemSpawner[] ItemSpawner => _itemSpawner;

    [SerializeField]
    private ItemSpawner[] _itemSpawner;
    [SerializeField]
    private PlayerUI[] _playersUI;
    [SerializeField]
    private CharactorDataBase charactorDataBase;
    [SerializeField]
    private ItemDataBase _dataBase;
    private PlayerData _playerData = new PlayerData();
    private int _myID = 0;
    private bool _isInvincible = false;

    private void Start()
    {
        int enemyID = (int)PhotonNetwork.CurrentRoom.GetPlayer(PhotonNetwork.LocalPlayer.ActorNumber == 1 ? 2 : 1).CustomProperties["CharacterID"];
        _myID = (int)PhotonNetwork.LocalPlayer.CustomProperties["CharacterID"];

        foreach (var playerUI in _playersUI)
        {
            playerUI.StartAction(this);

            if (playerUI.Type == MyType())
            {
                var Icon = charactorDataBase.CharactorDatas[_myID].CharactorIcon;
                playerUI.Icon.sprite = Icon;
                playerUI.Extra.ChangeState(_myID);
            }
            else
            {
                var Icon = charactorDataBase.CharactorDatas[enemyID].CharactorIcon;
                playerUI.Icon.sprite = Icon;
                playerUI.Extra.ChangeState(enemyID);
            }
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

        FadeManager.Instance.FadeIn();
    }

    public void ChangeInvincible(bool invincible)
    {
        _isInvincible = invincible;
    }

    public void ResetValues()
    {
        _playerData.AttackValue = 0;
        _playerData.ResetCounter();
        _playerData.AddHP = 0;
    }

    public void OnEnter()
    {
        PlaySpecial();
        photonView.RPC(nameof(RPCTakeDamage), RpcTarget.Others, _playerData.AttackValue);
        AddHP();
        Extra();
        ResetValues();
    }

    public void MaxHP()
    {
        _playerData.HP = _playerData.MaxHP;

        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
            {
                playerUI.HPText.text = _playerData.HP.ToString();
            }
        }

        UpdateSlider(_playerData.HP);
    }

    private void AddHP()
    {
        _playerData.HP = Mathf.Clamp(_playerData.HP + _playerData.AddHP, 0, _playerData.MaxHP);

        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
            {
                playerUI.HPText.text = _playerData.HP.ToString();
                UpdateSlider(_playerData.HP);
            }
        }
    }

    void PlaySpecial()
    {
        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
            {
                foreach (var slot in playerUI.Display.Icons)
                {
                    if (slot.sprite != _dataBase.GetTypeIcon(PartType.Attack))
                    {
                        return;
                    }
                }
            }
        }

        _playerData.AttackValue += 15;
        PlayEnemyAnimation(_playerData.AttackValue, PhotonNetwork.LocalPlayer.ActorNumber);
    }

    private void PlayEnemyAnimation(int value, int playerNum)
    {
        foreach (var playerUI in _playersUI)
        {
            if ((int)playerUI.Type == playerNum - 1)
            {
                playerUI.PlaySpecial();
                return;
            }
            else
            {
                playerUI.OnDamage();
            }
        }
    }

    public void ChangeIsClick(bool value)
    {
        photonView.RPC(nameof(RPChangeIsClick), RpcTarget.AllBuffered, value);
    }

    public void ResetDifence()
    {
        photonView.RPC(nameof(RPCResetDefence), RpcTarget.Others);
    }

    private void FinishGame()
    {
        photonView.RPC(nameof(RPCFinishGame), RpcTarget.AllBuffered);
    }

    private void UpdateSlider(int value)
    {
        photonView.RPC(nameof(RPCUpdateSlider), RpcTarget.AllBuffered, value, PhotonNetwork.LocalPlayer.ActorNumber);
    }

    void Extra()
    {
        if (_playerData.MagicBookCount == 3)
        {
            photonView.RPC(nameof(RPCExtra), RpcTarget.AllBuffered, PhotonNetwork.LocalPlayer.ActorNumber, _myID); ;
        }
    }

    [PunRPC]
    void RPCExtra(int actorNumber, int id , PhotonMessageInfo info)
    {
        foreach (var playerUI in _playersUI)
        {
            if ((int)playerUI.Type == actorNumber - 1)
            {
                playerUI.Extra.Play(id,info.Sender.IsLocal);
            }
        }
    }

    [PunRPC]
    void RPCFinishGame()
    {
        IsClick = false;
        foreach (var spawn in ItemSpawner)
        {
            spawn.ChangeSpawn(false);
        }
        StartCoroutine(FinishRoutine());
    }

    [PunRPC]
    public void ChangeClick(bool click)
    {
        IsClick = click;
    }

    [PunRPC]
    void RPCUpdateSlider(int hp, int actorNumber)
    {
        foreach (var playerUI in _playersUI)
        {
            if ((int)playerUI.Type == actorNumber - 1)
            {
                playerUI.HPBar.value = hp;
            }
        }
    }

    IEnumerator FinishRoutine()
    {
        yield return FadeManager.Instance.FadeOut().WaitForCompletion();
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("Result");
    }

    [PunRPC]
    void RPChangeIsClick(bool value)
    {
        IsClick = value;
    }

    [PunRPC]
    private void RPCTakeDamage(int value)
    {
        Debug.Log(_playerData.DefenseValue + "分減る");
        value -= _playerData.DefenseValue;
        Debug.Log(value);

        if (_isInvincible)
        {
            _isInvincible = false;
            value = 0;
            return;
        }

        if (value > 0)
        {
            _playerData.HP -= value;

            foreach (var playerUI in _playersUI)
            {
                if (playerUI.Type == MyType())
                {
                    playerUI.PlayTextAnim(value);
                    playerUI.HPText.text = _playerData.HP.ToString();
                    UpdateSlider(_playerData.HP);
                    playerUI.OnDamage();
                }
            }

            if (_playerData.HP <= 0)
            {
                _playerData.HP = 0;
                foreach (var playerUI in _playersUI)
                {
                    if ((int)playerUI.Type == PhotonNetwork.LocalPlayer.ActorNumber - 1)
                    {
                        playerUI.DestoryFill();
                    }
                }
                FinishGame();
            }
        }
    }

    [PunRPC]
    public void RPCResetDefence()
    {
        _playerData.DefenseValue = 0;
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
        foreach (var player in _playersUI)
        {
            if (player.Type == MyType())
            {
                player.Display.AddItem();
            }
        }
    }
}
