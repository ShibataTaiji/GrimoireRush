using Photon.Pun;
using UnityEngine;
using Image = UnityEngine.UI.Image;

[RequireComponent(typeof(PhotonView))]
public class MagicCircleCooldown : MonoBehaviourPun
{
    [SerializeField]
    private PlayerType _type;
    [SerializeField]
    private PlayerUI _playerUI;
    [SerializeField]
    private AudioClip _clip;
    private bool isPlaySE = false;
    private bool isSame = false;
    private Image _magic;
    private float remaining;
    float duraction = 5;

    private void Awake()
    {
        _magic = GetComponent<Image>();

        if (_type == _playerUI.Type)
        {
            isSame = true;
        }
        else isSame = false;
    }

    private void Update()
    {
        if (!isSame) return;

        if(InGameManager.Instance.PlayerData.EXCoolTime > 0)
        {
            if(!isPlaySE) isPlaySE = false;

            remaining = duraction - InGameManager.Instance.PlayerData.EXCoolTime;
            _magic.fillAmount = (remaining / duraction);
        }
        else
        {
            if(!isPlaySE)
            {
                AudioManager.Instance.PlaySE(_clip);
            }

            isPlaySE = true;
            _magic.fillAmount = 1;
        }
    }

    public void ResetMagic()
    {
        int id = PhotonNetwork.LocalPlayer.ActorNumber;
        photonView.RPC(nameof(RPCSetImage), RpcTarget.AllBuffered,id);
    }

    [PunRPC]
    void RPCSetImage(int id)
    {
        if(id == PhotonNetwork.LocalPlayer.ActorNumber - 1)
        {
            _magic.fillAmount = 0;
        }
    }
}
