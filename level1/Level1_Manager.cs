using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Level1_Manager : MonoBehaviour, ILevelManager
{
    [Header("Piston Configuration")]
    public Piston[] pistons;              // Все поршни на уровне
    public float[] targetHeights;         // Целевая высота для каждого поршня
    public float heightTolerance = 0.3f;  // Допустимое отклонение по высоте

    [Header("Task Settings")]
    public ThermalTask thermalTask;       // Общий скрипт задачи
      

    [Header("Debug")]
    public bool debugMode = false;
    public bool IsLevelCompleted => CheckPistonPositions();

    private bool taskShown = false;
    private bool levelCompleted = false;

    void Start()
    {
        

        Debug.Log($"Level1_Manager: {pistons.Length} поршней, {targetHeights.Length} целевых высот");

        // Проверяем, что все поршни назначены
        foreach (Piston piston in pistons)
        {
            if (piston == null)
            {
                Debug.LogError("Один из поршней не назначен в Level1_Manager!");
            }
        }
    }

    void Update()
    {
        // Если задача уже показана или уровень завершён, не проверяем
        if (taskShown || levelCompleted) return;

        // Проверяем, все ли поршни на нужной высоте
        bool allPistonsCorrect = CheckPistonPositions();

        if (allPistonsCorrect)
        {
            taskShown = true;
            Debug.Log("Все поршни на нужной высоте! Показываем задачу...");

            if (thermalTask != null)
            {
                thermalTask.ShowTask();
            }
            else
            {
                Debug.LogError("ThermalTask не назначен в Level1_Manager!");
            }
        }

        
    }

    bool CheckPistonPositions()
    {
        if (pistons.Length != targetHeights.Length)
        {
            Debug.LogError($"Количество поршней ({pistons.Length}) и целевых высот ({targetHeights.Length}) не совпадает!");
            return false;
        }

        for (int i = 0; i < pistons.Length; i++)
        {
            if (pistons[i] == null)
            {
                Debug.LogWarning($"Поршень с индексом {i} не назначен!");
                continue;
            }

            Transform movingPart = pistons[i].movingPart;
            if (movingPart == null)
            {
                Debug.LogWarning($"У поршня {pistons[i].name} нет movingPart!");
                continue;
            }

            // Получаем текущую абсолютную высоту
            float currentHeight =movingPart.position.y;
            Debug.Log($"Текущая высота i={i}:  {currentHeight}.");
            float targetHeight = targetHeights[i];
            Debug.Log($"Нужная высота i={i}:  {targetHeight}.");

            // Если высота поршня вне допустимого диапазона
            if (currentHeight < targetHeight)
            {
                return false;
            }
            
        }
        return true;

        
    }

}