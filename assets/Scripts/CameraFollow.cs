using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // Drag your player here
    public Vector3 offset = new Vector3(0f, 5f, -10f); // Distance from player
    public float smoothTime = 0.25f;  // Lower = snappier, Higher = smoother

    private Vector3 currentVelocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null) return;

        // Calculate target position with offset
        Vector3 targetPosition = target.position + offset;

        // Smoothly move the camera toward that position
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref currentVelocity,
            smoothTime
        );
    }
}
