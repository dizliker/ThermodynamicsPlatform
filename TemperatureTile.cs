using UnityEngine;
using TMPro;

public class TemperatureTile : MonoBehaviour
{
    public enum TemperatureState { Cold, Neutral, Hot }

    [Header("Temperature Settings")]
    public TemperatureState currentState = TemperatureState.Neutral;
    public float temperatureChangeRate = 0.5f; // Скорость изменения цвета

    [Header("Visual Settings")]
    private Color coldColor = Color.blue;
    private Color neutralColor = Color.green;
    private Color hotColor = Color.red;
    private float coldHeight = 0.5f;
    private float neutralHeight = 1f;
    private float hotHeight = 1.5f;
    [Header("Temperature Display")]
    public TextMeshProUGUI temperatureText; // Ссылка на 3D текст

    private Material material;
    private Vector3 targetScale;
    private Color targetColor;
    private string temperatureValue; // Числовое значение температуры

    void Start()
    {
        // Получаем материал и задаем начальные значения
        Renderer rend = GetComponent<Renderer>();
        material = rend.material; // Создаем копию материала!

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

        Vector3 newScale = transform.localScale;
        newScale.y = Mathf.Lerp(newScale.y, targetScale.y, Time.deltaTime * temperatureChangeRate);
        transform.localScale = newScale;

        // Обновляем положение текста, чтобы он всегда был над плиткой
        if (temperatureText != null)
        {
           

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
                targetScale = new Vector3(1, coldHeight, 1);
                temperatureValue = "20°C";
                break;
            case TemperatureState.Neutral:
                targetColor = neutralColor;
                targetScale = new Vector3(1, neutralHeight, 1);
                temperatureValue = "40°C";
                break;
            case TemperatureState.Hot:
                targetColor = hotColor;
                targetScale = new Vector3(1, hotHeight, 1);
                temperatureValue = "60°C";
                break;
        }
        UpdateTemperatureText();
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
            float brightness = (targetColor.r + targetColor.g + targetColor.b) / 3f;
            temperatureText.color = brightness > 0.5f ? Color.black : Color.white;
        }
    }

    

    // Добавляем кнопку в инспекторе для тестирования
    [ContextMenu("Test Cycle State")]
    void TestCycleState()
    {
        CycleState();
    }

    
}

