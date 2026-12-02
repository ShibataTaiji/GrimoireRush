using Photon.Pun;
using UnityEngine;

public class Item : MonoBehaviourPun, IPunInstantiateMagicCallback
{
    public PartType Type => _type;

    [SerializeField]
    private ItemDataBase _dataBase;
    [SerializeField]
    private PartType _type;
    [SerializeField] private float _speed = 12f;
    [SerializeField] private AudioClip _clip;
    bool _isDestory = false;

    void Update()
    {
        transform.Translate(Vector2.left * _speed * Time.deltaTime);

        if (transform.position.x < -10f && !_isDestory)
        {
            if (photonView.IsMine) PhotonNetwork.Destroy(gameObject);
            else gameObject.SetActive(false);
        }
    }

    [PunRPC]
    void DestroyItem()
    {
        if (photonView.IsMine) PhotonNetwork.Destroy(gameObject);
    }

    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        float lag = Mathf.Max(0f, (float)(PhotonNetwork.Time - info.SentServerTime));
        transform.position += Vector3.left * _speed * lag;
    }

    public void Pick()
    {
        if (_isDestory) return;   // 二重に取れないように
        _isDestory = true;

        switch (_type)
        {
            case PartType.Attack:
                InGameManager.Instance.AddAttackValue(10);
                break;
            case PartType.Buff:
                InGameManager.Instance.AddBuff();
                break;
            case PartType.Heal:
                InGameManager.Instance.AddHeal(10);
                break;
            case PartType.Defense:
                InGameManager.Instance.AddDefense(10);
                break;
        }

        AudioManager.Instance.PlaySE(_clip);
        photonView.RPC(nameof(RPChangePart), RpcTarget.AllBuffered);
        InGameManager.Instance.AddItem();

        if (photonView.IsMine)
        {
            PhotonNetwork.Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);                              // 自分の画面ではすぐ隠す
            photonView.RPC(nameof(DestroyItem), photonView.Owner);    // オーナーに「消して」と頼む
        }
    }

    [PunRPC]
    void RPChangePart()
    {
        _dataBase.ChangePart(this);
    }
}

public enum PartType { Attack, Buff, Heal, Defense }
