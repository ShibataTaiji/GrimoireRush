using DG.Tweening;
using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class PlayerUI : MonoBehaviour
{
    public DisplayItem Display => _displayItem;
    public DisplayItem items => _displayItem;
    public Image Icon => _playerIcon;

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
    private Image _playerIcon;
    [SerializeField]
    private TextMeshProUGUI _hptext;

    private void Awake()
    {
        if (Type == InGameManager.Instance.MyType())
        {
            _text.text = "You";
        }
        else
        {
            _hptext.gameObject.SetActive(false);
            _allyLabels.SetActive(false);
        }
    }

    public void OnDamage()
    {
        _playerAnimator.SetTrigger("Damage");
        _effectAnimator.SetTrigger("Attack");
    }

    public void StartAction(InGameManager inGameManager)
    {
        InGameManager.Instance.IsClick = false;
        InGameManager.Instance.ItemSpawner.ChangeSpawn(false);
        if (_isUp)
        {
            _allyLabels.transform.DOMoveY(_allyLabels.transform.position.y + 10, 0.5f).SetLoops(5, LoopType.Yoyo).OnComplete(Complete);
        }
        else
        {
            _allyLabels.transform.DOMoveY(_allyLabels.transform.position.y - 10, 0.5f).SetLoops(5, LoopType.Yoyo).OnComplete(Complete);
        }

        void Complete()
        {
            inGameManager.ItemSpawner.ChangeSpawn(true);
            InGameManager.Instance.IsClick = true;
            _allyLabels.SetActive(false);
        }
    }
}
