using DG.Tweening;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Hashtable = ExitGames.Client.Photon.Hashtable;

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

    public int MyID => _myID;
    public ItemSpawner[] ItemSpawner => _itemSpawner;
    public CharactorDataBase CharaDataBase => charactorDataBase;
    public ItemDataBase ItemDataBase => _dataBase;
    public int HealMultiplier = 0;
    public int EnemyID()
    {
        return PhotonNetwork.LocalPlayer.ActorNumber == 1 ? 2 : 1;
    }

    public PlayerUI GetPlayerUI(int id)
    {
        foreach (var playerui in _playersUI)
        {
            if ((int)playerui.Type == id - 1)
            {
                return playerui;
            }
        }

        return null;
    }

    int EnemyPlayerID()
    {
        return PhotonNetwork.LocalPlayer.ActorNumber == 1
            ? 2
            : 1;
    }

    [SerializeField]
    private ItemSpawner[] _itemSpawner;
    [SerializeField]
    private PlayerUI[] _playersUI;
    [SerializeField]
    private CharactorDataBase charactorDataBase;
    [SerializeField]
    private ItemDataBase _dataBase;
    [SerializeField]
    private RoleDataBase _roleDataBase;
    [SerializeField]
    private AudioClip _up;
    [SerializeField]
    private AudioClip _addHpSE;
    [SerializeField]
    private Color _playerColor;
    [SerializeField]
    private Color _enemyColor;
    private PlayerData _playerData = new PlayerData();
    private AudioSource _source;
    private int _myID = 0;
    private int _damageDealt;
    private bool _isInvincible = false;
    private bool _isFinished = false;
    private PlayerUI myUI()
    {
        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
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
                PlayerData.EXCoolTime = charactorDataBase.CharactorDatas[_myID].CoolTime;
                playerUI.Icon.sprite = Icon;
                playerUI.Extra.ChangeState(_myID);
                playerUI.Fill.color = _playerColor;
            }
            else
            {
                var Icon = charactorDataBase.CharactorDatas[enemyID].CharactorIcon;
                playerUI.Icon.sprite = Icon;
                playerUI.Fill.color = _enemyColor;
                playerUI.Extra.ChangeState(enemyID);
            }
        }

        ExCooldownSync.NotifyUsed(PlayerData.EXCoolTime);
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
        _source = GetComponent<AudioSource>();

        foreach (var role in _roleDataBase.Roles)
        {
            foreach (var effect in role.Effects)
            {
                effect.SetExcecutor();
            }
        }
    }

    private void Update()
    {
        _playerData.Update();
    }

    void PlayVoice()
    {
        //有利の時のボイス
        //不利の時のボイス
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

        foreach (var slot in myUI().Display.Icons)
        {
            if (slot.sprite != _dataBase.GetTypeIcon(PartType.Buff))
            {
                return;
            }
        }

        _source.PlayOneShot(_up);
        photonView.RPC(nameof(PlayBuff), RpcTarget.AllBuffered, PhotonNetwork.LocalPlayer.ActorNumber);
        _playerData.BuffMagnification += 1;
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

    public void ResetValues()
    {
        _playerData.AttackValue = 0;
        _playerData.ResetCounter();
        _playerData.AddHP = 0;
    }

    public void OnEnter()
    {
        _playerData.AttackValue *= _playerData.BuffMagnification;

        _damageDealt = GetInt(EnemyPlayerID());
        _playerData.AttackValue -= _damageDealt;

        PlaySpecial();
        AttackMotion(_playerData.AttackValue);
        PlayAnim(_playerData.AttackValue);
        AddHP(_playerData.AddHP);
        Extra();
        ResetValues();
    }

    public void AttackMotion(int value)
    {
        photonView.RPC(nameof(RPCTakeDamage), RpcTarget.Others, value);
    }

    public void skillAddHP()
    {
        _playerData.HP += 100;
        _playerData.HP = Mathf.Clamp(_playerData.HP, 0, _playerData.MaxHP);

        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
            {
                playerUI.HPText.text = _playerData.HP.ToString();
            }
        }

        UpdateSlider(_playerData.HP);
    }

    public void AddHP(int value)
    {
        if (value <= 0) return;

        photonView.RPC(nameof(HealSE), RpcTarget.AllBuffered);

        if (1 < HealMultiplier)
        {
            Debug.Log("回復の倍率は" + HealMultiplier);
            value *= HealMultiplier;
        }

        _playerData.HP = Mathf.Clamp(_playerData.HP + value, 0, _playerData.MaxHP);

        foreach (var playerUI in _playersUI)
        {
            if (playerUI.Type == MyType())
            {
                playerUI.DamageAnimator.AddHP(value);
                playerUI.HPText.text = _playerData.HP.ToString();
                UpdateSlider(_playerData.HP);
            }
        }

        HealMultiplier = 0;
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

    int GetInt(int actorNumber,  int defaultValue = 0)
    {
        if (PhotonNetwork.CurrentRoom == null) return defaultValue;

        Player player = PhotonNetwork.CurrentRoom.GetPlayer(actorNumber);

        if (player == null) return defaultValue;

        if (player.CustomProperties[DamageDealtMultiplier.password] == null)
        {
            return defaultValue;
        }

        return (int)player.CustomProperties[DamageDealtMultiplier.password];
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

    void PlayAnim(int value)
    {
        if (_isInvincible || _isFinished || value <= 0) return;

        photonView.RPC(nameof(RPCPlayDamage),
            RpcTarget.All,
            EnemyPlayerID(),
            value);
    }

    void Extra()
    {
        float cooltime;

        Player owner = PhotonNetwork.CurrentRoom?.GetPlayer((int)MyType() + 1);
        if (owner == null) return;
        cooltime = ExCooldownSync.GetRemaining(owner);

        if (_playerData.MagicBookCount == 3 && cooltime <= 0)
        {
            ExCooldownSync.NotifyUsed(PlayerData.EXCoolTime);
            photonView.RPC(nameof(RPCExtra), RpcTarget.AllBuffered, PhotonNetwork.LocalPlayer.ActorNumber, _myID); ;
        }
    }

    [PunRPC]
    void HealSE()
    {
        _source.PlayOneShot(_addHpSE);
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

                if (hp <= 0)
                {
                    playerUI.DestoryFill();
                }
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
        if (_isInvincible || _isFinished || value <= 0) return;

        _playerData.HP = Mathf.Max(0, _playerData.HP - value);

        var ui = myUI();
        ui.HPText.text = _playerData.HP.ToString();
        UpdateSlider(_playerData.HP);

        Hashtable props;
        props = new Hashtable
        {
            {
                DamageDealtMultiplier.password,0
            }
        };

        PhotonNetwork.LocalPlayer.SetCustomProperties(props);

        if (_playerData.HP <= 0)
        {
            _isFinished = true;
            WinOrLose.isWin = false;
            photonView.RPC(nameof(RPCYourWin), RpcTarget.Others);
            ui.DestoryFill();
            UpdateSlider(_playerData.HP);
            FinishGame();
        }

        _damageDealt = 0;
    }

    [PunRPC]
    private void RPCYourWin()
    {
        WinOrLose.isWin = true;
    }

    [PunRPC]
    private void RPCPlayDamage(int actorNumber, int value)
    {
        foreach (var playerUI in _playersUI)
        {
            if ((int)playerUI.Type == actorNumber - 1)
            {
                playerUI.OnDamage(value);
                break;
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
