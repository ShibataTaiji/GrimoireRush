using Photon.Pun;
using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class DisplayItem : MonoBehaviourPun
{
    public Image[] Icons => _icons;

    [SerializeField]
    private Image[] _icons;
    [SerializeField]
    private ItemDataBase _dataBase;
    [SerializeField]
    private Color _reset;

    private void Awake()
    {
        ResetIcons();
    }

    public void ResetIcons()
    {
        photonView.RPC(nameof(RPCResetIcons), RpcTarget.AllBuffered);
    }

    public void AddItem()
    {
        photonView.RPC(nameof(RPCAddItem), RpcTarget.AllBuffered);
    }

    [PunRPC]
    public void RPCResetIcons()
    {
        foreach (var icon in _icons)
        {
            icon.sprite = null;
            icon.color = _reset;
        }
    }

    [PunRPC]
    public void RPCAddItem()
    {
        int counter = 0;

        foreach (var icon in _icons)
        {
            if (icon.sprite == null)
            {
                Color c = icon.color;
                c.a = 1;
                icon.color = c;
                icon.sprite = _dataBase.GetIcon();

                if (counter >= 2)
                {
                    StartCoroutine(WaitReset());   
                }
                return;
            }
            else
            {
                counter++;
            }
        }
    }

    IEnumerator WaitReset()
    {
        InGameManager.Instance.IsClick = false;
        yield return new WaitForSeconds(0.5f);
        InGameManager.Instance.IsClick = true;
        photonView.RPC(nameof(RPCResetIcons), RpcTarget.AllBuffered);
        Debug.Log("技の処理");
    }
}
