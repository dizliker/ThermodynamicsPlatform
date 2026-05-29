using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EntropyChamber : MonoBehaviour
{
    [Header("Контейнер (границы)")]
    public Vector3 boundsMin = new Vector3(1.28f, 6.55f, 2.64f);
    public Vector3 boundsMax = new Vector3(8.84f, 11.14f, 4.11f);

    [Header("Стена (3D-бокс, через который нельзя пройти)")]
    public Vector3 wallBoundsMin = new Vector3(5.00f, 6.55f, 2.64f);
    public Vector3 wallBoundsMax = new Vector3(5.20f, 11.14f, 4.11f);

    [Header("Частицы")]
    public GameObject entropyParticlePrefab;
    public int particleCount = 30;
    [Range(0, 1)] public float hotRatio = 0.5f;

    [Header("Диффузия")]
    public float diffusionRate = 0.2f;
    public float diffusionInterval = 1f;

    [Header("Состояние (управляется из панели)")]
    public bool isGateOpen = false;
    public int currentMode = 0;
    public bool isIsolated = false;

    private List<EntropyParticle> particles = new List<EntropyParticle>();
    private Coroutine diffusionCoroutine;
    private float currentEntropy = 0f;

    void Start()
    {
        SpawnParticles();
        StartDiffusion();
    }

    void Update()
    {
        if (!isIsolated) UpdateEntropy();
    }

    void SpawnParticles()
    {
        foreach (var p in particles) if (p != null) Destroy(p.gameObject);
        particles.Clear();
        int hotCount = Mathf.RoundToInt(particleCount * hotRatio);
        for (int i = 0; i < particleCount; i++)
        {
            bool isHot = i < hotCount;
            Vector3 randomPos = new Vector3(
                Random.Range(boundsMin.x + 0.3f, boundsMax.x - 0.3f),
                Random.Range(boundsMin.y + 0.3f, boundsMax.y - 0.3f),
                Random.Range(boundsMin.z + 0.3f, boundsMax.z - 0.3f)
            );
            GameObject go = Instantiate(entropyParticlePrefab, randomPos, Quaternion.identity, transform);
            EntropyParticle ep = go.GetComponent<EntropyParticle>();
            ep.Initialize(this, isHot, randomPos, boundsMin, boundsMax, wallBoundsMin, wallBoundsMax);
            particles.Add(ep);
        }
    }

    void UpdateEntropy()
    {
        float wallCenterX = (wallBoundsMin.x + wallBoundsMax.x) / 2f;
        int leftTotal = 0, leftHot = 0, rightTotal = 0, rightHot = 0;
        foreach (var p in particles)
        {
            if (p == null) continue;
            if (p.transform.position.x < wallCenterX) { leftTotal++; if (p.isHot) leftHot++; }
            else { rightTotal++; if (p.isHot) rightHot++; }
        }
        float pLeft = leftTotal == 0 ? 0.5f : (float)leftHot / leftTotal;
        float pRight = rightTotal == 0 ? 0.5f : (float)rightHot / rightTotal;
        float entropyLeft = -pLeft * Mathf.Log(pLeft + 0.0001f, 2) - (1 - pLeft) * Mathf.Log(1 - pLeft + 0.0001f, 2);
        float entropyRight = -pRight * Mathf.Log(pRight + 0.0001f, 2) - (1 - pRight) * Mathf.Log(1 - pRight + 0.0001f, 2);
        currentEntropy = Mathf.Clamp01((entropyLeft + entropyRight) / 2f) * 100f;
    }

    void StartDiffusion() => diffusionCoroutine = StartCoroutine(DiffusionProcess());
    IEnumerator DiffusionProcess()
    {
        while (true)
        {
            yield return new WaitForSeconds(diffusionInterval);
            if (isIsolated) continue;
            if (!isGateOpen && particles.Count > 0 && Random.value < diffusionRate)
            {
                // Случайное перемешивание: выбрать частицу и случайно перебросить на другую сторону
                var p = particles[Random.Range(0, particles.Count)];
                if (p != null)
                {
                    float wallCenterX = (wallBoundsMin.x + wallBoundsMax.x) / 2f;
                    bool isLeft = p.transform.position.x < wallCenterX;
                    float newX = isLeft ? wallCenterX + 0.5f : wallCenterX - 0.5f;
                    Vector3 newPos = p.transform.position;
                    newPos.x = newX;
                    p.transform.position = newPos;
                }
            }
        }
    }

    public void SetGateOpen(bool open, int mode) { if (!isIsolated) { isGateOpen = open; currentMode = mode; } }
    public void IsolateSystem() { isIsolated = true; isGateOpen = false; if (diffusionCoroutine != null) StopCoroutine(diffusionCoroutine); }
    public float GetEntropyPercent() => currentEntropy;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Vector3 containerCenter = (boundsMin + boundsMax) / 2f;
        Vector3 containerSize = boundsMax - boundsMin;
        Gizmos.DrawWireCube(containerCenter, containerSize);

        Gizmos.color = Color.red;
        Vector3 wallCenter = (wallBoundsMin + wallBoundsMax) / 2f;
        Vector3 wallSize = wallBoundsMax - wallBoundsMin;
        Gizmos.DrawWireCube(wallCenter, wallSize);
    }
}