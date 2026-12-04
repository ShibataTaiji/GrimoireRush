using Photon.Pun;
using UnityEngine;

public class Buttons : MonoBehaviour
{
    [SerializeField]
    private GameObject _option;
    [SerializeField]
    private GameObject _select;
    [SerializeField]
    private GameObject _buttons;
    [SerializeField]
    private GameObject _rules;
    [SerializeField]
    private GameObject _Items;
    public void OnCharactorSelect()
    {
        _select.gameObject.SetActive(true);
    }

    public void OnOption()
    {
        _option.SetActive(true);
        _buttons.SetActive(false);
    }

    public void OnClose()
    {
        _option.SetActive(false);
        _rules.SetActive(false);
        _buttons.SetActive(true);
        _Items.SetActive(false);
    }

    public void OnSelectClose()
    {
        _select.SetActive(false);
    }

    public void OnRule()
    {
        _buttons.SetActive(false);
        _rules.SetActive(true);
    }

    public void OnItem()
    {
        _buttons.SetActive(false);
        _Items.SetActive(true);
    }

    private void Awake()
    {
        FadeManager.Instance.FadeIn();
    }
}
