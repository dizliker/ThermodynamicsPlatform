using UnityEngine;

public class Piston : MonoBehaviour
{
    [Header("Piston Settings")]
    public float minHeight = 0.5f;     // Высота при минимальной температуре (охлаждён)
    public float maxHeight = 30.0f;     // Высота при максимальной температуре (нагрет)
    public float temperatureThreshold = 25f; // Температура, при которой начинается движение
    public float sensitivity = 0.5f;   // Чувствительность к изменению температуры

    [Header("References")]
    public Transform movingPart;       // Визуальная движущаяся часть поршня
    public Candle[] affectingCandles;  // Массив свечей, которые влияют на этот поршень

    private float currentTemperature = 20f; // Начальная температура (комнатная)
    private Vector3 initialPosition;

    void Start()
    {
        if (movingPart != null)
        {
            initialPosition = movingPart.localPosition;
        }

        // Если свечи не назначены вручную, ищем все свечи в радиусе
        if (affectingCandles == null || affectingCandles.Length == 0)
        {
            FindNearbyCandles();
        }
    }

    void Update()
    {
        // 1. Считаем суммарную температуру от всех свечей
        CalculateTemperature();

        // 2. Вычисляем целевую высоту на основе температуры
        float targetHeight = CalculateTargetHeight();

        // 3. Плавно перемещаем поршень
        if (movingPart != null)
        {
            Vector3 targetPos = initialPosition;
            targetPos.y = targetHeight;

            movingPart.localPosition = Vector3.Lerp(
                movingPart.localPosition,
                targetPos,
                Time.deltaTime * 2f
            );
        }
    }

    void CalculateTemperature()
    {
        float totalHeat = 0f;

        // Базовая комнатная температура
        currentTemperature = 20f;

        // Добавляем тепло от каждой свечи
        foreach (Candle candle in affectingCandles)
        {
            if (candle != null)
            {
                totalHeat += candle.GetHeatAtPosition(transform.position);
            }
        }

        // Применяем тепло с чувствительностью
        currentTemperature += totalHeat * sensitivity;

        // Ограничиваем разумными значениями
        currentTemperature = Mathf.Clamp(currentTemperature, 0f, 100f);
    }

    float CalculateTargetHeight()
    {
        // Если температура ниже порога - поршень опущен
        if (currentTemperature <= temperatureThreshold)
        {
            return minHeight;
        }

        // Если температура выше порога - интерполируем между min и max
        float normalizedTemp = (currentTemperature - temperatureThreshold) / 30f; // 30f - диапазон нагрева
        normalizedTemp = Mathf.Clamp01(normalizedTemp);

        return Mathf.Lerp(minHeight, maxHeight, normalizedTemp);
    }

    void FindNearbyCandles()
    {
        // Находим все свечи на сцене (для простоты, в реальной игре лучше назначать вручную)
        Candle[] allCandles = FindObjectsOfType<Candle>();
        affectingCandles = allCandles;
    }

    // Для отладки: отображаем температуру и высоту
    void OnGUI()
    {
        if (Application.isEditor)
        {
            GUI.Label(new Rect(10, Screen.height - 30, 200, 20),
                     $"Piston Temp: {currentTemperature:F1}°C");
        }
    }
}