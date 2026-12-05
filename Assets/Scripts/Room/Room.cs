using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using static UnityEngine.Audio.GeneratorInstance;

public class Room : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private GameObject obj;
    private bool _isLoadServer = false;
    private bool _started = false;
    private bool _isClick = false;

    public void OnClick()
    {
        if (!_isLoadServer || _isClick)
            return;

        _isClick = true;
        obj.SetActive(true);

        var roomOptions = new RoomOptions
        {
            MaxPlayers = 2
        };

        PhotonNetwork.JoinRandomOrCreateRoom(
            expectedCustomRoomProperties: null,
            expectedMaxPlayers: 2,
            matchingType: MatchmakingMode.FillRoom,
            typedLobby: null,
            sqlLobbyFilter: null,
            expectedUsers: null,
            roomOptions: roomOptions
        );
    }

    public void OnClickLeaveRoom()
    {
        if (PhotonNetwork.CurrentRoom.PlayerCount < PhotonNetwork.CurrentRoom.MaxPlayers)
        {
            if (!PhotonNetwork.InRoom) return;

            _isClick = false;
            PhotonNetwork.LeaveRoom();
            obj.SetActive(false);
        }
    }

    private void Awake()
    {
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            _isLoadServer = PhotonNetwork.IsConnectedAndReady && !PhotonNetwork.InRoom;
        }

        int id = PlayerPrefs.GetInt("SelectCharactor", 0);
        ExitGames.Client.Photon.Hashtable properties = new ExitGames.Client.Photon.Hashtable
        {
            { "CharacterID", id }
        };

        PhotonNetwork.LocalPlayer.SetCustomProperties(properties);
    }

    private void CheckStart()
    {
        if (_started) return;
        if (PhotonNetwork.CurrentRoom.PlayerCount < PhotonNetwork.CurrentRoom.MaxPlayers) return;

        if (PhotonNetwork.CurrentRoom == null) return;

        // 2人揃っているか
        if (PhotonNetwork.PlayerList.Length < 2) return;

        // 全員のCharacterIDが登録されているか
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (!player.CustomProperties.ContainsKey("CharacterID"))
            {
                return;
            }
        }

        _started = true;

        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.CurrentRoom.IsOpen = false;
        }

        FadeManager.Instance.FadeOutLoadScene("InGame");
    }

    /// <summary>
    /// サーバー接続完了時
    /// </summary>
    public override void OnConnectedToMaster()
    {
        _isLoadServer = true;
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        _isClick = false;
        _isLoadServer = false;
    }

    // ランダムで参加できるルームが存在しないなら、新規でルームを作成する
    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        // ルームの参加人数を2人に設定する
        var roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 2;

        PhotonNetwork.CreateRoom(null, roomOptions);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        CheckStart(); // 1人目の部屋に誰かが入ってきたとき
    }

    public override void OnJoinedRoom()
    {
        CheckStart();
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log($"作成失敗: {message}");
        PhotonNetwork.JoinRandomRoom(); // もう一度ランダム参加からやり直す
    }
}
