using UnityEngine;
using TMPro;

public class TemperatureTile : MonoBehaviour
{
    public enum TemperatureState { Cold, Neutral, Hot }

    [Header("Temperature Settings")]
    public TemperatureState currentState = TemperatureState.Neutral;
    public float temperatureChangeRate = 0.5f; // Скорость изменения цвета

    [Header("Visual Settings")]
    private Color coldColor = new Color(0.5f, 0.6f, 1f);
    private Color neutralColor = new Color(0.7f, 0.75f, 0.8f);
    private Color hotColor = new Color(1f, 0.2f, 0.1f);
    private float coldHeight = 0.5f;
    private float neutralHeight = 1f;
    private float hotHeight = 1.5f;

    [Header("Emission")]
    public float coldEmissionIntensity = 0.2f;  // слабое синее свечение
    public float neutralEmissionIntensity = 0.0f; // нет свечения
    public float hotEmissionIntensity = 1.5f;    // сильное красное свечение

    private Color targetEmissionColor;

    [Header("Effects")]
    public ParticleSystem hotEffects;
    public ParticleSystem coldEffects;

    [Header("Effect Transition")]
    [Tooltip("Скорость появления эффекта (когда температура достигает целевой)")]
    public float effectFadeInSpeed = 2f;
    [Tooltip("Скорость исчезновения эффекта (при смене состояния)")]
    public float effectFadeOutSpeed = 15f;

    [Header("Temperature Display")]
    public TextMeshProUGUI temperatureText; // Ссылка на 3D текст

    private Material material;
    private Vector3 targetScale;
    private Color targetColor;

    private string temperatureValue; // Числовое значение температуры
    // Для плавного управления частицами
    private ParticleSystem.EmissionModule hotEmission;
    private ParticleSystem.EmissionModule coldEmission;
    private float targetHotRate = 0f;
    private float targetColdRate = 0f;
    void Start()
    {
        // Получаем материал и задаем начальные значения
        Renderer rend = GetComponent<Renderer>();
        material = rend.material; // Создаем копию материала!
        material.EnableKeyword("_EMISSION");
        if (hotEffects != null)
        {
            hotEmission = hotEffects.emission;
            hotEffects.Stop();
        }
        if (coldEffects != null)
        {
            coldEmission = coldEffects.emission;
            coldEffects.Stop();
        }
        else
        {
            if (coldEffects == null) Debug.LogWarning("ColdEffects не назначен");
            if (hotEffects == null) Debug.LogWarning("HotEffects не назначен");
        }
        if (temperatureText == null)
        {
            temperatureText = GetComponentInChildren<TextMeshProUGUI>();
            if (temperatureText == null)
            {
                Debug.LogWarning("TextMeshPro не найден на плитке " + gameObject.name);
            }
        }
        else
        {
            Vector3 textPos = transform.position;
            textPos.y = transform.position.y -1.0f;
            temperatureText.transform.position = textPos;

        }

        // Инициализируем состояние
        SetState(currentState);
    }

