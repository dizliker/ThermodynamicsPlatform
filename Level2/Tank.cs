using UnityEngine;
using TMPro;

public class Tank : MonoBehaviour
{
    [Header("Жидкость")]
    public string liquidName = "Вода";
    public float mass = 100f; // кг
    public float specificHeat = 4200f; // Дж/(кг·°C) - удельная теплоёмкость
    public float currentTemperature = 20f; // °C - начальная температура

    [Header("Настройки нагрева/охлаждения")]
    public float heatingRate = 5f; // °C за нажатие
    public float coolingRate = 5f; // °C за нажатие
    public float minTemperature = -10f; // Минимальная температура
    public float maxTemperature = 100f; // Максимальная температура

    [Header("Визуальные элементы")]
    public GameObject liquidVisual;
    public TextMeshPro infoText;
    public Material coldMaterial;
    public Material neutralMaterial;
    public Material hotMaterial;

    [Header("Эффекты")]
    public ParticleSystem heatingEffect;
    public ParticleSystem coolingEffect;
    public AudioClip heatingSound;
    public AudioClip coolingSound;

    private Renderer liquidRenderer;
    private Vector3 initialLiquidScale;
    private Vector3 initialLiquidPosition;
    private AudioSource audioSource;
    private float temperatureChangeCooldown = 0.2f;
    private float lastChangeTime;

    void Start()
    {
        if (liquidVisual != null)
        {
            liquidRenderer = liquidVisual.GetComponent<Renderer>();
            initialLiquidScale = liquidVisual.transform.localScale;
            initialLiquidPosition = liquidVisual.transform.localPosition;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        UpdateVisuals();
        UpdateInfoText();
    }


    public void HeatUp()
    {
        if (Time.time - lastChangeTime < temperatureChangeCooldown) return;

        currentTemperature += heatingRate;
        currentTemperature = Mathf.Clamp(currentTemperature, minTemperature, maxTemperature);

        // Эффекты
        if (heatingEffect != null)
            heatingEffect.Play();

        if (heatingSound != null)
            audioSource.PlayOneShot(heatingSound);

        UpdateVisuals();
        UpdateInfoText();
        lastChangeTime = Time.time;
    }

    public void CoolDown()
    {
        if (Time.time - lastChangeTime < temperatureChangeCooldown) return;

        currentTemperature -= coolingRate;
        currentTemperature = Mathf.Clamp(currentTemperature, minTemperature, maxTemperature);

        // Эффекты
        if (coolingEffect != null)
            coolingEffect.Play();

        if (coolingSound != null)
            audioSource.PlayOneShot(coolingSound);

        UpdateVisuals();
        UpdateInfoText();
        lastChangeTime = Time.time;
    }

    void UpdateVisuals()
    {
        if (liquidRenderer == null) return;

        // Изменяем цвет в зависимости от температуры
        float normalizedTemp = Mathf.InverseLerp(minTemperature, maxTemperature, currentTemperature);

        if (currentTemperature < 20f)
        {
            liquidRenderer.material = coldMaterial;
        }
        else if (currentTemperature > 50f)
        {
            liquidRenderer.material = hotMaterial;
        }
        else
        {
            liquidRenderer.material = neutralMaterial;
        }

        // Тепловое расширение (небольшое изменение уровня)
        float expansionFactor = 1f + (currentTemperature - 20f) * 0.002f;
        float newHeight = initialLiquidScale.y * expansionFactor;
        liquidVisual.transform.localScale = new Vector3(
            initialLiquidScale.x,
            newHeight,
            initialLiquidScale.z
        );
        float heightDifference = newHeight - initialLiquidScale.y;
        // Сдвигаем вверх на половину изменения высоты
        float yOffset = heightDifference / 2f;

        liquidVisual.transform.localPosition = new Vector3(
            initialLiquidPosition.x,
            initialLiquidPosition.y + yOffset,
            initialLiquidPosition.z
        );
    }

    void UpdateInfoText()
    {
        if (infoText != null)
        {
            infoText.text = $"{liquidName}\n" +
                           $"Масса: {mass} кг\n" +
                           $"c = {specificHeat} Дж/(кг·°C)\n" +
                           $"Т: {currentTemperature:F1}°C";
        }
    }


    // Для визуализации в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 1.5f);
    }
}