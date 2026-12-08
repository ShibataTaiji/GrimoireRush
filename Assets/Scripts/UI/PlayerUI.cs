using DG.Tweening;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
using Image = UnityEngine.UI.Image;

public class PlayerUI : MonoBehaviourPun
{
    public DisplayItem Display => _displayItem;
    public DisplayItem items => _displayItem;
    public Image Icon => _playerIcon;
    public TextMeshProUGUI HPText => _hptext;
    public Slider HPBar => _hpBar;
    public ExtraSkill Extra => _extra;
    public DamageTextAnimation DamageAnimator => _textAnim;

    public PlayerType Type;
    [SerializeField]
    private DisplayItem _displayItem;
    [SerializeField]
    private GameObject _allyLabels;
    [SerializeField]
    private TextMeshProUGUI _text;
    [SerializeField]
    private bool _isUp;
    [SerializeField]
    private Animator _playerAnimator;
    [SerializeField]
    private Animator _effectAnimator;
    [SerializeField]
    private Animator _Buff;
    [SerializeField]
    private DamageTextAnimation _textAnim;
    [SerializeField]
    private Image _playerIcon;
    [SerializeField]
    private TextMeshProUGUI _hptext;
    [SerializeField]
    private SpecialEffect _effect;
    [SerializeField]
    private Slider _hpBar;
    [SerializeField]
    private GameObject _hpFill;
    [SerializeField]
    private ExtraSkill _extra;
    private int _loopCount = 8;

    private void Awake()
    {
        if (Type == InGameManager.Instance.MyType())
        {
            _text.text = "You";
            _hptext.text = InGameManager.Instance.PlayerData.HP.ToString();
            photonView.TransferOwnership(PhotonNetwork.LocalPlayer);
        }
        else
        {
            _hptext.gameObject.SetActive(false);
            _allyLabels.SetActive(false);
        }

        StartAction();
    }

    public void NoClicked()
    {
        int id = InGameManager.Instance.MyID;
        photonView.RPC(nameof(RPCChangeNoClickFace), RpcTarget.All, id);
    }

    public void ResetIcon()
    {
        int id = InGameManager.Instance.MyID;
        photonView.RPC(nameof(RPCResetFace), RpcTarget.All, id);
    }

    public void Buff()
    {
        _Buff.SetTrigger("Buff");
    }

    public void DestoryFill()
    {
        _hpFill.SetActive(false);
    }

    public void PlaySpecial()
    {
        _effect.Play();
    }

    public void PlaySpecialAnim()
    {
        _playerAnimator.SetTrigger("Damage");
    }

    public void Damage(int value)
    {
        photonView.RPC(nameof(OnDamage), RpcTarget.AllBuffered,value);
    }

    [PunRPC]
    private void RPCChangeNoClickFace(int id)
    {
        var Icon = InGameManager.Instance.CharaDataBase.CharactorDatas[id].NoClickIcon;

        _playerIcon.sprite = Icon;
    }

    [PunRPC]
    private void RPCResetFace(int id)
    {
        var Icon = InGameManager.Instance.CharaDataBase.CharactorDatas[id].CharactorIcon;

        _playerIcon.sprite = Icon;
    }

    [PunRPC]
    public void OnDamage(int value)
    {
        Debug.Log("呼ばれたよー");
        _playerAnimator.SetTrigger("Damage");
        _effectAnimator.SetTrigger("Attack");
        _textAnim.OnDamage(value);
    }

    public void StartAction()
    {
        InGameManager.Instance.ChangeClick(false);

        foreach(var spawn in InGameManager.Instance.ItemSpawner)
        {
            spawn.ChangeSpawn(false);
        }

        if (_isUp)
        {
            _allyLabels.transform.DOMoveY(_allyLabels.transform.position.y + 10, 0.5f).SetLoops(_loopCount, LoopType.Yoyo).OnComplete(Complete);
        }
        else
        {
            _allyLabels.transform.DOMoveY(_allyLabels.transform.position.y - 10, 0.5f).SetLoops(_loopCount, LoopType.Yoyo).OnComplete(Complete);
        }

        void Complete()
        {
            foreach (var spawn in InGameManager.Instance.ItemSpawner)
            {
                spawn.ChangeSpawn(true);
            }

            InGameManager.Instance.ChangeClick(true);
            _allyLabels.SetActive(false);
        }
    }
}
