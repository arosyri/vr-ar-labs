using Photon.Pun;
using UnityEngine;

public class NetworkHUD : MonoBehaviour
{
    private GUIStyle style;

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 22 };
            style.normal.textColor = Color.yellow;
        }

        string text = PhotonNetwork.InRoom
            ? "Room: " + PhotonNetwork.CurrentRoom.Name + " | Players: " + PhotonNetwork.CurrentRoom.PlayerCount + " | You: " + PhotonNetwork.NickName
            : "Connecting...";

        GUI.Label(new Rect(10, 10, 900, 40), text, style);
    }
}