using UnityEngine;
using TMPro;

public class CondensationCollector : MonoBehaviour
{
    [Header("Параметры")]
    public float targetLiters = 1f;
    public float currentLiters = 0f;

    [Header("Визуализация")]
    public GameObject liquidModel;          // модель жидкости (например, куб)
    public ParticleSystem dropletParticles;
    public TextMeshProUGUI literText;

    private Vector3 originalScale;
    private Vector3 originalLocalPos;
    private float condensationRate = 0f;
    private float bottomY; // Y-координата дна модели в локальном пространстве

    void Start()
    {
        if (liquidModel != null)
        {
            originalScale = liquidModel.transform.localScale;
            originalLocalPos = liquidModel.transform.localPosition;
            // Вычисляем Y дна (предполагаем, что pivot в центре)
            bottomY = originalLocalPos.y - originalScale.y * 0.5f;
        }
        UpdateVisual();
    }

    public void AddCondensationRate(float rate)
    {
        condensationRate = rate;
    }

    void Update()
    {
        if (currentLiters < targetLiters)
        {
            currentLiters += condensationRate * Time.deltaTime;
            currentLiters = Mathf.Min(currentLiters, targetLiters);
            UpdateVisual();

            if (currentLiters >= targetLiters)
            {
                Level6_Manager manager = FindObjectOfType<Level6_Manager>();
                if (manager != null) manager.OnCollectionComplete();
            }
        }

        // Эффект капель, если идёт конденсация
        if (dropletParticles != null)
        {
            if (condensationRate > 0.001f && !dropletParticles.isPlaying)
                dropletParticles.Play();
            else if (condensationRate <= 0.001f && dropletParticles.isPlaying)
                dropletParticles.Stop();
        }
    }

    void UpdateVisual()
    {
        if (liquidModel == null) return;

        float t = currentLiters / targetLiters; // 0..1
        Vector3 newScale = originalScale;
        newScale.y = originalScale.y * t;

        // Новая позиция: дно остаётся на месте bottomY, а верх поднимается
        float newCenterY = bottomY + newScale.y * 0.5f;
        Vector3 newPos = originalLocalPos;
        newPos.y = newCenterY;

        liquidModel.transform.localScale = newScale;
        liquidModel.transform.localPosition = newPos;

        if (literText != null)
            literText.text = $"Собрано: {currentLiters:F2} / {targetLiters:F0} л";
    }

}