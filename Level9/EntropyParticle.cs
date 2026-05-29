using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class EntropyParticle : MonoBehaviour
{
    public bool isHot = true;
    public Color hotColor = Color.red;
    public Color coldColor = Color.cyan;
    public float hotSpeed = 5f;
    public float coldSpeed = 2f;
    public float particleScale = 0.2f;

    private Rigidbody rb;
    private Renderer rend;
    private Collider col;
    private float currentSpeed;
    private EntropyChamber chamber;
    private Vector3 boundsMin, boundsMax;
    private Vector3 wallMin, wallMax;
    private float boundaryOffset = 0.2f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        rend = GetComponent<Renderer>();
        if (rend == null) rend = GetComponentInChildren<Renderer>();

        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void Initialize(EntropyChamber owner, bool hot, Vector3 position,
        Vector3 minBounds, Vector3 maxBounds, Vector3 wallMinBounds, Vector3 wallMaxBounds)
    {
        chamber = owner;
        isHot = hot;
        transform.position = position;
        transform.localScale = Vector3.one * particleScale;
        boundsMin = minBounds;
        boundsMax = maxBounds;
        wallMin = wallMinBounds;
        wallMax = wallMaxBounds;
        currentSpeed = isHot ? hotSpeed : coldSpeed;
        rend.material.color = isHot ? hotColor : coldColor;

        Vector3 randomDirection = Random.onUnitSphere;
        randomDirection.Normalize();
        rb.linearVelocity = randomDirection * currentSpeed;
    }

    void FixedUpdate()
    {
        if (chamber == null) return;

        Vector3 oldPos = transform.position;
        Vector3 pos = oldPos;
        Vector3 vel = rb.linearVelocity;
        bool corrected = false;

        // ----- Границы контейнера -----
        if (pos.x < boundsMin.x + boundaryOffset)
        {
            pos.x = boundsMin.x + boundaryOffset;
            vel.x = Mathf.Abs(vel.x);
            corrected = true;
        }
        else if (pos.x > boundsMax.x - boundaryOffset)
        {
            pos.x = boundsMax.x - boundaryOffset;
            vel.x = -Mathf.Abs(vel.x);
            corrected = true;
        }

        if (pos.y < boundsMin.y + boundaryOffset)
        {
            pos.y = boundsMin.y + boundaryOffset;
            vel.y = Mathf.Abs(vel.y);
            corrected = true;
        }
        else if (pos.y > boundsMax.y - boundaryOffset)
        {
            pos.y = boundsMax.y - boundaryOffset;
            vel.y = -Mathf.Abs(vel.y);
            corrected = true;
        }

        if (pos.z < boundsMin.z + boundaryOffset)
        {
            pos.z = boundsMin.z + boundaryOffset;
            vel.z = Mathf.Abs(vel.z);
            corrected = true;
        }
        else if (pos.z > boundsMax.z - boundaryOffset)
        {
            pos.z = boundsMax.z - boundaryOffset;
            vel.z = -Mathf.Abs(vel.z);
            corrected = true;
        }

        if (corrected)
        {
            transform.position = pos;
            rb.linearVelocity = vel;
        }

        // ----- Стена: решаем, отражать или пропустить -----
        Vector3 newPos = transform.position;
        if (newPos.x >= wallMin.x && newPos.x <= wallMax.x &&
            newPos.y >= wallMin.y && newPos.y <= wallMax.y &&
            newPos.z >= wallMin.z && newPos.z <= wallMax.z)
        {
            bool shouldPass = false;

            if (chamber.isGateOpen && !chamber.isIsolated)
            {
                ControlPanelUI panel = FindObjectOfType<ControlPanelUI>();
                if (panel != null && panel.GetCurrentFuel() > 0)
                {
                    float wallCenterX = (wallMin.x + wallMax.x) / 2f;
                    bool fromLeft = oldPos.x < wallCenterX;
                    if (chamber.currentMode == 0 && isHot && fromLeft)
                        shouldPass = true;
                    else if (chamber.currentMode == 1 && !isHot && !fromLeft)
                        shouldPass = true;
                }
            }

            if (!shouldPass)
            {
                // Отражаем обратно
                float distToLeft = Mathf.Abs(newPos.x - wallMin.x);
                float distToRight = Mathf.Abs(newPos.x - wallMax.x);
                if (distToLeft < distToRight)
                {
                    newPos.x = wallMin.x - boundaryOffset;
                    vel.x = -Mathf.Abs(vel.x);
                }
                else
                {
                    newPos.x = wallMax.x + boundaryOffset;
                    vel.x = Mathf.Abs(vel.x);
                }
                transform.position = newPos;
                rb.linearVelocity = vel;
            }
            // else — ничего не делаем, частица пролетает сквозь стену
        }

        // Поддержание скорости
        if (rb.linearVelocity.magnitude < currentSpeed * 0.8f && rb.linearVelocity.magnitude > 0.01f)
            rb.linearVelocity = rb.linearVelocity.normalized * currentSpeed;
    }
}