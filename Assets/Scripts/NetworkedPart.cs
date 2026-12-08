using System.Collections;
using Oculus.Interaction;
using Photon.Pun;
using UnityEngine;

public class NetworkedPart : MonoBehaviourPun, IPunObservable
{
    private Rigidbody rb;
    private Grabbable grabbable;

    private Vector3 netPosition;
    private Quaternion netRotation;
    private bool received;

    private bool heldLocally;

    private bool wasMine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabbable = GetComponent<Grabbable>();
    }

    void OnEnable()
    {
        if (grabbable != null) grabbable.WhenPointerEventRaised += OnPointerEvent;
    }

    void OnDisable()
    {
        if (grabbable != null) grabbable.WhenPointerEventRaised -= OnPointerEvent;
    }

    void OnPointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select)
        {
            heldLocally = true;
            if (!photonView.IsMine) photonView.RequestOwnership();
        }
        else if (evt.Type == PointerEventType.Unselect || evt.Type == PointerEventType.Cancel)
        {
            heldLocally = false;
            StartCoroutine(RestorePhysicsAfterRelease());
        }
    }


    IEnumerator RestorePhysicsAfterRelease()
    {
        yield return new WaitForSeconds(0.2f);
        if (photonView.IsMine && !heldLocally) rb.isKinematic = false;
    }

    void FixedUpdate()
    {
        if (photonView.IsMine)
        {
            if (!wasMine && !heldLocally) rb.isKinematic = false;
            wasMine = true;
            return;
        }

        wasMine = false;

        rb.isKinematic = true;

        if (!received) return;
        rb.position = Vector3.Lerp(rb.position, netPosition, Time.fixedDeltaTime * 15f);
        rb.rotation = Quaternion.Slerp(rb.rotation, netRotation, Time.fixedDeltaTime * 15f);
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(rb.position);
            stream.SendNext(rb.rotation);
        }
        else
        {
            netPosition = (Vector3)stream.ReceiveNext();
            netRotation = (Quaternion)stream.ReceiveNext();

            if (!received)
            {
                rb.position = netPosition;
                rb.rotation = netRotation;
                received = true;
            }
        }
    }
}