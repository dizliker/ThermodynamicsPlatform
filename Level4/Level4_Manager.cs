using UnityEngine;
using TMPro;

public class Level4_Manager : MonoBehaviour, ILevelManager
{
    [Header("Основные объекты")]
    public HeatEngine heatEngine;
    public ThermalTask thermalTask;
    public LevelExit levelExit;

    [Header("Интерфейс")]
    public TextMeshProUGUI instructionText;
    public GameObject taskHintPanel;
    public GameObject HeatPanel;
    [Header("Настройки")]
    public int requiredCanisters = 4;

    private bool taskShown = false;
    public bool IsLevelCompleted => heatEngine != null && heatEngine.GetAchievedWork() >= heatEngine.targetWork;
    private bool levelCompleted = false;
    void Start()
    {
        // Настройка инструкций
        if (instructionText != null)
        {
            instructionText.text = "Уровень 4: КПД тепловой машины\n\n" +
                                 "Задача:\n" +
                                 "1. Соберите 4 канистры топлива (автоматически)\n" +
                                 "2. Подойдите к двигателю и нажмите E\n" +
                                 "3. Запускайте циклы, пока не выполните работу\n" +
                                 "4. Целевая работа: 23 000 кДж\n\n";
        }
        if (HeatPanel != null)
            HeatPanel.SetActive(false);

        if (taskHintPanel != null)
            taskHintPanel.SetActive(false);

       

        

        Debug.Log("Уровень 5 загружен. Соберите 4 канистры топлива.");
    }

    // Вызывается из HeatEngine при достижении целевой работы
    public void OnTargetWorkReached()
    {
        if (taskShown) return;

        taskShown = true;
        if (HeatPanel != null)
            HeatPanel.SetActive(false);


        Invoke("ShowThermalTask", 3f);
    }

    void ShowThermalTask()
    {
        if (taskHintPanel != null)
            taskHintPanel.SetActive(false);

        if (thermalTask != null)
        {
            thermalTask.ShowTask();
        }
        else
        {
            Debug.LogError("ThermalTask не назначен!");
        }
        

        levelCompleted = true;
    }

    void Update()
    {
        if (levelCompleted) return;
        // Отслеживаем прогресс в реальном времени
        if (heatEngine != null && heatEngine.GetAchievedWork() >= heatEngine.targetWork)
        {
            OnTargetWorkReached();
        }
        
    }
}