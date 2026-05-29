using TMPro;
using UnityEngine;

public class Level9_Manager : MonoBehaviour, ILevelManager
{
    public EntropyChamber chamber;
    public ThermalTask thermalTask;
   
    [Header("UI панели")]
    public TextMeshProUGUI instructionText;
    public GameObject progressPanel;   // панель с UI (скрывается при задаче/подсказке)
    public GameObject hintPanel;       // подсказка в начале уровня
    public bool IsLevelCompleted => chamber != null && chamber.isIsolated;
    private bool taskTriggered = false;

    void Start() {
       
        if (instructionText != null)
        {
            instructionText.text = "Уровень 9: Энтропия\n\n" +
                                 "\n";
                                
        }
        if (hintPanel != null)
            hintPanel.SetActive(true);
        if (progressPanel != null)
            progressPanel.SetActive(false); // скрываем, пока подсказка
    }

    public void OnIsolateSuccess()
    {
        if (taskTriggered) return;
        taskTriggered = true;
        Invoke("ShowTask", 1f);
    }

    void ShowTask() {
        if (thermalTask != null)
            thermalTask.ShowTask(); 
        else Debug.LogError("ThermalTask не назначен"); 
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
