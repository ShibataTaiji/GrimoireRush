using UnityEngine;

public class Buttons : MonoBehaviour
{
    [SerializeField]
    private GameObject _title;
    [SerializeField]
    private GameObject _option;
    [SerializeField]
    private GameObject _select;
    [SerializeField]
    private GameObject _buttons;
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
        _title.SetActive(false);
    }

    public void OnClose()
    {
        _option.SetActive(false);
        _buttons.SetActive(true);
        _Items.SetActive(false);
        _title.SetActive(true);
    }

    public void OnSelectClose()
    {
        _select.SetActive(false);
    }

    public void OnRule()
    {
        FadeManager.Instance.FadeOutLoadScene("Tutorial");
    }

    public void OnItem()
    {
        _buttons.SetActive(false);
        _Items.SetActive(true);
        _title.SetActive(false);
    }

    private void Awake()
    {
        FadeManager.Instance.FadeIn();
    }
}
