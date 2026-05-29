using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;
    public Vector3 offset;
    private void Start()
    {
        
    }
    void LateUpdate()
    {
        if (target == null) return;

        // Только следим по X и Y (или только по X для строгого 2D)
        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Фиксируем позицию Z камеры
        smoothedPosition.z = transform.position.z;

        transform.position = smoothedPosition;
    }
}