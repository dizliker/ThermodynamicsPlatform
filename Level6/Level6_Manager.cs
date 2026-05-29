using TMPro;
using UnityEngine;

public class Level6_Manager : MonoBehaviour, ILevelManager
{
    [Header("Ссылки")]
    public CondensationCollector collector;
    public ThermalTask thermalTask;
    public LevelExit levelExit;
    [Header("Интерфейс")]
    public TextMeshProUGUI instructionText;
    public GameObject progressPanel;
    public GameObject hintPanel;       // панель с подсказкой в начале уровня
                                       // 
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
            instructionText.text = "Уровень 6: эффект Джоуля–Томсона\n\n" +
                                 " Процесс предполагает снижение температуры газа при его прохождении через дроссель\n";
        }

        if (progressPanel == null) 
         { Debug.LogWarning("ProgressPanel не назначен в Level6_Manager!"); }
    }
    public void OnCollectionComplete()
    {
        if (completed) return;
        completed = true;
        Debug.Log("Жидкость собрана! Показываем задачу.");
        progressPanel.SetActive(false);
        thermalTask.ShowTask();
       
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
}