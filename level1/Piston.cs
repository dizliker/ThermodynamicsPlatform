using UnityEngine;

public class Piston : MonoBehaviour
{
    [Header("Piston Settings")]
    public float minHeight = 0.5f;     // Минимальная высота (опущен)
    public float maxHeight = 3.0f;     // Максимальная высота (поднят)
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
            // Устанавливаем начальную высоту
            movingPart.localPosition = new Vector3(
                initialPosition.x,
                minHeight,
                initialPosition.z
            );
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
            Vector3 currentPos = movingPart.localPosition;
            Vector3 targetPos = new Vector3(currentPos.x, targetHeight, currentPos.z);

            movingPart.localPosition = Vector3.Lerp(
                currentPos,
                targetPos,
                Time.deltaTime * 2f
            );
        }
    }

    void CalculateTemperature()
    {
        // Базовая комнатная температура
        currentTemperature = 20f;

        // Добавляем тепло от каждой свечи
        if (affectingCandles != null)
        {
            foreach (Candle candle in affectingCandles)
            {
                if (candle != null)
                {
                    currentTemperature += candle.GetHeatAtPosition(transform.position);
                }
            }
        }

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
        float temperatureRange = 30f; // Диапазон нагрева
        float normalizedTemp = Mathf.Clamp01((currentTemperature - temperatureThreshold) / temperatureRange);

        return Mathf.Lerp(minHeight, maxHeight, normalizedTemp);
    }

    void FindNearbyCandles()
    {
        Candle[] allCandles = FindObjectsOfType<Candle>();
        affectingCandles = allCandles;
    }

    

    // Для визуализации в редакторе
    void OnDrawGizmos()
    {
        if (movingPart != null && Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(movingPart.position, 0.5f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, movingPart.position);
        }
    }
}