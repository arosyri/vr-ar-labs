using Photon.Pun;
using UnityEngine;

public class AvatarSpawner : MonoBehaviourPunCallbacks
{
    public string avatarPrefabName = "NetworkAvatar";

    public override void OnJoinedRoom()
    {
        GameObject avatar = PhotonNetwork.Instantiate(avatarPrefabName, Vector3.zero, Quaternion.identity);

        OVRCameraRig rig = FindFirstObjectByType<OVRCameraRig>();

        bool desktop = !Application.isEditor;

        avatar.GetComponent<AvatarSync>().Init(rig.centerEyeAnchor, rig.leftHandAnchor, rig.rightHandAnchor, desktop);
    }
}