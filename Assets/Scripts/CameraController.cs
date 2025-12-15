using UnityEngine;

public class CameraController : MonoBehaviour
{
 public Transform target;     // کاراکتر
    public float smoothSpeed = 0.125f; 
    public Vector3 offset;       // مثلا (0, 0, -10)

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
 
 }
