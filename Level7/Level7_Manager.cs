using TMPro;
using UnityEngine;

public class Level7_Manager : MonoBehaviour, ILevelManager
{
    public ThermalTask thermalTask;
    public LevelExit levelExit;
    public ThermalChamber chamber;

    [Header("UI панели")]
    public TextMeshProUGUI instructionText;
    public GameObject progressPanel;   // панель со слайдерами (будет скрываться)
    public GameObject hintPanel;       // панель с подсказкой в начале уровня

    private bool completed = false;
    public bool IsLevelCompleted => completed;

    void Start()
    {
        // Если hintPanel не назначена вручную, ищем по тегу
        if (hintPanel == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("HintPanel");
            if (found != null) hintPanel = found;
        }
        // Настройка инструкций
        if (instructionText != null)
        {
            instructionText.text = "Уровень 7: Теплопередача\n\n" +
                                 " Способы теплопередачи:\n" +
                                 "Теплопроводность,\n"+
                                 "Конвекция,\n"+
                                 "Излучение\n";
        }
        if (progressPanel == null)
            Debug.LogWarning("ProgressPanel не назначен в Level7_Manager!");
    }

    void Update()
    {
        if (progressPanel == null) return;

        // Проверяем, активна ли подсказка или задача
        bool hintActive = hintPanel != null && hintPanel.activeSelf;
        bool taskActive = thermalTask != null && thermalTask.taskPanel != null && thermalTask.taskPanel.activeSelf;

        // Панель прогресса должна быть видна, только если ничего не перекрывает
        bool shouldBeVisible = !hintActive && !taskActive;

        if (progressPanel.activeSelf != shouldBeVisible)
            progressPanel.SetActive(shouldBeVisible);
    }

    public void OnChamberStabilized()
    {
        if (completed) return;
        completed = true;
        Debug.Log("Температура стабилизирована. Показываем задачу.");
        if (thermalTask != null)
            thermalTask.ShowTask();
    }
}