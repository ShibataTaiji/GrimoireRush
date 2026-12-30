using Photon.Pun;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Image = UnityEngine.UI.Image;

public class CharactorSelectButton : MonoBehaviour,IPointerDownHandler
{
    public static event Action<CharactorData> OnCheck;

    [SerializeField]
    private CharactorDataBase _dataBase;
    [SerializeField]
    private int _charactorID = 0;
    [SerializeField]
    private Image _selectCharactorImage;
    [SerializeField]
    private TextMeshProUGUI _skillNameText;
    [SerializeField]
    private TextMeshProUGUI _skillText;
    [SerializeField]
    private TextMeshProUGUI _coolTimeText;
    [SerializeField]
    private Material _select;
    [SerializeField]
    private Material _none;

    void Awake()
    {
        OnCheck += Check;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int SelectedID = PlayerPrefs.GetInt("SelectCharactor", 0);
        _selectCharactorImage.sprite = _dataBase.CharactorDatas[SelectedID].CharactorIcon;
        _skillText.text = _dataBase.CharactorDatas[SelectedID].SkillExplanation;
        _skillNameText.text = _dataBase.CharactorDatas[SelectedID].SkillName;
        _coolTimeText.text = "クールタイム:" + _dataBase.CharactorDatas[SelectedID].CoolTime.ToString() + "秒";
    }

    private void OnDestroy()
    {
        OnCheck -= Check;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnClick();
    }

    private void OnClick()
    {
        CharactorData data = _dataBase.CharactorDatas[_charactorID];
        _selectCharactorImage.sprite = _dataBase.CharactorDatas[_charactorID].CharactorIcon;
        _dataBase.SelectButton(data);
        data.SetaSkillExplanation(_skillText);
        data.SetSkillName(_skillNameText);
        data.SetCoolTimeText(_coolTimeText);

        int id = (int)PhotonNetwork.LocalPlayer.CustomProperties["CharacterID"];

        OnCheck?.Invoke(data);
    }

    private void Check(CharactorData data)
    {
        var image = GetComponent<Image>();
        if(data == _dataBase.CharactorDatas[_charactorID])
        {
            image.material = _select;
        }
        else
        {
            image.material = _none;
        }
    }
}
