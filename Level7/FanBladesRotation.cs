using UnityEngine;

public class FanBladesRotation : MonoBehaviour
{
    public float maxSpeed = 720f; // градусов/сек при интенсивности 1
    private float currentSpeed = 0f;

    public void SetSpeed(float intensity)
    {
        currentSpeed = intensity * maxSpeed;
    }

    void Update()
    {
        if (currentSpeed != 0f)
            transform.Rotate(Vector3.right, currentSpeed * Time.deltaTime);
    }
}