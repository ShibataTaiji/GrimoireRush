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
    [SerializeField]
    private RectTransform _target;
    private float _startX;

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

    private void Start()
    {
        _startX = _icon.rectTransform.localPosition.x;
    }

    private IEnumerator Expand(int id, bool isMine)
    {
        _icon.rectTransform.localPosition = new Vector3(_startX, _icon.rectTransform.localPosition.y, 0); ;

        var face = _dataBase.CharactorDatas[id].SkillIcon;
        var voice = _dataBase.CharactorDatas[id].SkillVoice;
        InGameManager.Instance.ChangeIsClick(false);
        _icon.sprite = face;

        AudioManager.Instance.PlaySE(_se);
        AudioManager.Instance.PlayVoice(voice);

        transform.DOScaleY(1, 0.3f).SetEase(Ease.InOutSine).OnComplete(()=> _icon.rectTransform.DOMoveX(_target.position.x, 1f).SetEase(Ease.InOutSine));
        yield return new WaitForSeconds(1f);
        transform.DOScaleY(0, 0.3f).SetEase(Ease.InOutSine);

        if (isMine)
        {
            state.OnEnter();
            StartCoroutine(InvincibleTime());
        }

        InGameManager.Instance.ChangeIsClick(true);
    }

    IEnumerator InvincibleTime()
    {
        if (state == catState)
        {
            float t = 0;

            while (t < 4)
            {
                yield return null;
                t += Time.deltaTime;
            }

            InGameManager.Instance.ChangeInvincible(false);
        }
    }
}
