using Photon.Pun;
using TMPro;
using UnityEngine;

public class AvatarSync : MonoBehaviourPun, IPunObservable
{
    [Header("Parts of the avatar")]
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;
    public TMP_Text nameTag;
    public Renderer[] tintRenderers;

    [Header("Debug")]
    public bool showOwnAvatar = false;

    private Transform headSource;
    private Transform leftSource;
    private Transform rightSource;
    private bool desktopMode;

    private Vector3 headPos, leftPos, rightPos;
    private Quaternion headRot, leftRot, rightRot;
    private bool receivedAny;

    private static readonly Color[] colors =
    {
        new Color(0.2f, 0.8f, 1f), new Color(1f, 0.6f, 0.2f),
        new Color(0.5f, 1f, 0.4f), new Color(1f, 0.4f, 0.8f)
    };

    public void Init(Transform headSrc, Transform leftSrc, Transform rightSrc, bool desktop)
    {
        headSource = headSrc;
        leftSource = leftSrc;
        rightSource = rightSrc;
        desktopMode = desktop;
    }

    void Start()
    {
        Color color = colors[(photonView.OwnerActorNr - 1 + colors.Length) % colors.Length];
        foreach (Renderer r in tintRenderers) r.material.color = color;

        if (nameTag != null) nameTag.text = photonView.Owner.NickName;

        if (photonView.IsMine && !showOwnAvatar)
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        }
    }

    void LateUpdate()
    {
        if (photonView.IsMine) UpdateFromLocalPlayer();
        else UpdateFromNetwork();

        UpdateNameTag();
    }

    void UpdateFromLocalPlayer()
    {
        if (headSource == null) return;

        head.SetPositionAndRotation(headSource.position, headSource.rotation);

        if (desktopMode)
        {
            leftHand.position = headSource.position + headSource.forward * 0.4f - headSource.right * 0.25f - Vector3.up * 0.3f;
            rightHand.position = headSource.position + headSource.forward * 0.4f + headSource.right * 0.25f - Vector3.up * 0.3f;
            leftHand.rotation = headSource.rotation;
            rightHand.rotation = headSource.rotation;
        }
        else
        {
            leftHand.SetPositionAndRotation(leftSource.position, leftSource.rotation);
            rightHand.SetPositionAndRotation(rightSource.position, rightSource.rotation);
        }
    }

    void UpdateFromNetwork()
    {
        if (!receivedAny) return;

        float t = Time.deltaTime * 15f;
        head.position = Vector3.Lerp(head.position, headPos, t);
        head.rotation = Quaternion.Slerp(head.rotation, headRot, t);
        leftHand.position = Vector3.Lerp(leftHand.position, leftPos, t);
        leftHand.rotation = Quaternion.Slerp(leftHand.rotation, leftRot, t);
        rightHand.position = Vector3.Lerp(rightHand.position, rightPos, t);
        rightHand.rotation = Quaternion.Slerp(rightHand.rotation, rightRot, t);
    }

    void UpdateNameTag()
    {
        if (nameTag == null || Camera.main == null) return;

        nameTag.transform.position = head.position + Vector3.up * 0.25f;
        nameTag.transform.rotation = Quaternion.LookRotation(nameTag.transform.position - Camera.main.transform.position);
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(head.position);
            stream.SendNext(head.rotation);
            stream.SendNext(leftHand.position);
            stream.SendNext(leftHand.rotation);
            stream.SendNext(rightHand.position);
            stream.SendNext(rightHand.rotation);
        }
        else
        {
            headPos = (Vector3)stream.ReceiveNext();
            headRot = (Quaternion)stream.ReceiveNext();
            leftPos = (Vector3)stream.ReceiveNext();
            leftRot = (Quaternion)stream.ReceiveNext();
            rightPos = (Vector3)stream.ReceiveNext();
            rightRot = (Quaternion)stream.ReceiveNext();

            if (!receivedAny)
            {
                head.SetPositionAndRotation(headPos, headRot);
                leftHand.SetPositionAndRotation(leftPos, leftRot);
                rightHand.SetPositionAndRotation(rightPos, rightRot);
                receivedAny = true;
            }
        }
    }
}