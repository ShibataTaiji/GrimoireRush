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
    public void OnCharactorSelect()
    {
        _select.gameObject.SetActive(true);
    }

    public void OnOption()
    {
        _option.SetActive(true);
        _buttons.SetActive(false);
    }

    public void OnOptionClose()
    {
        _option.SetActive(false);
        _buttons.SetActive(true);
    }

    public void OnSelectClose()
    {
        _select.SetActive(false);
    }

    private void Awake()
    {
        FadeManager.Instance.FadeIn();
    }
}
