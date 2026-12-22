using DG.Tweening;
using Photon.Pun;
using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class SpecialEffect : MonoBehaviourPun
{
    [SerializeField]
    private Image target;
    [SerializeField]
    private Image _icon;
    [SerializeField] 
    private CharactorDataBase _dataBase;
    [SerializeField]
    private AudioClip _se;
    [SerializeField]
    private RectTransform _target;
    private Vector3 _startPos;
    private IEnumerator expand;

    public void Play()
    {
        photonView.RPC(nameof(PlayRPC), RpcTarget.All, InGameManager.Instance.MyID);
    }

    [PunRPC]
    void PlayRPC(int id)
    {
        if(expand != null)
        {
            StopCoroutine(expand);
            expand = null;
        }

        StartCoroutine(expand = Expand(id));
    }

    private void Start()
    {
        _startPos = _icon.rectTransform.localPosition;
    }

    private IEnumerator Expand(int id)
    {
        target.fillAmount = 0;
        _icon.DOKill();
        target.DOKill();

        _icon.rectTransform.localPosition = _startPos;
        var face = _dataBase.CharactorDatas[id].SpecialIcon;
        var voice = _dataBase.CharactorDatas[id].SpecialVoice;
        _icon.sprite = face;

        AudioManager.Instance.PlaySE(_se);
        AudioManager.Instance.PlayVoice(voice);

        target.DOFillAmount(1, 0.3f).SetEase(Ease.InOutSine).OnComplete(()=>
        _icon.rectTransform.DOMoveX(_target.transform.position.x,2.2f)).SetEase(Ease.InCirc);
        yield return new WaitForSeconds(2);
        target.DOFillAmount(0, 0.3f).SetEase(Ease.InOutSine);
        expand = null;
    }
}