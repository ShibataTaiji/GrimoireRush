using DG.Tweening;
using Photon.Pun;
using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class ExtraSkill : MonoBehaviourPun
{
    public Cat Cat => catState;
    public Sister Sister => sisterState;
    public Detective Detective => detectiveState;

    [SerializeField]
    private CharactorDataBase _dataBase;
    [SerializeField]
    private Image _icon;
    [SerializeField]
    private AudioClip _se;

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

        Debug.Log(state);
    }

    public void Play(int id)
    {
        StartCoroutine(Expand(id));
    }

    private IEnumerator Expand(int id)
    {
        var face = _dataBase.CharactorDatas[id].SkillIcon;
        var voice = _dataBase.CharactorDatas[id].SpecialVoice;
        InGameManager.Instance.ChangeClick(false);
        _icon.sprite = face;

        AudioManager.Instance.PlaySE(_se);
        AudioManager.Instance.PlayVoice(voice);

        transform.DOScaleY(1, 0.3f).SetEase(Ease.InOutSine);
        yield return new WaitUntil(() => !AudioManager.Instance.Voice.isPlaying);
        transform.DOScaleY(0, 0.3f).SetEase(Ease.InOutSine);

        state.OnEnter();

        InGameManager.Instance.ChangeClick(true);
    }
}
