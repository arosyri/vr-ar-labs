using System.Linq;
using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;

public class DesktopGrabber : MonoBehaviour
{
    public float maxDistance = 3f;
    public float holdDistance = 1.2f;

    private NetworkedPart held;
    private Rigidbody heldBody;
    private Vector3 throwVelocity;
    private GUIStyle style;

    void Start()
    {
        if (Application.isEditor) enabled = false;
    }

    void Update()
    {
        Camera cam = Camera.main;
        if (cam == null || Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && held == null) TryGrab(cam);
        if (Mouse.current.leftButton.wasReleasedThisFrame && held != null) Release();

        if (held != null)
        {
            holdDistance = Mathf.Clamp(holdDistance + Mouse.current.scroll.ReadValue().y * 0.001f, 0.6f, 2.5f);
        }
    }

    void TryGrab(Camera cam)
    {
        RaycastHit[] hits = Physics.RaycastAll(cam.transform.position, cam.transform.forward, maxDistance, ~0, QueryTriggerInteraction.Ignore)
                                   .OrderBy(h => h.distance).ToArray();

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<OVRCameraRig>() != null) continue;

            NetworkedPart part = hit.collider.GetComponentInParent<NetworkedPart>();
            if (part == null) return; 

            held = part;
            heldBody = part.GetComponent<Rigidbody>();
            throwVelocity = Vector3.zero;

            if (!part.photonView.IsMine) part.photonView.RequestOwnership();
            return;
        }
    }

    void FixedUpdate()
    {
        if (held == null) return;

        if (!held.photonView.IsMine) return;

        Camera cam = Camera.main;
        Vector3 target = cam.transform.position + cam.transform.forward * holdDistance;
        Vector3 newPosition = Vector3.Lerp(heldBody.position, target, 0.5f);

        Vector3 velocity = (newPosition - heldBody.position) / Time.fixedDeltaTime;
        throwVelocity = Vector3.Lerp(throwVelocity, velocity, 0.5f);

        heldBody.isKinematic = true; 
        heldBody.position = newPosition;
    }

    void Release()
    {
        if (held.photonView.IsMine)
        {
            heldBody.isKinematic = false;
            heldBody.linearVelocity = Vector3.ClampMagnitude(throwVelocity, 6f);
        }

        held = null;
        heldBody = null;
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 32 };
            style.normal.textColor = Color.yellow;
        }

        GUI.Label(new Rect(Screen.width / 2 - 10, Screen.height / 2 - 20, 40, 40), "+", style);
    }
}