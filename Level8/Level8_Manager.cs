using TMPro;
using UnityEngine;

public class Level8_Manager : MonoBehaviour, ILevelManager
{
    public CarnotCylinder cylinder;
    public ThermalTask thermalTask;

    [Header("UI панели")]
    public TextMeshProUGUI instructionText;
    public GameObject progressPanel;   // панель с UI (скрывается при задаче/подсказке)
    public GameObject hintPanel;       // подсказка в начале уровня

    private bool completed = false;
    public bool IsLevelCompleted => completed;

    void Start()
    {
        if (cylinder != null)
            cylinder.OnCycleCompleted += OnCycleCompletedHandler;
        // Настройка инструкций
        if (instructionText != null)
        {
            instructionText.text = "Уровень 8: Цикл Карно\n\n" +
                                 "Изотермическое расширение,\n" +
                                 "Адиабатическое расширение,\n" +
                                 "Изотермическое сжатие,\n" +
                                 "Адиабатическое сжатие \n";
        }
        if (hintPanel != null)
            hintPanel.SetActive(true);
        if (progressPanel != null)
            progressPanel.SetActive(false); // скрываем, пока подсказка
    }

    private void OnCycleCompletedHandler(int cycles)
    {
        if (completed) return;
        if (cylinder.IsObjectiveComplete())
        {
            completed = true;
            Invoke("ShowTask", 1f);
        }
    }

    private void ShowTask()
    {
        if (thermalTask != null)
            thermalTask.ShowTask();
    }

    void Update()
    {
        // Управление панелью прогресса (скрывать при активной подсказке или задаче)
        if (progressPanel == null) return;
        bool hintActive = hintPanel != null && hintPanel.activeSelf;
        bool taskActive = thermalTask != null && thermalTask.taskPanel != null && thermalTask.taskPanel.activeSelf;
        progressPanel.SetActive(!hintActive && !taskActive);
    }
}