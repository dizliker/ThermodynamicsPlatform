using UnityEngine;
using TMPro;

public class ThermalChamber : MonoBehaviour
{
    [Header("Параметры образца")]
    public float targetTempMin = 18f;
    public float targetTempMax = 22f;
    public float coolingRate = 15f;        // Вт (условно)
    public float heatCapacity = 1000f;     // Дж/°C
    public float currentTemp = 20f;

    [Header("Ссылки на устройства")]
    public ConductionPlate plate;
    public ConvectionFan fan;
    public RadiationLamp lamp;

    [Header("Условия успеха")]
    public float requiredStableTime = 10f;
    private float stableTimer = 0f;

    [Header("UI")]
    public TextMeshProUGUI tempText;
    public UnityEngine.UI.Slider tempSlider;
    public GameObject successIndicator;    // мигает при стабилизации

    private bool completed = false;
    private Level7_Manager manager;

    void Start()
    {
        manager = FindObjectOfType<Level7_Manager>();
        if (successIndicator != null) successIndicator.SetActive(false);
    }

    void Update()
    {
        // Суммарный тепловой поток
        float totalHeat = 0f;
        if (plate != null) totalHeat += plate.GetCurrentHeatFlow();
        if (fan != null) totalHeat += fan.GetCurrentHeatFlow();
        if (lamp != null) totalHeat += lamp.GetCurrentHeatFlow();

        // Изменение температуры
        float deltaTemp = (totalHeat - coolingRate) / heatCapacity * Time.deltaTime;
        currentTemp += deltaTemp;
        currentTemp = Mathf.Clamp(currentTemp, -20f, 80f);

        UpdateUI();

        // Проверка стабилизации
        bool inTargetZone = (currentTemp >= targetTempMin && currentTemp <= targetTempMax);
        if (inTargetZone && !completed)
        {
            stableTimer += Time.deltaTime;
            if (stableTimer >= requiredStableTime)
            {
                completed = true;
                if (manager != null) manager.OnChamberStabilized();
            }
        }
        else
        {
            stableTimer = 0f;
        }
    }

    void UpdateUI()
    {
        if (tempText != null) tempText.text = $"Температура: {currentTemp:F1}°C";
        if (tempSlider != null) tempSlider.value = (currentTemp + 20f) / 100f; // диапазон -20..80 -> 0..1
        if (successIndicator != null) successIndicator.SetActive(stableTimer > 0);
    }
}