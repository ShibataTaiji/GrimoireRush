using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class Room : MonoBehaviourPunCallbacks
{
    private bool isLoadServer = false;

    public void OnClick()
    {
        if (isLoadServer)
        {
            PhotonNetwork.JoinRandomRoom();
            Debug.Log("Aaa");
        }
        else
        {
            Debug.Log("BB");
        }
    }

    private void Awake()
    {
        PhotonNetwork.ConnectUsingSettings();
    }

    /// <summary>
    /// サーバー接続完了時
    /// </summary>
    public override void OnConnectedToMaster()
    {
        isLoadServer = true;
    }

    // ランダムで参加できるルームが存在しないなら、新規でルームを作成する
    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        // ルームの参加人数を2人に設定する
        var roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 2;

        PhotonNetwork.CreateRoom(null, roomOptions);
        Debug.Log(PhotonNetwork.CurrentRoom.Name);

    }

    public override void OnJoinedRoom()
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount == PhotonNetwork.CurrentRoom.MaxPlayers)
        {
            Debug.Log(PhotonNetwork.CurrentRoom.Name);
            PhotonNetwork.CurrentRoom.IsOpen = false;
        }
    }
}
