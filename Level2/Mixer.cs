using UnityEngine;
using TMPro;

public class Mixer : MonoBehaviour
{
    [Header("Резервуары")]
    public Tank tank1;
    public Tank tank2;

    [Header("Параметры смеси")]
    public float targetTemperature = 35f; // Целевая температура
    public float tolerance = 0.5f; // Допустимая погрешность

    [Header("Визуальные элементы")]
    public GameObject mixedLiquid;
    public TextMeshPro resultText;
    public ParticleSystem successParticles;
    public AudioClip mixSound;
    public AudioClip successSound;

    

    private float mixedTemperature = 20f;
    private bool isMixed = false;
    private bool taskActivated = false;
    private AudioSource audioSource;
    private Renderer mixedLiquidRenderer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (mixedLiquid != null)
        {
            mixedLiquidRenderer = mixedLiquid.GetComponent<Renderer>();
            mixedLiquid.SetActive(false);
        }

        UpdateResultText();
    }

    public void MixLiquids()
    {
        if (tank1 == null || tank2 == null)
        {
            Debug.LogError("Не назначены резервуары!");
            return;
        }

        // Уравнение теплового баланса: m1*c1*(t-t1) + m2*c2*(t-t2) = 0
        // Отсюда: t = (m1*c1*t1 + m2*c2*t2) / (m1*c1 + m2*c2)

        float numerator = tank1.mass * tank1.specificHeat * tank1.currentTemperature +
                         tank2.mass * tank2.specificHeat * tank2.currentTemperature;

        float denominator = tank1.mass * tank1.specificHeat +
                          tank2.mass * tank2.specificHeat;

        mixedTemperature = numerator / denominator;
        isMixed = true;

        // Визуализация
        if (mixedLiquid != null)
        {
            mixedLiquid.SetActive(true);

            // Цвет смеси - интерполяция между цветами двух жидкостей
            if (mixedLiquidRenderer != null)
            {
                Color color1 = GetTemperatureColor(tank1.currentTemperature);
                Color color2 = GetTemperatureColor(tank2.currentTemperature);
                mixedLiquidRenderer.material.color = Color.Lerp(color1, color2, 0.5f);
            }
        }

        // Звук
        if (mixSound != null)
            audioSource.PlayOneShot(mixSound);

        // Проверка успеха
        CheckSuccess();

        UpdateResultText();
    }

    Color GetTemperatureColor(float temp)
    {
        if (temp < 20f) return Color.blue;
        if (temp > 60f) return Color.red;

        // Интерполяция между синим и красным через зеленый
        float normalizedTemp = Mathf.Clamp01((temp - 20f) / 40f);
        if (normalizedTemp < 0.5f)
            return Color.Lerp(Color.blue, Color.green, normalizedTemp * 2f);
        else
            return Color.Lerp(Color.green, Color.red, (normalizedTemp - 0.5f) * 2f);
    }

    void CheckSuccess()
    {
        if (Mathf.Abs(mixedTemperature - targetTemperature) <= tolerance && !taskActivated)
        {
            taskActivated = true;

            if (successParticles != null)
                successParticles.Play();

            if (successSound != null)
                audioSource.PlayOneShot(successSound);

            Debug.Log($"Успех! Температура смеси: {mixedTemperature:F1}°C (цель: {targetTemperature}°C)");

            // Активируем задачу
            ThermalTask task = FindObjectOfType<ThermalTask>();
            if (task != null)
                task.ShowTask();

            // Сообщаем менеджеру об успехе
            Level2_Manager manager = FindObjectOfType<Level2_Manager>();
            if (manager != null)
                manager.OnMixSuccess();
        }
    }

    void UpdateResultText()
    {
        if (resultText != null)
        {
            if (isMixed)
            {
                string status = Mathf.Abs(mixedTemperature - targetTemperature) <= tolerance
                    ? "<color=green> ДОСТИГНУТА</color>"
                    : "<color=red> НЕ ДОСТИГНУТА</color>";

                resultText.text = $"Смесь: {mixedTemperature:F1}°C\n" +
                                 $"Цель: {targetTemperature}°C\n" +
                                 $"{status}";
            }
            else
            {
                resultText.text = $"Нажмите 'E' для смешивания\n" +
                                 $"Цель: {targetTemperature}°C";
            }
        }
    }
}