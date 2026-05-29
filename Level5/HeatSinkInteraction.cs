using UnityEngine;
using TMPro;

public class HeatSinkInteraction : MonoBehaviour
{
    [Header("Настройки теплоотвода")]
    public string heatSinkName = "Теплоотвод";
    public float temperatureCelsius = 15f;
    public int heatSinkIndex = 0; // Индекс для RefrigerationMachine

    [Header("Визуальные элементы")]
    public TextMeshPro infoText;
    public GameObject selectionIndicator;
    public ParticleSystem heatParticles;

    [Header("Ссылки")]
    public RefrigerationMachine refrigerationMachine;

    private bool isSelected = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        UpdateInfoText();

        if (selectionIndicator != null)
            selectionIndicator.SetActive(false);
    }

    void Update()
    {
        if (Time.frameCount % 30 == 0) // раз в ~0.5 сек при 60 fps
            UpdateInfoText();
        // Проверяем взаимодействие с игроком
        if (Input.GetKeyDown(KeyCode.E) && IsPlayerNearby())
        {
            SelectHeatSink();
        }
    }

    bool IsPlayerNearby()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return false;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        return distance < 5f;
    }

    void SelectHeatSink()
    {
        if (refrigerationMachine == null)
        {
            Debug.LogError("RefrigerationMachine не назначена!");
            return;
        }

        refrigerationMachine.SelectHeatSink(heatSinkIndex);
        isSelected = true;

        // Визуальная обратная связь
        if (selectionIndicator != null)
            selectionIndicator.SetActive(true);

        if (heatParticles != null)
            heatParticles.Play();

        Debug.Log($"Выбран теплоотвод: {heatSinkName} ({temperatureCelsius}°C)");
    }

    void UpdateInfoText()
    {
        if (infoText != null && refrigerationMachine != null)
        {
            // Получаем актуальный теплоотвод
            if (refrigerationMachine.heatSinks != null && heatSinkIndex < refrigerationMachine.heatSinks.Length)
            {
                var sink = refrigerationMachine.heatSinks[heatSinkIndex];
                infoText.text = $"{heatSinkName}\n" +
                              $"Темп.: {sink.currentTemperature:F1}°C / {sink.baseTemperature:F0}°C\n" +
                              $"Нажмите E для выбора";

                // Меняем цвет текста в зависимости от нагрева
                float overheat = (sink.currentTemperature - sink.baseTemperature) / 50f;
                infoText.color = Color.Lerp(Color.white, Color.red, overheat);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Подсвечиваем текст
            if (infoText != null)
                infoText.color = Color.yellow;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Возвращаем обычный цвет
            if (infoText != null)
                infoText.color = Color.white;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = isSelected ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, 5f);
    }
}