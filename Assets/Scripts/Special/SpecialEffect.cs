using DG.Tweening;
using Photon.Pun;
using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class SpecialEffect : MonoBehaviourPun
{
    [SerializeField]
    private RectTransform target;
    [SerializeField]
    private Image _icon;
    [SerializeField] 
    private CharactorDataBase _dataBase;
    [SerializeField]
    private AudioClip _se;
    [SerializeField]
    private RectTransform _target;
    private Vector3 _startPos;

    public void Play()
    {
        photonView.RPC(nameof(PlayRPC), RpcTarget.All, InGameManager.Instance.MyID);
    }

    [PunRPC]
    void PlayRPC(int id)
    {
        StartCoroutine(Expand(id));
    }

    private void Start()
    {
        _startPos = _icon.rectTransform.localPosition;
        _icon.transform.SetParent(this.transform,true);
        _target.transform.SetParent(this.transform,true);
    }

    private IEnumerator Expand(int id)
    {
        target.localScale = new Vector3(0, 1, 1);
        _icon.DOKill();
        target.DOKill();

        _icon.rectTransform.localPosition = _startPos;
        var face = _dataBase.CharactorDatas[id].SpecialIcon;
        var voice = _dataBase.CharactorDatas[id].SpecialVoice;
        _icon.sprite = face;

        AudioManager.Instance.PlaySE(_se);
        AudioManager.Instance.PlayVoice(voice);

        target.DOScaleX(1, 0.3f).SetEase(Ease.InOutSine).OnComplete(()=>
        _icon.rectTransform.DOMoveX(_target.transform.position.x,2.2f)).SetEase(Ease.InCirc);
        yield return new WaitForSeconds(2);
        target.DOScaleX(0, 0.3f).SetEase(Ease.InOutSine);
    }
}