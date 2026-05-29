using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IceWaterSteam : MonoBehaviour
{
    public enum State { Ice, Water, Steam }
    public State currentState = State.Ice;

    [Header("Визуальные объекты")]
    public GameObject iceModel;
    public GameObject waterModel;
    public GameObject steamModel;
    public ParticleSystem meltingParticles;
    public ParticleSystem evaporationParticles;

    [Header("Настройки прогресса")]
    public float iceToWaterHeat = 100f; // Тепло для плавления
    public float waterToSteamHeat = 200f; // Тепло для испарения
    public float heatingRate = 10f; // Скорость нагрева от свечи
    public float coolingRate = 1f; // Скорость остывания
    public float heatingRange = 3f; // Дистанция, на которой свеча греет

    [Header("UI элементов")]
    public Slider progressSlider;
    public TextMeshProUGUI stateText;
    public TextMeshProUGUI heatText;
    public Image progressFill;
    public Color iceColor = Color.cyan;
    public Color waterColor = Color.blue;
    public Color steamColor = Color.gray;

    public GameObject HeatPanel;
    private bool heatpanelactive = false;

    [Header("Платформа из пара")]
    public BoxCollider steamCollider; // Коллайдер для облака пара
    public float steamLifetime = 30f; // Время жизни облака
    public float steamRiseSpeed = 0.5f; // Скорость подъема облака
    public Vector3 CurrentVelocity { get; private set; }
    private Vector3 lastPosition;

    [Header("Свечи ")]
    public Candle[] candles; 


    public float currentHeat = 0f;
    private float maxHeat;
    private Vector3 steamInitialPosition;
    private float steamTimer = 0f;
    private bool isBeingHeated = false;
    
    void Start()
    {
        
        SetState(State.Ice);
        maxHeat = iceToWaterHeat + waterToSteamHeat;

        if (steamCollider != null)
        {
            steamCollider.enabled = false;
            steamInitialPosition = steamModel.transform.position;
        }
        lastPosition = steamModel.transform.position;
        // Если свечи не назначены, ищем все на сцене
        if (candles == null || candles.Length == 0)
        {
            candles = FindObjectsOfType<Candle>();
           
        }

        UpdateUI();
    }

    void Update()
    {
        // Проверяем, есть ли рядом горящая свеча
        CheckForCandleHeat();

        if (isBeingHeated)
        {
            currentHeat += heatingRate * Time.deltaTime;

            // Проверка переходов между состояниями
            if (currentState == State.Ice && currentHeat >= iceToWaterHeat)
            {
                SetState(State.Water);
                if (meltingParticles != null) meltingParticles.Play();
            }
            else if (currentState == State.Water && currentHeat >= iceToWaterHeat + waterToSteamHeat)
            {
                SetState(State.Steam);
                if (evaporationParticles != null) evaporationParticles.Play();
            }
        }
        else if (currentHeat > 0 && currentState != State.Steam)
        {
            // Медленное остывание (только для льда и воды)
            currentHeat -= coolingRate * Time.deltaTime * 0.1f;
            currentHeat = Mathf.Max(currentHeat, 0);
        }

        // Обработка состояния пара
        if (currentState == State.Steam)
        {
            steamTimer += Time.deltaTime;

            // Пар поднимается
            Vector3 newPos = steamModel.transform.position + Vector3.up * steamRiseSpeed * Time.deltaTime;
            CurrentVelocity = (newPos - lastPosition) / Time.deltaTime;
            lastPosition = newPos;
            steamModel.transform.position = newPos;
            // Пар постепенно рассеивается
            if (steamTimer >= steamLifetime)
            {
                ResetToIce();
            }
        }
        else
        {
            CurrentVelocity = Vector3.zero;
        }

        UpdateUI();

    }

    void CheckForCandleHeat()
    {
        isBeingHeated = false;

        if (candles == null) return;

        foreach (Candle candle in candles)
        {
            if (candle != null && candle.currentState == Candle.CandleState.On)
            {
                float distance = Vector3.Distance(transform.position, candle.transform.position);

                if (distance <= heatingRange)
                {
                    isBeingHeated = true;
                    if (HeatPanel != null && !heatpanelactive )
                    {
                        HeatPanel.SetActive(true);
                        heatpanelactive = true;
                    }
                    // Визуальная обратная связь - можно добавить свечение
                    if (currentState == State.Ice)
                    {
                        // Лёд начинает блестеть
                        if (iceModel != null)
                        {
                            Renderer rend = iceModel.GetComponent<Renderer>();
                            if (rend != null)
                            {
                                float glowIntensity = 0.5f + Mathf.Sin(Time.time * 5f) * 0.3f;
                                rend.material.SetColor("_EmissionColor", Color.cyan * glowIntensity);
                            }
                        }
                    }
                    break; // Достаточно одной свечи
                }
            }
        }
    }

    void SetState(State newState)
    {
        currentState = newState;

        // Активируем соответствующие модели
        if (iceModel != null)
        {
            iceModel.SetActive(currentState == State.Ice);
            // Сбрасываем свечение
            Renderer iceRend = iceModel.GetComponent<Renderer>();
            if (iceRend != null)
            {
                iceRend.material.SetColor("_EmissionColor", Color.black);
            }
        }

        if (waterModel != null)
        {
            waterModel.SetActive(currentState == State.Water);
            // Делаем воду более прозрачной при начале испарения
            if (currentState == State.Water)
            {
                Renderer waterRend = waterModel.GetComponent<Renderer>();
                if (waterRend != null)
                {
                    float alpha = Mathf.Lerp(0.6f, 0.2f, (currentHeat - iceToWaterHeat) / waterToSteamHeat);
                    Color waterColor = waterRend.material.color;
                    waterColor.a = alpha;
                    waterRend.material.color = waterColor;
                }
            }
        }

        if (steamModel != null)
        {
            steamModel.SetActive(currentState == State.Steam);
        }

        // Включаем коллайдер пара для платформы
        if (steamCollider != null)
        {
            steamCollider.enabled = (currentState == State.Steam);
        }

        // Обнуляем таймер пара при переходе в это состояние
        if (currentState == State.Steam)
        {
            steamTimer = 0f;
        }

    }

    void UpdateUI()
    {
        
        if (progressSlider != null)
        {
            progressSlider.value = currentHeat / maxHeat;
        }

        if (progressFill != null)
        {
            // Изменяем цвет полоски прогресса
            if (currentState == State.Ice)
                progressFill.color = iceColor;
            else if (currentState == State.Water)
                progressFill.color = waterColor;
            else
                progressFill.color = steamColor;
        }

        if (stateText != null)
        {
            string stateName = "";
            switch (currentState)
            {
                case State.Ice: stateName = "ЛЁД"; break;
                case State.Water: stateName = "ВОДА"; break;
                case State.Steam: stateName = "ПАР"; break;
            }

            string heatStatus = isBeingHeated ? "<color=red>↑ НАГРЕВ</color>" : "<color=blue>↓ ОХЛАЖДЕНИЕ</color>";
            string progress = "";

            if (currentState == State.Ice)
                progress = $"Таяние: {(currentHeat / iceToWaterHeat * 100):F0}%";
            else if (currentState == State.Water)
                progress = $"Испарение: {((currentHeat - iceToWaterHeat) / waterToSteamHeat * 100):F0}%";
            else
                progress = $"Облако исчезнет через: {steamLifetime - steamTimer:F1}с";
            heatText.text = $"{heatStatus}";
            stateText.text = $"{stateName}\n{progress}";
        }
    }

    void ResetToIce()
    {
        currentHeat = 0f;
        steamTimer = 0f;
        SetState(State.Ice);

        // Возвращаем пар на исходную позицию
        if (steamModel != null)
            steamModel.transform.position = steamInitialPosition;
        


    }
    
}