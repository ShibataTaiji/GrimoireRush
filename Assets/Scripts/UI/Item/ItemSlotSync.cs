using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class ItemSlotSync : MonoBehaviourPun
{
    [SerializeField] DisplayItem _myDisplay;        // 自分のスロットUI
    [SerializeField] DisplayItem _opponentDisplay;  // 相手のスロットUI
}
