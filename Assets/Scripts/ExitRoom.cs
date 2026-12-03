using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class ExitRoom : MonoBehaviourPun
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }

        FadeManager.Instance.FadeIn();
    }
}
