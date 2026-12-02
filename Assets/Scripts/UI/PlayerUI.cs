using DG.Tweening;
using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public DisplayItem Display => _displayItem;
    public DisplayItem items => _displayItem;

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

    private void Awake()
    {
        if (Type == InGameManager.Instance.MyType())
        {
            _text.text = "You";
        }
        else
        {
            _text.text = "Enemy";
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
        _allyLabels.SetActive(true);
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
