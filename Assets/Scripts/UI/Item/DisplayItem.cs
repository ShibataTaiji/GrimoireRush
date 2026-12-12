using NUnit.Framework;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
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
    [SerializeField]
    private RoleDataBase _roles;
    private int counter = 0;
    private List<PartType> _haveItemTypes = new List<PartType>();

    private void Awake()
    {
        ResetIcons();
    }

    public void ResetIcons()
    {
        photonView.RPC(nameof(RPCResetIcons), RpcTarget.AllBuffered);
    }

    public void AddItem(int id)
    {
        photonView.RPC(nameof(RPCAddItem), RpcTarget.AllBuffered,id);

        if (counter >= 2)
        {
            StartCoroutine(WaitReset());
        }
    }

    public void RemoveItem(int id)
    {
        photonView.RPC(nameof(RPCItemRemove), RpcTarget.AllBuffered,id);
    }

    [PunRPC]
    public void RPCResetIcons()
    {
        counter = 0;
        _haveItemTypes.Clear();

        foreach (var icon in _icons)
        {
            icon.sprite = null;
            icon.color = _reset;
        }
    }

    [PunRPC]
    public void RPCAddItem(int id)
    {
        foreach (var icon in _icons)
        {
            if (icon.sprite == null)
            {
                Color c = icon.color;
                c.a = 1;
                icon.color = c;
                icon.sprite = _dataBase.GetIcon(id);
                _haveItemTypes.Add(_dataBase.GetType(icon.sprite));
                return;
            }
            else
            {
                counter++;
            }
        }
    }

    [PunRPC]
    private void RPCItemRemove(int id)
    {
        int Count = 0;
        int MaxCount = 3;

        for (int i = _icons.Length - 1; i >= 0; i--)
        {
            var icon = _icons[i].sprite;

            if (icon != null)
            {
                if (id - 1 == (int)InGameManager.Instance.MyType())
                {
                    InGameManager.Instance.PlayerData.PullVolume(icon);
                    var playerData = InGameManager.Instance.PlayerData;
                }

                _icons[i].color = _reset;
                _icons[i].sprite = null;
                counter--;

                if (counter <= 0) return;

                Count++;
                if(Count == MaxCount) return;
            }
        }
    }

    IEnumerator WaitReset()
    {
        InGameManager.Instance.IsClick = false;
        yield return new WaitForSeconds(0.5f);
        InGameManager.Instance.IsClick = true;

        foreach(var role in _roles.Roles)
        {
            if(role.Matches(_haveItemTypes))
            {
                role.OnApply();
                break;
            }
        }

        InGameManager.Instance.OnEnter();
        ResetIcons();
    }
}