    void Update()
    {
        // Плавно меняем цвет и высоту (масштаб по Y)
        material.color = Color.Lerp(material.color, targetColor, Time.deltaTime * temperatureChangeRate);
        Color currentEmission = material.GetColor("_EmissionColor");
        Color newEmission = Color.Lerp(currentEmission, targetEmissionColor, Time.deltaTime * temperatureChangeRate);
        material.SetColor("_EmissionColor", newEmission);

        Vector3 newScale = transform.localScale;
        newScale.y = Mathf.Lerp(newScale.y, targetScale.y, Time.deltaTime * temperatureChangeRate);
        transform.localScale = newScale;
        // Плавное изменение интенсивности эффектов
        UpdateEffectIntensity();

    }
    void UpdateEffectIntensity()
    {
        // Горячие эффекты
        if (hotEffects != null)
        {
            float currentHotRate = hotEmission.rateOverTime.constant;
            float newHotRate = Mathf.Lerp(currentHotRate, targetHotRate,
                Time.deltaTime * (targetHotRate > currentHotRate ? effectFadeInSpeed : effectFadeOutSpeed));

            if (Mathf.Abs(newHotRate - currentHotRate) > 0.01f)
            {
                var rate = hotEmission.rateOverTime;
                rate.constant = newHotRate;
                hotEmission.rateOverTime = rate;
            }

            if (newHotRate > 0.01f && !hotEffects.isPlaying)
                hotEffects.Play();
            else if (newHotRate <= 0.01f && hotEffects.isPlaying)
                hotEffects.Stop();
        }

        // Холодные эффекты
        if (coldEffects != null)
        {
            float currentColdRate = coldEmission.rateOverTime.constant;
            float newColdRate = Mathf.Lerp(currentColdRate, targetColdRate,
                Time.deltaTime * (targetColdRate > currentColdRate ? effectFadeInSpeed : effectFadeOutSpeed));

            if (Mathf.Abs(newColdRate - currentColdRate) > 0.01f)
            {
                var rate = coldEmission.rateOverTime;
                rate.constant = newColdRate;
                coldEmission.rateOverTime = rate;
            }

            if (newColdRate > 0.01f && !coldEffects.isPlaying)
                coldEffects.Play();
            else if (newColdRate <= 0.01f && coldEffects.isPlaying)
                coldEffects.Stop();
        }
    }

    // Метод для изменения состояния
    public void SetState(TemperatureState newState)
    {
        currentState = newState;

        switch (newState)
        {
           
            case TemperatureState.Cold:
                targetColor = coldColor;
                targetEmissionColor = coldColor * coldEmissionIntensity;
                targetScale = new Vector3(1, coldHeight, 1);
                temperatureValue = "20°C";
                targetHotRate = 0f;
                targetColdRate = GetMaxEmissionRate(TemperatureState.Cold);
                break;
            case TemperatureState.Neutral:
                targetColor = neutralColor;
                targetEmissionColor = neutralColor * neutralEmissionIntensity;
                targetScale = new Vector3(1, neutralHeight, 1);
                temperatureValue = "40°C";
                targetHotRate = 0f;
                targetColdRate = 0f;
                break;
            case TemperatureState.Hot:
                targetColor = hotColor;
                targetEmissionColor = hotColor * hotEmissionIntensity;
                targetScale = new Vector3(1, hotHeight, 1);
                temperatureValue = "60°C";
                targetHotRate = GetMaxEmissionRate(TemperatureState.Hot);
                targetColdRate = 0f;
                break;
        }
        UpdateTemperatureText();
    }
    // Максимальная интенсивность частиц (количество в секунду) для каждого состояния
    private float GetMaxEmissionRate(TemperatureState state)
    {
        switch (state)
        {
            case TemperatureState.Hot: return 2f;  // искры
            case TemperatureState.Cold: return 10f; // туман/снежинки
            default: return 0f;
        }
    }
    // Метод для переключения между состояниями 
    public void CycleState()
    {
         
        int nextState = ((int)currentState + 1) % 3;
        SetState((TemperatureState)nextState);
    }

    // Обновление текста температуры
    void UpdateTemperatureText()
    {
        if (temperatureText != null)
        {
            string stateName = "";
            switch (currentState)
            {
                case TemperatureState.Cold:
                    stateName = "Холодная";
                    break;
                case TemperatureState.Neutral:
                    stateName = "Нейтральная";
                    break;
                case TemperatureState.Hot:
                    stateName = "Горячая";
                    break;
            }

            temperatureText.text = $"{stateName}\n{temperatureValue}";

            // Меняем цвет текста для контраста
            // Для светлых цветов плитки делаем темный текст, для темных - светлый
            //float brightness = (targetColor.r + targetColor.g + targetColor.b) / 3f;
           // temperatureText.color = brightness > 0.5f ? Color.black : Color.white;
        }
    }
    
}

