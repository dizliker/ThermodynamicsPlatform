using UnityEngine;
using TMPro;

public class Level5_Manager : MonoBehaviour, ILevelManager
{
    [Header("Основные объекты")]
    public RefrigerationMachine refrigerationMachine;
    public IceBridge iceBridge;
    public ThermalTask thermalTask;
    public LevelExit levelExit;

    [Header("Интерфейс")]
    public TextMeshProUGUI instructionText;
    public GameObject progressPanel;
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI efficiencyText;

    [Header("Настройки")]
    public float targetFreezeProgress = 100f; // 100% заморозки
    public float bridgeCompleteTime = 3f; // Время полной заморозки при оптимальном теплоотводе

    private bool levelCompleted = false;
    public bool IsLevelCompleted => iceBridge != null && iceBridge.GetFreezeProgress() >= targetFreezeProgress;
    private bool taskShown = false;
    [Header("Коллайдер на мосту льда")]
    public GameObject objectWithCollider;
    private Collider col;

    void Start()
    {
        col = objectWithCollider.GetComponent<Collider>();
        if (col == null)
            Debug.LogWarning("На iceBridge объекте нет коллайдера!");
        // Настройка инструкций
        if (instructionText != null)
        {
            instructionText.text = "Уровень 5: Цикл холодильной машины\n\n" +
                                 "Принцип:\n" +
                                 "• Чем холоднее теплоотвод, тем быстрее замораживается вода\n";
        }

        if (progressPanel != null)
            progressPanel.SetActive(true);

        UpdateUI();
    }

    void Update()
    {
        if (levelCompleted) return;

        // Обновляем UI
        UpdateUI();

        // Проверяем, заморожен ли мост полностью
        if (iceBridge != null && iceBridge.GetFreezeProgress() >= targetFreezeProgress && !taskShown)
        {
            OnBridgeCompleted();
        }
    }

    void UpdateUI()
    {
        if (iceBridge != null && progressText != null)
        {
            float progress = iceBridge.GetFreezeProgress();
            progressText.text = $"Заморожено: {progress:F1}%";
        }

        if (refrigerationMachine != null && efficiencyText != null)
        {
            float efficiency = refrigerationMachine.GetCurrentEfficiency();
            string heatSink = refrigerationMachine.GetCurrentHeatSinkName();
            float temp = refrigerationMachine.currentHeatSinkIndex >= 0 ?
                refrigerationMachine.heatSinks[refrigerationMachine.currentHeatSinkIndex].currentTemperature : 0;

            efficiencyText.text = $"Эффективность: {efficiency:F2}\n" +
                                 $"Теплоотвод: {heatSink}\n" +
                                 $"Температура: {temp:F1}°C";

            // Цвет текста: зелёный если холодный, красный если перегрет
            float t = Mathf.InverseLerp(5f, 30f, temp);
            efficiencyText.color = Color.Lerp(Color.green, Color.red, t);
        }
    }

    void OnBridgeCompleted()
    {
        taskShown = true;
        levelCompleted = true;

        // Активируем задачу
        if (thermalTask != null)
        {
            thermalTask.ShowTask();
        }
        if (col != null)
        {
            // Выключаем коллайдер на льду
            col.enabled = false;
        }


        Debug.Log("Ледяной мост завершен! Задача активирована.");
    }

    // Вызывается из RefrigerationMachine при изменении эффективности
    public void OnEfficiencyChanged(float efficiency)
    {
        // Можно добавить визуальную обратную связь
        if (efficiencyText != null)
        {
            efficiencyText.color = Color.Lerp(Color.red, Color.green, efficiency);
        }
    }
}