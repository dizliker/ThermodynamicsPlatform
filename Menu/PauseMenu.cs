using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject pauseMenuPanel;
    public GameObject controllingPanel; // панель настроек (управления)
    public Button controllingBackButton;

    public Button resumeButton;
    public Button controllingButton;
    public Button menuButton;
    public TextMeshProUGUI pauseTitle;
    
    [Header("Settings")]
    public KeyCode pauseKey = KeyCode.Escape;
    public bool canPause = true;
    public string mainMenuScene = "MainMenu";

    private bool isPaused = false;
    private PlayerController playerController;

    void Start()
    {
        // Скрываем меню паузы при старте
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
        if (controllingPanel != null)
        {
            controllingPanel.SetActive(false);
        }


        // Находим игрока
        playerController = FindObjectOfType<PlayerController>();

        // Настраиваем кнопки
        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(ResumeGame);
        }

        if (menuButton != null)
        {
            menuButton.onClick.AddListener(GoToMainMenu);
        }
        if (controllingButton != null)
        {
            controllingButton.onClick.AddListener(OnControllingButtonClicked);
        }
        if (controllingBackButton != null)
        {
            controllingBackButton.onClick.AddListener(OnBackButtonClicked);
        }

    }

    void Update()
    {
        // Проверяем нажатие клавиши паузы
        if (Input.GetKeyDown(pauseKey) && canPause)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (isPaused) return;

        isPaused = true;

        // Останавливаем время
        Time.timeScale = 0f;

        // Показываем меню паузы
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(true);
        }
        if (controllingPanel != null)
            controllingPanel.SetActive(false);

        // Отключаем управление игроком
        if (playerController != null)
        {
            playerController.enabled = false;
        }

        // Отключаем камеру следования (если есть)
        CameraFollow2D cameraFollow = FindObjectOfType<CameraFollow2D>();
        if (cameraFollow != null)
        {
            cameraFollow.enabled = false;
        }

        // Делаем курсор видимым
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("Игра на паузе");
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;

        // Возобновляем время
        Time.timeScale = 1f;

        // Скрываем меню паузы
        if (pauseMenuPanel != null)
        {
            pauseMenuPanel.SetActive(false);
        }
        if (controllingPanel != null)
            controllingPanel.SetActive(false);

        // Включаем управление игроком
        if (playerController != null)
        {
            playerController.enabled = true;
        }

        // Включаем камеру следования 
        CameraFollow2D cameraFollow = FindObjectOfType<CameraFollow2D>();
        if (cameraFollow != null)
        {
            cameraFollow.enabled = true;
        }

        
        Debug.Log("Игра продолжена");
    }

    // Вызывается при нажатии кнопки "Управление" (Controlling).
    private void OnControllingButtonClicked()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        if (controllingPanel != null)
            controllingPanel.SetActive(true);

        Debug.Log("Открыта панель управления");
    }

    // Вызывается при нажатии кнопки "Назад" на панели управления.
    private void OnBackButtonClicked()
    {
        if (controllingPanel != null)
            controllingPanel.SetActive(false);

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);

        Debug.Log("Возврат в меню паузы");
    }
    public void GoToMainMenu()
    {
        // Возобновляем время перед переходом
        Time.timeScale = 1f;

        // Используем SimpleTransition если он есть
        if (SimpleTransition.instance != null)
        {
            SimpleTransition.LoadScene(mainMenuScene);
        }
        else
        {
            SceneManager.LoadScene(mainMenuScene);
        }
    }

    public void RestartLevel()
    {
        // Возобновляем время перед перезапуском
        Time.timeScale = 1f;

        string currentScene = SceneManager.GetActiveScene().name;
// Вызывается при нажатии кнопки "Управление" (Controlling).
        if (SimpleTransition.instance != null)
        {
            SimpleTransition.LoadScene(currentScene);
        }
        else
        {
            SceneManager.LoadScene(currentScene);
        }
    }

    // Метод для проверки, на паузе ли игра
    public bool IsGamePaused()
    {
        return isPaused;
    }

    // Метод для блокировки/разблокировки паузы (например, во время диалогов)
    public void SetPauseEnabled(bool enabled)
    {
        canPause = enabled;
    }
}