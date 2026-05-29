using UnityEngine;

public class Paralax : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [Range(0f, 1f)] public float parallax = 0.5f;

    private Vector3 startPos;
    private Vector3 camStartPos;

    void Start()
    {
        if (!cam && Camera.main != null)
            cam = Camera.main.transform;

        startPos = transform.position;
        camStartPos = cam.position;
    }

    void LateUpdate()
    {
        if (!cam) return;

        Vector3 camDelta = cam.position - camStartPos; // сколько сместилась камера
        float distX = camDelta.x * (1f - parallax);
        float distY = camDelta.y * (1f - parallax);

        transform.position = new Vector3(startPos.x + distX, startPos.y + distY, startPos.z);
    }
}
