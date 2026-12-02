using Photon.Pun;
using UnityEngine;

public class Item : MonoBehaviour, IPunInstantiateMagicCallback
{
    public PartType Type => _type;

    [SerializeField]
    private ItemDataBase _dataBase;
    [SerializeField]
    private PartType _type;
    [SerializeField] private float _speed = 12f;
    [SerializeField] private AudioClip _clip;
    private PhotonView photonView;
    bool _isDestory = false;

    private void Awake()
    {
        photonView = GetComponent<PhotonView>();

    }

    void Update()
    {
        transform.Translate(Vector2.left * _speed * Time.deltaTime);

        if (transform.position.x < -10f && !_isDestory)
        {
            photonView.RPC(nameof(DestroyItem), RpcTarget.AllBuffered);
        }
    }

    [PunRPC]
    void DestroyItem()
    {
        _isDestory = true;
        if (photonView.IsMine)
        {
            PhotonNetwork.Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        float lag = Mathf.Max(0f, (float)(PhotonNetwork.Time - info.SentServerTime));
        transform.position += Vector3.left * _speed * lag;
    }

    public void Pick()
    {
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
        _dataBase.ChangePart(this);
        InGameManager.Instance.AddItem();

        if (!_isDestory) photonView.RPC(nameof(DestroyItem), RpcTarget.AllBuffered);
    }
}

public enum PartType { Attack, Buff, Heal, Defense }
