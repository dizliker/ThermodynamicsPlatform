using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Level2_Manager : MonoBehaviour, ILevelManager
{
    [Header("Резервуары")]
    public Tank[] tanks;

    [Header("Смеситель")]
    public Mixer mixer;

    [Header("Задача")]
    public ThermalTask thermalTask;

    [Header("Выход")]
    public LevelExit levelExit;

    [Header("Информация")]
    public TextMeshProUGUI instructionText;
    public bool IsLevelCompleted => levelCompleted;

    private bool levelCompleted = false;

    void Start()
    {
        // Обновляем инструкцию
        if (instructionText != null)
        {
            instructionText.text = "Управление:\n" +
                                 "E - нагреть резервуар\n" +
                                 "M - охладить резервуар\n" +
                                 "E на смесителе - смешать";
        }

        Debug.Log("Уровень 2: Уравнение теплового баланса");
        Debug.Log($"Загружено резервуаров: {tanks.Length}");
    }

    public void OnMixSuccess()
    {
        if (levelCompleted) return;

        levelCompleted = true;
        Invoke("ShowTask", 1f);
        Debug.Log("Температура достигнута! Задача активирована.");
    }
    private void ShowTask()
    {
        if (thermalTask != null)
            thermalTask.ShowTask();
    }

}