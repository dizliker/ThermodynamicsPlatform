using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;


public class MainMenuManager : MonoBehaviour
{
    [Header("Название")]
    public GameObject TextMain;

    [Header("Основные кнопки")]
    public Button startButton;
    public Button levelsButton;
    public Button settingsButton;
    public Button exitButton;

    [Header("Панели")]
    public GameObject mainPanel;
    public GameObject levelsPanel;
    public GameObject settingsPanel;

    [Header("Настройки уровней")]
    public Button[] levelButtons; // Кнопки для выбора уровней
    public string[] levelSceneNames; // Имена сцен для уровней

    [Header("Кнопки 'Назад'")]
    public Button backButtonLevels;
    public Button backButtonSettings;

    [Header("Настройки звука")]
    public Slider musicSlider;
    public Slider soundSlider;
    public Toggle musicToggle;
    public Toggle soundToggle;

    [Header("Настройки графики")]
    public TMP_Dropdown resolutionDropdown;   // Выбор разрешения экрана
    public Toggle fullscreenToggle;           // Полноэкранный режим
    public TMP_Dropdown qualityDropdown;      // Уровень качества графики
    public Toggle vSyncToggle;                // Вертикальная синхронизация

    // Список доступных разрешений
    private List<Resolution> availableResolutions;
    private List<string> resolutionOptions;

    void Start()
    {
        // Инициализация кнопок главного меню
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (levelsButton != null)
            levelsButton.onClick.AddListener(ShowLevelsPanel);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(ShowSettingsPanel);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);

        if (backButtonLevels != null)
            backButtonLevels.onClick.AddListener(BackToMainMenu);

        if (backButtonSettings != null)
            backButtonSettings.onClick.AddListener(BackToMainMenu);

        if (TextMain != null)
            TextMain.SetActive(true);

        // Инициализация кнопок уровней
        InitializeLevelButtons();

        // Инициализация настроек (звук + графика)
        InitializeSettings();

        // Показываем главную панель
        ShowMainPanel();
    }

    void StartGame()
    {
        // Загружаем первый уровень
        SceneManager.LoadScene(levelSceneNames.Length > 0 ? levelSceneNames[0] : "Level1");
    }

    void ShowMainPanel()
    {
        mainPanel.SetActive(true);
        levelsPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    void ShowLevelsPanel()
    {
        mainPanel.SetActive(false);
        levelsPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    void ShowSettingsPanel()
    {
        mainPanel.SetActive(false);
        levelsPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    void InitializeLevelButtons()
    {
        for (int i = 0; i < levelButtons.Length && i < levelSceneNames.Length; i++)
        {
            int levelIndex = i;
            levelButtons[i].onClick.AddListener(() => LoadLevel(levelIndex));
            // Можно добавить проверку на пройденные уровни
            // levelButtons[i].interactable = IsLevelUnlocked(i);
        }
    }

    void LoadLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < levelSceneNames.Length)
        {
            SceneManager.LoadScene(levelSceneNames[levelIndex]);
        }
    }

    void InitializeSettings()
    {
        // --- Звуковые настройки ---
        float savedMusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        float savedSoundVolume = PlayerPrefs.GetFloat("SoundVolume", 0.8f);
        bool musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        bool soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        if (musicSlider != null)
        {
            musicSlider.value = savedMusicVolume;
            musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }
        if (soundSlider != null)
        {
            soundSlider.value = savedSoundVolume;
            soundSlider.onValueChanged.AddListener(OnSoundVolumeChanged);
        }
        if (musicToggle != null)
        {
            musicToggle.isOn = musicEnabled;
            musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        }
        if (soundToggle != null)
        {
            soundToggle.isOn = soundEnabled;
            soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        }

        // --- Графические настройки ---
        // Заполняем выпадающий список разрешений
        PopulateResolutionDropdown();

        // Загружаем сохранённые настройки графики
        if (resolutionDropdown != null)
        {
            int savedResolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", -1);
            if (savedResolutionIndex >= 0 && savedResolutionIndex < resolutionOptions.Count)
                resolutionDropdown.value = savedResolutionIndex;
            else
                resolutionDropdown.value = GetCurrentResolutionIndex(); // текущее разрешение
            resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        }

        if (fullscreenToggle != null)
        {
            bool savedFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
            fullscreenToggle.isOn = savedFullscreen;
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggled);
            // Применяем сразу
            Screen.fullScreen = savedFullscreen;
        }

        if (qualityDropdown != null)
        {
            // Заполняем список названий уровней качества
            qualityDropdown.ClearOptions();
            List<string> qualityNames = new List<string>(QualitySettings.names);
            qualityDropdown.AddOptions(qualityNames);

            int savedQuality = PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel());
            qualityDropdown.value = savedQuality;
            qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            // Применяем сразу
            QualitySettings.SetQualityLevel(savedQuality);
        }

        if (vSyncToggle != null)
        {
            bool savedVSync = PlayerPrefs.GetInt("VSync", 1) == 1;
            vSyncToggle.isOn = savedVSync;
            vSyncToggle.onValueChanged.AddListener(OnVSyncToggled);
            // Применяем сразу
            QualitySettings.vSyncCount = savedVSync ? 1 : 0;
        }
    }

    // ---------- Графические настройки ----------
    void PopulateResolutionDropdown()
    {
        availableResolutions = new List<Resolution>(Screen.resolutions);
        resolutionOptions = new List<string>();

        for (int i = 0; i < availableResolutions.Count; i++)
        {
            string option = availableResolutions[i].width + " x " + availableResolutions[i].height;
            resolutionOptions.Add(option);
        }

        if (resolutionDropdown != null)
        {
            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(resolutionOptions);
        }
    }

    int GetCurrentResolutionIndex()
    {
        Resolution current = Screen.currentResolution;
        for (int i = 0; i < availableResolutions.Count; i++)
        {
            if (availableResolutions[i].width == current.width &&
                availableResolutions[i].height == current.height)
                return i;
        }
        return 0; // если не нашли, возвращаем первое
    }

    void OnResolutionChanged(int index)
    {
        if (index < 0 || index >= availableResolutions.Count) return;
        Resolution res = availableResolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionIndex", index);
        PlayerPrefs.Save();
    }

    void OnFullscreenToggled(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt("QualityLevel", index);
        PlayerPrefs.Save();
    }

    void OnVSyncToggled(bool enable)
    {
        QualitySettings.vSyncCount = enable ? 1 : 0;
        PlayerPrefs.SetInt("VSync", enable ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Звуковые настройки 
    void OnMusicVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
        // Здесь можно обновить громкость музыки в аудио менеджере
    }

    void OnSoundVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("SoundVolume", value);
        PlayerPrefs.Save();
    }

    void OnMusicToggleChanged(bool value)
    {
        PlayerPrefs.SetInt("MusicEnabled", value ? 1 : 0);
        PlayerPrefs.Save();
    }

    void OnSoundToggleChanged(bool value)
    {
        PlayerPrefs.SetInt("SoundEnabled", value ? 1 : 0);
        PlayerPrefs.Save();
    }

    void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void BackToMainMenu()
    {
        ShowMainPanel();
    }
}