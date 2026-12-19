using Photon.Pun;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "CharactorDataBase", menuName = "Scriptable Objects/CharactorDataBase")]
public class CharactorDataBase : ScriptableObject
{
    public List<CharactorData> CharactorDatas;
    public CharactorData SelectData;

    public void SelectButton(CharactorData data)
    {
        foreach (var charactorData in CharactorDatas)
        {
            if (charactorData.ID == data.ID)
            {
                SelectData = charactorData;
                PlayerPrefs.SetInt("SelectCharactor", SelectData.ID);
                PlayerPrefs.Save();

                int id = SelectData.ID;
                ExitGames.Client.Photon.Hashtable properties = new ExitGames.Client.Photon.Hashtable
                {
                    { "CharacterID", id }
                };

                PhotonNetwork.LocalPlayer.SetCustomProperties(properties);
                return;
            }
        }
    }
}

[Serializable]
public class CharactorData
{
    public Sprite CharactorIcon;
    public Sprite SpecialIcon;
    public Sprite NoClickIcon;
    public Sprite SkillIcon;
    public Sprite LoseFace;
    public Sprite WinnerFace;
    public int ID;
    public int CoolTime;
    public AudioClip SpecialVoice;
    public AudioClip SkillVoice;
    public AudioClip SynergyVoice;
    public AudioClip AdvantageousVoice;
    public string SkillName;
    public string SkillExplanation;

    public void SetaSkillExplanation(TextMeshProUGUI text)
    {
        text.text = SkillExplanation;
    }

    public void SetSkillName(TextMeshProUGUI text)
    {
        text.text = SkillName;
    }

    public void SetCoolTimeText(TextMeshProUGUI text)
    {
        text.text = "クールタイム:" +CoolTime.ToString() + "秒";
    }
}
