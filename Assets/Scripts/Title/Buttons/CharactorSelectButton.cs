using Photon.Pun;
using UnityEngine;
using UnityEngine.EventSystems;
using Image = UnityEngine.UI.Image;

public class CharactorSelectButton : MonoBehaviour,IPointerDownHandler
{
    [SerializeField]
    private CharactorDataBase _dataBase;
    [SerializeField]
    private int _charactorID = 0;
    [SerializeField]
    private Image _selectCharactorImage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int SelectedID = PlayerPrefs.GetInt("SelectCharactor", 0);
        _selectCharactorImage.sprite = _dataBase.CharactorDatas[SelectedID].CharactorIcon;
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

        int id = (int)PhotonNetwork.LocalPlayer.CustomProperties["CharacterID"];
        Debug.Log(_dataBase.CharactorDatas[id].CharactorIcon.name);
    }
}
