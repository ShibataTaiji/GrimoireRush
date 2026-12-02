using Photon.Pun;
using UnityEngine;

public class Buttons : MonoBehaviour
{
    [SerializeField]
    private GameObject _option;
    [SerializeField]
    private GameObject _select;
    public void OnCharactorSelect()
    {
        _select.gameObject.SetActive(true);
    }

    public void OnOption()
    {
        _option.gameObject.SetActive(true);
    }

    public void OnOptionClose()
    {
        _option.gameObject.SetActive(false);
    }

    public void OnSelectClose()
    {
        _select.gameObject.SetActive(false);
    }
}
