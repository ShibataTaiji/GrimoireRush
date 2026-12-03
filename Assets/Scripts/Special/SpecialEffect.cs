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

    public void Play()
    {
        photonView.RPC(nameof(PlayRPC), RpcTarget.All, InGameManager.Instance.MyID);
    }

    [PunRPC]
    void PlayRPC(int id)
    {
        StartCoroutine(Expand(id));
    }

    public IEnumerator Expand(int id)
    {
        var face = _dataBase.CharactorDatas[id].SpecialIcon;
        var voice = _dataBase.CharactorDatas[id].SpecialVoice;
        InGameManager.Instance.ItemSpawner.ChangeSpawn(false);
        InGameManager.Instance.IsClick = false;
        _icon.sprite = face;

        AudioManager.Instance.PlaySE(_se);
        AudioManager.Instance.PlayVoice(voice);

        target.DOScaleY(1, 0.3f).SetEase(Ease.InOutSine);
        yield return new WaitUntil(() => !AudioManager.Instance.Voice.isPlaying);
        target.DOScaleY(0, 0.3f).SetEase(Ease.InOutSine);

        InGameManager.Instance.ItemSpawner.ChangeSpawn(true);
        InGameManager.Instance.IsClick = true;
    }
}
