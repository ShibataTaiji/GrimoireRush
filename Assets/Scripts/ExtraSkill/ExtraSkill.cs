using DG.Tweening;
using Photon.Pun;
using System.Collections;
using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

[RequireComponent(typeof(AudioSource))]
public class ExtraSkill : MonoBehaviourPun
{
    public ItemClicker Cliker => _clicker;

    [SerializeField]
    private CharactorDataBase _dataBase;
    [SerializeField]
    private Image _icon;
    [SerializeField]
    private AudioClip _se;
    [SerializeField]
    private ItemClicker _clicker;
    [SerializeField]
    private TextMeshProUGUI _text;
    private AudioSource _source;

    private Cat catState = new();
    private Sister sisterState = new();
    private Detective detectiveState = new();

    private IExtra state;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    public void ChangeState(int id)
    {
        if (id == 0)
        {
            state = catState;
        }
        else if (id == 1)
        {
            state = detectiveState;
        }
        else if(id == 2)
        {
            state = sisterState;
        }
    }

    public void Play(int id,bool isMine)
    {
        StartCoroutine(Expand(id,isMine));
    }

    private IEnumerator Expand(int id, bool isMine)
    {
        var face = _dataBase.CharactorDatas[id].SkillIcon;
        var voice = _dataBase.CharactorDatas[id].SkillVoice;
        _text.text = _dataBase.CharactorDatas[id].SkillName;
        InGameManager.Instance.ChangeIsClick(false);
        _icon.sprite = face;

        _source.PlayOneShot(_se);
        AudioManager.Instance.PlayVoice(voice);

        transform.DOScaleY(1, 0.3f).SetEase(Ease.InOutSine);
        yield return new WaitForSeconds(1f);
        transform.DOScaleY(0, 0.3f).SetEase(Ease.InOutSine);

        if (isMine)
        {
            var cooltime = _dataBase.CharactorDatas[id].CoolTime;
            state.OnEnter(this);
            ExCooldownSync.NotifyUsed(cooltime);
        }

        InGameManager.Instance.ChangeIsClick(true);
    }
}
