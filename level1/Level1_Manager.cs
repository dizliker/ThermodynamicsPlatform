using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1_Manager : MonoBehaviour
{
    [Header("Piston Configuration")]
    public Piston[] pistons;              // Все поршни на уровне
    public float[] targetHeights;         // Целевая высота для каждого поршня (должна быть примерно достигнута)
    public float heightTolerance = 0.2f;  // Допустимое отклонение по высоте

    [Header("Task Settings")]
    public GameObject exitDoor;            // Выходная дверь (визуал)

    [Header("UI References")]
    public GameObject formulaDisplay;      // Отображение формулы ΔU = Q - A

    private bool taskShown = false;
    private bool levelCompleted = false;

    void Start()
    {
        if (exitDoor != null)
            exitDoor.SetActive(false);

        if (formulaDisplay != null)
            formulaDisplay.SetActive(true);
    }

    void Update()
    {
        // Если уровень уже завершён, не проверяем
        if (levelCompleted) return;

        // Проверяем, все ли поршни на нужной высоте
        bool allPistonsCorrect = CheckPistonPositions();

        if (allPistonsCorrect && !taskShown)
        {
            taskShown = true;
            ShowTask();
        }
    }

    bool CheckPistonPositions()
    {
        if (pistons.Length != targetHeights.Length)
        {
            Debug.LogError("Количество поршней и целевых высот не совпадает!");
            return false;
        }

        for (int i = 0; i < pistons.Length; i++)
        {
            if (pistons[i] == null) continue;

            Transform movingPart = pistons[i].movingPart;
            if (movingPart == null) continue;

            float currentHeight = movingPart.localPosition.y;
            float targetHeight = targetHeights[i];

            // Если высота поршня вне допустимого диапазона
            if (Mathf.Abs(currentHeight - targetHeight) > heightTolerance)
            {
                return false;
            }
        }

        return true;
    }

    void ShowTask()
    {
        ThermalTask task = FindObjectOfType<ThermalTask>();
        if (task != null)
        {
            task.ShowTask();
        }
    }

    // Этот метод будет вызываться из задачи при правильном ответе
    public void CompleteLevel()
    {
        levelCompleted = true;

        if (exitDoor != null)
        {
            exitDoor.SetActive(true);

            // Активируем скрипт выхода
            LevelExit exit = exitDoor.GetComponent<LevelExit>();
            if (exit != null)
            {
                exit.ActivateExit();
            }
        }

        if (formulaDisplay != null)
            formulaDisplay.SetActive(false);

        Debug.Log("Уровень 1 завершён!");
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}