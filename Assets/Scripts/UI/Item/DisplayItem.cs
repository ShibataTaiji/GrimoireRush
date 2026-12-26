using DG.Tweening;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

[RequireComponent(typeof(AudioSource))]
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
    [SerializeField]
    private Image _synergyImages;
    [SerializeField]
    private TextMeshProUGUI _synergyName;
    [SerializeField]
    private TextMeshProUGUI _synergyText;
    [SerializeField]
    private AudioClip _se;
    [SerializeField]
    private AudioClip _addItemSe;
    [SerializeField]
    private AudioSource _addItemSource;

    private AudioSource _source;
    private int counter = 0;
    private List<PartType> _haveItemTypes = new List<PartType>();

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        ResetIcons();
    }

    public void ResetIcons()
    {
        photonView.RPC(nameof(RPCResetIcons), RpcTarget.AllBuffered);
    }

    public void AddItem(int id)
    {
        photonView.RPC(nameof(RPCAddItem), RpcTarget.AllBuffered, id);
        photonView.RPC(nameof(PlayAddItemSE), RpcTarget.Others);

        if (counter >= 2)
        {
            StartCoroutine(WaitReset());
        }
    }

    public void RemoveItem(int id)
    {
        photonView.RPC(nameof(RPCItemRemove), RpcTarget.AllBuffered, id);
    }

    [PunRPC]
    public void RPCResetIcons()
    {
        counter = 0;
        _haveItemTypes.Clear();
        _addItemSource.pitch = 1;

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
                _addItemSource.pitch += 0.12f;
                return;
            }
            else
            {
                counter++;
            }
        }
    }

    [PunRPC]
    void PlayAddItemSE()
    {
        _addItemSource.PlayOneShot(_addItemSe);
    }

    [PunRPC]
    private void RPCItemRemove(int id)
    {
        for (int i = _icons.Length - 1; i >= 0; i--)
        {
            var icon = _icons[i].sprite;

            if (icon != null)
            {
                if (id - 1 == (int)InGameManager.Instance.MyType())
                {
                    InGameManager.Instance.PlayerData.PullVolume(icon);
                }

                _icons[i].color = _reset;
                _icons[i].sprite = null;
                counter--;

                if (counter == 0) return;
            }
        }
    }

    [PunRPC]
    void PlaySynergyAnim()
    {
        StartCoroutine(SynergyAnimation());
    }

    [PunRPC]
    void SetSynergyName(string name)
    {
        _synergyName.text = name;
    }

    IEnumerator SynergyAnimation()
    {
        _synergyImages.DOKill();
        _synergyName.DOKill();
        _synergyText.DOKill();

        _source.PlayOneShot(_se);
        _synergyImages.color = new Color(1, 1, 1, 0);
        _synergyName.color = new Color(1, 1, 1, 0);
        _synergyText.color = new Color(1, 1, 1, 0);

        _synergyImages.DOFade(1, 0.3f);
        _synergyName.DOFade(1, 0.3f);
        _synergyText.DOFade(1, 0.3f);

        yield return new WaitForSeconds(1f);

        _synergyImages.DOFade(0, 0.3f);
        _synergyName.DOFade(0, 0.3f);
        _synergyText.DOFade(0, 0.3f);
    }

    IEnumerator WaitReset()
    {
        InGameManager.Instance.IsClick = false;
        yield return new WaitForSeconds(0.5f);
        InGameManager.Instance.IsClick = true;

        foreach (var role in _roles.Roles)
        {
            if (role.Matches(_haveItemTypes))
            {
                photonView.RPC(nameof(SetSynergyName), RpcTarget.AllBuffered, role.Name);
                photonView.RPC(nameof(PlaySynergyAnim), RpcTarget.AllBuffered);
                role.OnApply();
                break;
            }
        }

        InGameManager.Instance.OnEnter();
        ResetIcons();
    }
}