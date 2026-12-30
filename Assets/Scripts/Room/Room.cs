using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class Room : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private GameObject obj;
    private bool _isLoadServer = false;
    private bool _started = false;
    private bool _isClick = false;

    public void OnClick()
    {
        if (!_isLoadServer || _isClick) return;
        if (_isClick) return;

        if (!PhotonNetwork.IsConnected)
        {
            Debug.LogWarning("切断状態のため再接続します");
            _isLoadServer = false;
            PhotonNetwork.ConnectUsingSettings();
            return;
        }

        if (PhotonNetwork.InRoom)
        {
            Debug.LogWarning("すでにルーム内のため退室します");
            _isLoadServer = false;
            PhotonNetwork.LeaveRoom();
            return;
        }

        if (!_isLoadServer || !PhotonNetwork.IsConnectedAndReady || PhotonNetwork.Server != ServerConnection.MasterServer)
        {
            Debug.LogWarning($"準備中です。現在の状態: {PhotonNetwork.NetworkClientState} / Server: {PhotonNetwork.Server}");
            return;
        }

        _isClick = true;
        obj.SetActive(true);
        Debug.Log("Click");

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
        if (!_isClick) return;

        if (PhotonNetwork.InRoom && PhotonNetwork.CurrentRoom != null)
        {
            if (PhotonNetwork.CurrentRoom.PlayerCount < PhotonNetwork.CurrentRoom.MaxPlayers)
            {
                _isLoadServer = false;
                PhotonNetwork.LeaveRoom();
            }
        }
        else
        {
            Debug.LogWarning("現在ルームに入っていないため、退室処理をスキップしました。");
        }

        _isClick = false;
        obj.SetActive(false);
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

        if (PhotonNetwork.PlayerList.Length < 2) return;

        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (!player.CustomProperties.ContainsKey("CharacterID"))
            {
                return;
            }
        }

        obj.SetActive(false);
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

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        var roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 2;

        PhotonNetwork.CreateRoom(null, roomOptions);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        CheckStart();
    }

    public override void OnJoinedRoom()
    {
        CheckStart();
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.Log($"作成失敗: {message}");
        PhotonNetwork.JoinRandomRoom();
    }
}
