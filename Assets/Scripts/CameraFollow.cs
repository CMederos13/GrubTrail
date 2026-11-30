using UnityEngine;

// GrubTrail - Phase 1 chase camera.
// Put this on the Main Camera and drag the Truck into the Target slot.
public class CameraFollow : MonoBehaviour
{
    [Header("What to follow")]
    public Transform target;

    [Header("Position")]
    // Where the camera sits relative to the truck: up 5, behind 10.
    public Vector3 offset = new Vector3(0f, 5f, -10f);
    // How quickly the camera catches up (higher = snappier, lower = floatier).
    public float followSpeed = 5f;

    [Header("Aim")]
    // The camera looks at a point this far above the truck's center.
    public float lookHeight = 1f;

    // LateUpdate runs after the truck has moved this frame, so the camera never lags a frame behind.
    void LateUpdate()
    {
        if (target == null) return;

        // Only follow the truck's left/right turning (yaw), so the camera doesn't
        // tilt and roll every time the truck goes over a bump.
        Quaternion yaw = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
        Vector3 desiredPosition = target.position + yaw * offset;

        // Glide toward that spot instead of snapping to it.
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Point the camera at the truck.
        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
