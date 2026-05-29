using UnityEngine;
using TMPro;

public class Level3_Manager : MonoBehaviour, ILevelManager
{
    [Header("Основной объект")]
    public IceWaterSteam iceObject;

    [Header("Свечи")]
    public Candle[] candles;

    [Header("Задача")]
    public ThermalTask thermalTask;

    [Header("Выход")]
    public LevelExit levelExit;

    [Header("Интерфейс")]
    public TextMeshProUGUI instructionText;
    public GameObject HeatPanel;

    private bool levelCompleted = false;
    public bool IsLevelCompleted => iceObject != null && iceObject.currentState == IceWaterSteam.State.Steam;
    private bool taskShown = false;

    void Start()
    {
        // Обновляем инструкцию
        if (instructionText != null)
        {
            instructionText.text = "Уровень 3: Агрегатные состояния\n\n" +
                                 "Поднесите свечу ко льду, чтобы растопить его\n" +
                                 "Продолжайте греть воду для создания облака пара";
        }
        if (HeatPanel != null)
            HeatPanel.SetActive(false);

    }

    void Update()
    {
        if (levelCompleted) return;

        // Проверяем, достигнут ли пар
        if (iceObject != null && iceObject.currentState == IceWaterSteam.State.Steam && !taskShown)
        {
            taskShown = true;
            if (HeatPanel != null)
                HeatPanel.SetActive(false);
            Invoke("ShowTask", 2f); // Показываем задачу через 2 секунды
        }

    }

    void ShowTask()
    {
        if (thermalTask != null)
        {
            thermalTask.ShowTask();
        }

        // Активируем выход после выполнения задачи
        if (levelExit != null)
        {
            levelExit.ActivateExit();
        }

        levelCompleted = true;
    }

}