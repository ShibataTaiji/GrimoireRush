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
    [SerializeField]
    private Vector2 dir;
    private float time = 0;

    void Update()
    {
        time += Time.deltaTime;
        transform.Translate(dir.normalized * _speed * Time.deltaTime);
    }

    [PunRPC]
    void DestroyItem()
    {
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
        if (_isDestory) return;  
        _isDestory = true;
        _dataBase.ChangePart(this);
        int id = (int)_type;
        InGameManager.Instance.AddItem(id);


        switch (_type)
        {
            case PartType.Attack:
                InGameManager.Instance.AddAttackValue(10);
                break;
            case PartType.Buff:
                InGameManager.Instance.AddBuffMagnification();
                break;
            case PartType.Heal:
                InGameManager.Instance.AddHeal(InGameManager.Instance.PlayerData.AddHPVolume);
                break;
            case PartType.MagicBook:
                InGameManager.Instance.PlayerData.MagicBookCount++;
                break;
        }

        AudioManager.Instance.PlaySE(_clip);

        if (photonView.IsMine)
        {
            PhotonNetwork.Destroy(gameObject);
        }
        else
        {                             
            photonView.RPC(nameof(DestroyItem), photonView.Owner);    
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            if (photonView.IsMine) PhotonNetwork.Destroy(gameObject);
            else gameObject.SetActive(false);
        }
    }
}

public enum PartType { Attack, Buff, Heal, Defense, MagicBook,Null}
