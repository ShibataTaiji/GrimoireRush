using DG.Tweening;
using Photon.Pun;
using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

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

    private Cat catState = new();
    private Sister sisterState = new();
    private Detective detectiveState = new();

    private IExtra state;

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
        InGameManager.Instance.ChangeIsClick(false);
        _icon.sprite = face;

        AudioManager.Instance.PlaySE(_se);
        AudioManager.Instance.PlayVoice(voice);

        transform.DOScaleY(1, 0.3f).SetEase(Ease.InOutSine);
        yield return new WaitForSeconds(1f);
        transform.DOScaleY(0, 0.3f).SetEase(Ease.InOutSine);

        if (isMine)
        {
            Debug.Log(state + "のEX");
            state.OnEnter(this);
        }

        InGameManager.Instance.ChangeIsClick(true);
    }
}
