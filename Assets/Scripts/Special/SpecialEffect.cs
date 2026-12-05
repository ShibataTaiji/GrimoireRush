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
    }

    private IEnumerator Expand(int id)
    {
        _icon.rectTransform.localPosition = _startPos;
        var face = _dataBase.CharactorDatas[id].SpecialIcon;
        var voice = _dataBase.CharactorDatas[id].SpecialVoice;
        InGameManager.Instance.ChangeClick(false);
        _icon.sprite = face;

        AudioManager.Instance.PlaySE(_se);
        AudioManager.Instance.PlayVoice(voice);

        target.DOScaleY(1, 0.3f).SetEase(Ease.InOutSine).OnComplete(()=>
        _icon.rectTransform.DOMoveX(_target.transform.position.x,2f)).SetEase(Ease.InOutSine);
        yield return new WaitForSeconds(2);
        target.DOScaleY(0, 0.3f).SetEase(Ease.InOutSine);

        InGameManager.Instance.ChangeClick(true);
    }
}