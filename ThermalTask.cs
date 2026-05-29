using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ThermalTask : MonoBehaviour
{
    [System.Serializable]
    public class TaskConfig
    {
        public string levelName = "Уровень 0";
        [TextArea(5, 10)] public string questionText;
        [TextArea(2, 5)] public string correctAnswer;
        [TextArea(2, 5)] public string hintText;
        public TaskType taskType = TaskType.YesNo;
    }

    public enum TaskType
    {
        YesNo,      // Ответы "да"/"нет"
        Numeric,    // Числовой ответ
        Text        // Текстовый ответ
    }

    [Header("Настройки задачи для этого уровня")]
    public TaskConfig taskConfig; // НАСТРОЙКИ ДЛЯ ЭТОГО УРОВНЯ

    [Header("UI References")]
    public GameObject taskPanel;
    public TMP_InputField answerInputField;
    public TextMeshProUGUI resultText;
    public Button submitButton;
    public TextMeshProUGUI questionText;

    [Header("Настройки награды")]
    public GameObject rewardObject; // Префаб или объект награды
    public float rewardRaiseSpeed = 2f;
    public bool useReward = true;

    [Header("Настройки выхода")]
    public LevelExit levelExit; // Ссылка на скрипт выхода
    public bool activateExitOnSuccess = true;

    private bool isTaskActive = false;
    private bool isTaskCompleted = false;
    private Vector3 rewardInitialPosition;
    private Vector3 rewardHiddenPosition;

    //Скрытие подсказки
    public GameObject hint;
    public GameObject PanelSign;

    void Start()
    {
        // Проверяем наличие необходимых компонентов
        if (taskPanel != null)
        {
            taskPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("TaskPanel не назначен!");
        }

        if (submitButton != null)
        {
            submitButton.onClick.AddListener(CheckAnswer);
        }

        // Загружаем задачу для этого уровня
        LoadTask();

        // Настройка награды
        if (useReward && rewardObject != null)
        {
            rewardInitialPosition = rewardObject.transform.position;
            rewardHiddenPosition = rewardInitialPosition - Vector3.up * 8f;
            rewardObject.transform.position = rewardHiddenPosition;
        }

        Debug.Log($"Инициализирована задача для уровня: {taskConfig.levelName}");
    }

    // Загружает задачу из конфигурации
    void LoadTask()
    {
        if (questionText != null)
        {
            questionText.text = taskConfig.questionText;
        }

        // Настраиваем InputField в зависимости от типа задачи
        if (answerInputField != null)
        {
            switch (taskConfig.taskType)
            {
                case TaskType.Numeric:
                    answerInputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    answerInputField.characterLimit = 10;
                    break;
                case TaskType.YesNo:
                    answerInputField.contentType = TMP_InputField.ContentType.Standard;
                    answerInputField.characterLimit = 10;
                    break;
                case TaskType.Text:
                    answerInputField.contentType = TMP_InputField.ContentType.Standard;
                    answerInputField.characterLimit = 50;
                    break;
            }
        }
    }

    // Публичный метод для показа задачи
    public void ShowTask()
    {
        if (!CanShowTask())
        {           
                Debug.Log("Сначала выполните все задания уровня!");
            return;
        }

        if (isTaskCompleted)
        {
            Debug.Log("Задача уже выполнена!");
            return;
        }

        
        hint.SetActive(false);
        PanelSign.SetActive(false);

        isTaskActive = true;

        if (taskPanel != null)
        {
            taskPanel.SetActive(true);

            if (answerInputField != null)
            {
                answerInputField.text = "";
                answerInputField.Select();
                answerInputField.ActivateInputField();
            }

            if (resultText != null)
            {
                resultText.text = "Пожалуйста, введите ответ!";
                resultText.color = Color.white;
            }

            // Меняем текст кнопки на стандартный
            if (submitButton != null)
            {
                TextMeshProUGUI buttonText = submitButton.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = "Проверить ответ";
                }
                submitButton.onClick.RemoveAllListeners();
                submitButton.onClick.AddListener(CheckAnswer);
            }
        }

        // Остановка времени игры
        Time.timeScale = 0f;

        // Отключаем управление игроком
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = false;
        }
    }

    void CheckAnswer()
    {
        if (!isTaskActive) return;

        string userAnswer = answerInputField.text.Trim();

        // Нормализация ответа для сравнения
        string normalizedUserAnswer = userAnswer.ToLower();
        string normalizedCorrectAnswer = taskConfig.correctAnswer.ToLower();

        bool isCorrect = false;

        // Проверка ответа в зависимости от типа задачи
        switch (taskConfig.taskType)
        {
            case TaskType.YesNo:
                // Принимаем разные формы "да" и "нет"
                string[] yesVariants = { "да", "д", "yes", "y" };
                string[] noVariants = { "нет", "н", "no", "n" };

                if (normalizedCorrectAnswer == "да")
                {
                    isCorrect = System.Array.Exists(yesVariants, variant => normalizedUserAnswer == variant);
                }
                else if (normalizedCorrectAnswer == "нет")
                {
                    isCorrect = System.Array.Exists(noVariants, variant => normalizedUserAnswer == variant);
                }
                else
                {
                    isCorrect = normalizedUserAnswer == normalizedCorrectAnswer;
                }
                break;

            case TaskType.Numeric:
                // Для числовых ответов сравниваем как числа
                if (int.TryParse(userAnswer, out int userNumber) &&
                    int.TryParse(taskConfig.correctAnswer, out int correctNumber))
                {
                    isCorrect = userNumber == correctNumber;
                }
                else
                {
                    // Если не удалось распарсить, сравниваем как строки
                    isCorrect = normalizedUserAnswer == normalizedCorrectAnswer;
                }
                break;

            default:
                isCorrect = normalizedUserAnswer == normalizedCorrectAnswer;
                break;
        }

        if (isCorrect)
        {
            OnTaskSuccess();
        }
        else
        {
            OnTaskFailure(taskConfig.hintText);
        }
    }

    void OnTaskSuccess()
    {
        isTaskCompleted = true;

        if (resultText != null)
        {
            resultText.text = $"Верно!\n\nУровень пройден!";
            resultText.color = Color.green;
        }

        // Меняем текст кнопки
        if (submitButton != null)
        {
            TextMeshProUGUI buttonText = submitButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = "Завершить уровень";
            }
            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(HideTask);
        }

        // Активируем выход, если нужно
        if (activateExitOnSuccess && levelExit != null)
        {
            levelExit.ActivateExit();
        }

        // Поднимаем награду, если нужно
        if (useReward && rewardObject != null)
        {
            StartCoroutine(RaiseReward());
        }

        Debug.Log($"Задача уровня '{taskConfig.levelName}' выполнена!");
    }

    void OnTaskFailure(string hint)
    {
        if (resultText != null)
        {
            resultText.text = $"Неверно. Попробуйте еще раз.\n\nПодсказка: {hint}";
            resultText.color = Color.red;
        }

        // Фокусируемся на поле ввода для повторной попытки
        if (answerInputField != null)
        {
            answerInputField.Select();
            answerInputField.ActivateInputField();
        }
    }

    System.Collections.IEnumerator RaiseReward()
    {
        if (rewardObject == null) yield break;

        while (Vector3.Distance(rewardObject.transform.position, rewardInitialPosition) > 0.1f)
        {
            rewardObject.transform.position = Vector3.MoveTowards(
                rewardObject.transform.position,
                rewardInitialPosition,
                rewardRaiseSpeed * Time.deltaTime
            );
            yield return null;
        }

        rewardObject.transform.position = rewardInitialPosition;
        Debug.Log("Награда поднята!");
    }

    public void HideTask()
    {
        isTaskActive = false;

        if (taskPanel != null)
        {
            taskPanel.SetActive(false);
        }

        // Восстанавливаем время
        Time.timeScale = 1f;

        // Включаем управление игроком
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.enabled = true;
        }

        Debug.Log("Задача скрыта");
        hint.SetActive(true);
        PanelSign.SetActive(false);
    }

    void Update()
    {
        // ========== : открытие/закрытие задачи по F2 ==========
        if (Input.GetKeyDown(KeyCode.F2))
        {
            if (!isTaskActive && CanShowTask())
                ShowTask();
            else if (!CanShowTask())
            {
                
            }
            else if (isTaskActive)
                HideTask();
        }
        // ==============================================================

        // Для закрытия панели по Escape 
        if (isTaskActive && Input.GetKeyDown(KeyCode.Escape))
        {
            HideTask();
        }

        // Автоматическое перемещение награды (если не используем корутину)
        if (useReward && rewardObject != null && isTaskCompleted)
        {
            float step = rewardRaiseSpeed * Time.deltaTime;
            rewardObject.transform.position = Vector3.MoveTowards(
                rewardObject.transform.position,
                rewardInitialPosition,
                step
            );
        }
    }

    // Геттер для проверки, выполнена ли задача
    public bool IsTaskCompleted()
    {
        return isTaskCompleted;
    }

    private ILevelManager FindLevelManager()
    {
        // Ищем любой MonoBehaviour, реализующий ILevelManager
        var managers = FindObjectsOfType<MonoBehaviour>();
        foreach (var m in managers)
        {
            if (m is ILevelManager levelManager)
                return levelManager;
        }
        return null;
    }
    private bool CanShowTask()
    {
        if (isTaskCompleted) return false;

        ILevelManager lm = FindLevelManager();
        if (lm != null)
        {
            return lm.IsLevelCompleted;
        }
        return true; // если менеджера уровня нет – разрешаем (старое поведение)
    }
}