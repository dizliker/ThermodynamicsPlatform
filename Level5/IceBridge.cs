using UnityEngine;
using System.Collections;

public class IceBridge : MonoBehaviour
{
    [Header("Сегменты моста")]
    public GameObject[] bridgeSegments; // Постепенно активируемые сегменты
    public float[] segmentThresholds; // Процент заморозки для активации каждого сегмента

    [Header("Визуальные эффекты")]
    public Material iceMaterial;
    public Material waterMaterial;
    public ParticleSystem freezeEffect;
    public AudioClip freezeSound;

    [Header("Настройки")]
    public float currentFreezePercent = 0f;
    public float maxFreezePercent = 100f;
    public float meltRate = 0.1f; // Медленное таяние, когда машина не работает

    private Renderer[] segmentRenderers;
    private Collider[] segmentColliders;
    private AudioSource audioSource;
    private Collider col;
    void Start()
    {
        col = GetComponent<Collider>();
        // Проверяем, есть ли коллайдер
        if (col != null)
        {
            // Включаем коллайдер
            col.enabled = true;
        }
        // Инициализируем массивы
        segmentRenderers = new Renderer[bridgeSegments.Length];
        segmentColliders = new Collider[bridgeSegments.Length];

        for (int i = 0; i < bridgeSegments.Length; i++)
        {
            if (bridgeSegments[i] != null)
            {
                segmentRenderers[i] = bridgeSegments[i].GetComponent<Renderer>();
                segmentColliders[i] = bridgeSegments[i].GetComponent<Collider>();

                // Начинаем с воды
                if (segmentRenderers[i] != null)
                {
                    segmentRenderers[i].material = waterMaterial;
                    segmentRenderers[i].enabled = true;
                }

                // Выключаем коллайдеры
                if (segmentColliders[i] != null)
                    segmentColliders[i].enabled = false;
            }
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        // Медленное таяние, если не замораживаем
        if (currentFreezePercent > 0 && !IsBridgeComplete())
        {
            currentFreezePercent = Mathf.Max(0, currentFreezePercent - meltRate * Time.deltaTime);
            UpdateBridgeVisuals();
        }
    }

    public void Freeze(float amount)
    {
        if (amount <= 0) return;

        float previousPercent = currentFreezePercent;
        currentFreezePercent = Mathf.Min(maxFreezePercent, currentFreezePercent + amount);

        // Визуальные эффекты при заморозке
        if (freezeEffect != null && previousPercent < 100 && currentFreezePercent >= 100)
        {
            freezeEffect.Play();
        }

        // Звук заморозки
        if (freezeSound != null && amount > 0.5f)
        {
            if (!audioSource.isPlaying)
                audioSource.PlayOneShot(freezeSound, Mathf.Clamp01(amount / 5f));
        }

        UpdateBridgeVisuals();
    }

    void UpdateBridgeVisuals()
    {
        for (int i = 0; i < bridgeSegments.Length; i++)
        {
            if (bridgeSegments[i] == null) continue;

            bool shouldBeActive = currentFreezePercent >= segmentThresholds[i];

            // Управление коллайдером
            if (segmentColliders[i] != null)
                segmentColliders[i].enabled = shouldBeActive;

            // Управление материалом
            if (segmentRenderers[i] != null)
            {
                if (shouldBeActive)
                {
                    // Сегмент замёрз — ставим лёд
                    segmentRenderers[i].material = iceMaterial;
                    // Эффект ледяного блеска
                    float freezeAmount = Mathf.Clamp01((currentFreezePercent - segmentThresholds[i]) / 20f);
                    Color emissionColor = Color.cyan * freezeAmount * 0.5f;
                    segmentRenderers[i].material.SetColor("_EmissionColor", emissionColor);
                }
                else
                {
                    // Сегмент не замёрз или тает — ставим воду
                    segmentRenderers[i].material = waterMaterial;
                    // Сбрасываем эмиссию
                    segmentRenderers[i].material.SetColor("_EmissionColor", Color.black);
                }
            }
        }
    }

    public float GetFreezeProgress()
    {
        return currentFreezePercent;
    }

    public bool IsBridgeComplete()
    {
        return currentFreezePercent >= maxFreezePercent;
    }

   

    void OnDrawGizmos()
    {
        if (bridgeSegments != null)
        {
            Gizmos.color = Color.blue;
            foreach (GameObject segment in bridgeSegments)
            {
                if (segment != null)
                    Gizmos.DrawWireCube(segment.transform.position, segment.transform.localScale);
            }
        }
    }
}