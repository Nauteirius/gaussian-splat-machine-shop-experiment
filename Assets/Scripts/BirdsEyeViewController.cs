using UnityEngine;
using Unity.XR.CoreUtils;

public class BirdsEyeViewController : MonoBehaviour
{
    public Transform birdsEyeDestination;

    private XROrigin xrOrigin;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private bool isBirdsEye = false;

    void Start()
    {
        // Find the XR Rig in the Base scene
        xrOrigin = FindObjectOfType<XROrigin>();

        if (xrOrigin == null)
        {
            Debug.LogError("XR Origin not found!");
        }
    }

    public void ToggleBirdsEyeView()
    {
        if (xrOrigin == null || birdsEyeDestination == null)
        {
            Debug.LogWarning("XR Origin or BirdsEyeDestination is missing!");
            return;
        }

        if (!isBirdsEye)
        {
            // Save the original XR Rig position and rotation
            originalPosition = xrOrigin.transform.position;
            originalRotation = xrOrigin.transform.rotation;

            // Move the player's floor position to the elevated platform
            Vector3 cameraTarget =
                birdsEyeDestination.position +
                Vector3.up * xrOrigin.CameraInOriginSpaceHeight;

            xrOrigin.MoveCameraToWorldLocation(cameraTarget);

            isBirdsEye = true;
        }
        else
        {
            // Return to the original workshop position
            xrOrigin.transform.SetPositionAndRotation(
                originalPosition,
                originalRotation
            );

            isBirdsEye = false;
        }
    }
}
