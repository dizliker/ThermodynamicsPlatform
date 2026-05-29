using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class GasParticle : MonoBehaviour
{
    private Rigidbody rb;
    private Renderer rend;
    private SphereCollider sphereCol;
    private float originalRadius;
    private float baseSpeed = 5f;
    private float minTemp = 200f;
    private float maxTemp = 600f;
    private CarnotCylinder cylinder;

    void Awake()
    {
        cylinder = GetComponentInParent<CarnotCylinder>();
        if (cylinder == null) cylinder = FindObjectOfType<CarnotCylinder>();

        rend = GetComponent<Renderer>();
        if (rend == null)
        {
            var meshFilter = gameObject.AddComponent<MeshFilter>();
            meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            rend = gameObject.AddComponent<MeshRenderer>();
            rend.material = new Material(Shader.Find("Standard"));
            rend.material.color = Color.cyan;
        }

        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        sphereCol = GetComponent<SphereCollider>();
        if (sphereCol == null) sphereCol = gameObject.AddComponent<SphereCollider>();
        originalRadius = sphereCol.radius;

        rb.useGravity = false;
        rb.linearDamping = 0;
        rb.angularDamping = 0;
        rb.linearVelocity = Random.onUnitSphere * baseSpeed;

    }

    public void Initialize(CarnotCylinder cyl)
    {
        cylinder = cyl;
    }

    void FixedUpdate()
    {
        if (cylinder == null) return;

        cylinder.GetCylinderWorldBounds(out Vector3 minBounds, out Vector3 maxBounds);

        Vector3 pos = transform.position;
        bool corrected = false;

        if (pos.x < minBounds.x) { pos.x = minBounds.x; corrected = true; }
        if (pos.x > maxBounds.x) { pos.x = maxBounds.x; corrected = true; }
        if (pos.z < minBounds.z) { pos.z = minBounds.z; corrected = true; }
        if (pos.z > maxBounds.z) { pos.z = maxBounds.z; corrected = true; }
        if (pos.y < minBounds.y) { pos.y = minBounds.y; corrected = true; }
        if (pos.y > maxBounds.y) { pos.y = maxBounds.y; corrected = true; }

        if (corrected)
        {
            transform.position = pos;
            Vector3 center = (minBounds + maxBounds) * 0.5f;
            Vector3 dir = (pos - center).normalized;
            rb.linearVelocity = dir * rb.linearVelocity.magnitude;
        }
    }

    public void UpdateTemperature(float currentGasTemp)
    {
        if (rend == null) return;
        float t = Mathf.InverseLerp(minTemp, maxTemp, currentGasTemp);
        rend.material.color = Color.Lerp(Color.cyan, Color.red, t);
        float targetSpeed = Mathf.Lerp(2f, 12f, t);
        if (rb != null && rb.linearVelocity.magnitude > 0.01f)
            rb.linearVelocity = rb.linearVelocity.normalized * targetSpeed;
        else if (rb != null)
            rb.linearVelocity = Random.onUnitSphere * targetSpeed;
    }

    public void SetVolumeScale(float currentVolume, float minScale = 0.05f, float maxScale = 0.2f)
    {
        float scale = Mathf.Lerp(minScale, maxScale, currentVolume);
        transform.localScale = Vector3.one * scale;
        if (sphereCol != null)
            sphereCol.radius = originalRadius * scale;
    }
}