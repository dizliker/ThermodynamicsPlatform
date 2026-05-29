using UnityEngine;
using System.Collections;

public class SwitchLever : MonoBehaviour
{
    [Header("Настройки поворота")]
    public Vector3 offRotation = Vector3.zero;      // 0,0,0 (выключено)
    public Vector3 onRotation = new Vector3(0, 0, -90); // включено (ось Z -90)
    public float rotationSpeed = 180f;              // градусов в секунду (быстрый поворот)

    private bool isMoving = false;
    private Coroutine rotationCoroutine;

    
    // Переключить рычаг в положение On
    
    public void TurnOn()
    {
        if (rotationCoroutine != null)
            StopCoroutine(rotationCoroutine);
        rotationCoroutine = StartCoroutine(RotateTo(onRotation));
    }

    
    // Переключить рычаг в положение Off
    
    public void TurnOff()
    {
        if (rotationCoroutine != null)
            StopCoroutine(rotationCoroutine);
        rotationCoroutine = StartCoroutine(RotateTo(offRotation));
    }

    IEnumerator RotateTo(Vector3 targetEuler)
    {
        isMoving = true;
        Quaternion startRot = transform.localRotation;
        Quaternion targetRot = Quaternion.Euler(targetEuler);
        float angleDiff = Quaternion.Angle(startRot, targetRot);
        float duration = angleDiff / rotationSpeed; // время в секундах

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        transform.localRotation = targetRot;
        isMoving = false;
        rotationCoroutine = null;
    }
}