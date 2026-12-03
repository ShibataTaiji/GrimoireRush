using Photon.Pun;
using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class SpecialEffect : MonoBehaviourPun
{
    [SerializeField] RectTransform target;
    [SerializeField] Image _icon;
    [SerializeField] float duration = 0.4f;
    [SerializeField] private CharactorDataBase _dataBase;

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
        float t = 0f;

        AudioManager.Instance.PlayVoice(voice);
        while (t < duration)
        {
            t += Time.deltaTime;
            float x = Mathf.Clamp01(t / duration);
            target.localScale = new Vector3(x, 1f, 1f);
            yield return null;
        }
        target.localScale = new Vector3(1f, 1f, 1f);

        yield return new WaitForSeconds(1f);

        t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float x = 1f - Mathf.Clamp01(t / duration);
            target.localScale = new Vector3(x, 1f, 1f);
            yield return null;
        }
        target.localScale = new Vector3(0f, 1f, 1f);

        InGameManager.Instance.ItemSpawner.ChangeSpawn(true);
        InGameManager.Instance.IsClick = true;
    }
}
