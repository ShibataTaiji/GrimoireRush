using DG.Tweening;
using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// クリック時なにかクリックしたことがわかるアニメーション
/// バフは最後に与えて被れば＋3倍する
/// ネコの無敵を秒数制限
/// 探偵のEXはルーレットで決まる
/// 
/// ルーレット1内容
/// 自分
/// 敵
/// 両者
/// 
/// ルーレット２内容
/// -150～150回復のルーレット
/// </summary>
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

    public bool isCheckMyType(PlayerType type) => MyType() == type;
    public int AttackValue => _playerData.AttackValue;
    public int MyID => _myID;
    public ItemSpawner[] ItemSpawner => _itemSpawner;
    public int PlayerID()
    {
        return PhotonNetwork.LocalPlayer.ActorNumber;
    }
    public int EnemyID()
    {
        return PhotonNetwork.LocalPlayer.ActorNumber == 1 ? 2 : 1;
    }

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
    private int BuffMagnification = 2;
    private PlayerUI myUI()
    {
        foreach(var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
            {
                return playerUI;
            }
        }

        return null;
    }

    private PlayerUI enemyUI()
    {
        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type != MyType())
            {
                return playerUI;
            }
        }

        return null;
    }

    private void Start()
    {
        int enemyID = (int)PhotonNetwork.CurrentRoom.GetPlayer(PhotonNetwork.LocalPlayer.ActorNumber == 1 ? 2 : 1).CustomProperties["CharacterID"];
        _myID = (int)PhotonNetwork.LocalPlayer.CustomProperties["CharacterID"];


        foreach (var playerUI in _playersUI)
        {
            playerUI.StartAction();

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

    public void AddBuffMagnification()
    {
        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
            {
                foreach (var slot in playerUI.Display.Icons)
                {
                    if (slot.sprite != _dataBase.GetTypeIcon(PartType.Buff))
                    {
                        return;
                    }
                }
            }
        }

        foreach(var slot in myUI().Display.Icons)
        {
            if (slot.sprite != _dataBase.GetTypeIcon(PartType.Buff))
            {
                return;
            }
        }

        photonView.RPC(nameof(PlayBuff), RpcTarget.AllBuffered, PhotonNetwork.LocalPlayer.ActorNumber);
        BuffMagnification += 1;
    }

    [PunRPC]
    public void PlayBuff(int playerNum)
    {
        foreach (var playerUI in _playersUI)
        {
            if ((int)playerUI.Type == playerNum - 1)
            {
                playerUI.Buff();
            }
        }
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
        AttackMotion();
        AddHP();
        Extra();
        ResetValues();
    }

    void AttackMotion()
    {
        _playerData.AttackValue *= BuffMagnification;
        photonView.RPC(nameof(RPCTakeDamage), RpcTarget.Others, _playerData.AttackValue);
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
        }
    }

    public void ChangeIsClick(bool value)
    {
        photonView.RPC(nameof(RPChangeIsClick), RpcTarget.AllBuffered, value);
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
    void RPCExtra(int actorNumber, int id, PhotonMessageInfo info)
    {
        foreach (var playerUI in _playersUI)
        {
            if ((int)playerUI.Type == actorNumber - 1)
            {
                playerUI.Extra.Play(id, info.Sender.IsLocal);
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
        if (_isInvincible)
        {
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
                    playerUI.HPText.text = _playerData.HP.ToString();
                    UpdateSlider(_playerData.HP);
                    playerUI.Damage(value);
                }
            }

            if (_playerData.HP <= 0)
            {
                _playerData.HP = 0;

                UpdateSlider(_playerData.HP);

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

    public void AddHeal(int value)
    {
        _playerData.AddHP += value;
    }

    public void AddAttackValue(int value)
    {
        _playerData.AttackValue += value;
    }

    public void AddItem(int id)
    {
        foreach (var player in _playersUI)
        {
            if (player.Type == MyType())
            {
                player.Display.AddItem(id);
            }
        }
    }
}
