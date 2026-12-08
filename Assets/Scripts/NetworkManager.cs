using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    public string roomName = "WorkshopRoom";
    public byte maxPlayers = 4;

    public TMP_Text statusText;

    void Start()
    {
        PhotonNetwork.NickName = "Player" + Random.Range(100, 999);

        SetStatus("Connecting...");
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to master server, region: " + PhotonNetwork.CloudRegion);
        SetStatus("Joining lobby...");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("Joined lobby");

        RoomOptions options = new RoomOptions { MaxPlayers = maxPlayers };
        PhotonNetwork.JoinOrCreateRoom(roomName, options, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined room " + PhotonNetwork.CurrentRoom.Name + ", players: " + PhotonNetwork.CurrentRoom.PlayerCount);
        SetStatus("Room: " + PhotonNetwork.CurrentRoom.Name + ", players: " + PhotonNetwork.CurrentRoom.PlayerCount);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log(newPlayer.NickName + " joined, players: " + PhotonNetwork.CurrentRoom.PlayerCount);
        SetStatus("Room: " + PhotonNetwork.CurrentRoom.Name + ", players: " + PhotonNetwork.CurrentRoom.PlayerCount);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log(otherPlayer.NickName + " left, players: " + PhotonNetwork.CurrentRoom.PlayerCount);
        SetStatus("Room: " + PhotonNetwork.CurrentRoom.Name + ", players: " + PhotonNetwork.CurrentRoom.PlayerCount);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning("Disconnected: " + cause);
        SetStatus("Disconnected: " + cause);
    }

    void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }
}