using UnityEngine;

public class FanRotation : MonoBehaviour
{
    [Header("Настройки вращения")]
    public float rotationSpeed = 500f; // Скорость вращения (градусов в секунду)
    public Vector3 rotationAxis = Vector3.right; // Ось вращения (X, Y или Z)

    private bool isActive = false;

    void Update()
    {
        if (isActive)
        {
            transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
        }
    }

    public void SetActive(bool active)
    {
        isActive = active;
    }
}