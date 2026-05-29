using UnityEngine;
using TMPro;

public class FormulaSign : MonoBehaviour
{
    [Header("Текст подсказки")]
    [TextArea]
    public string formulaPart = "U = Q - A";
    [TextArea]
    public string description = "Изменение внутренней энергии = тепло - работа";

    [Header("Настройки отображения")]
    public float displayDuration = 3f; // Сколько секунд показывать
    public bool hideOnExit = true;     // Скрывать при выходе

    private bool isPlayerInside = false;
    private float displayTimer = 0f;
    private TooltipManager tooltipManager;

    void Start()
    {
        // Находим менеджер подсказок (глобальный)
        tooltipManager = FindObjectOfType<TooltipManager>();
        if (tooltipManager == null)
        {
            Debug.LogWarning("TooltipManager не найден! Создаю его автоматически.");
            GameObject go = new GameObject("TooltipManager");
            tooltipManager = go.AddComponent<TooltipManager>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            displayTimer = displayDuration;
            ShowTooltip();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && hideOnExit)
        {
            isPlayerInside = false;
            HideTooltip();
        }
    }

    void ShowTooltip()
    {
        if (tooltipManager != null)
        {
            string fullText = $"{formulaPart}\n<size=80%>{description}";
            tooltipManager.ShowTooltip(fullText, displayDuration, hideOnExit);
        }
    }

    void HideTooltip()
    {
        if (tooltipManager != null)
            tooltipManager.HideTooltip();
    }

    void Update()
    {
        // Если игрок всё ещё внутри и включено автовыключение по таймеру
        if (isPlayerInside && displayTimer > 0)
        {
            displayTimer -= Time.deltaTime;
            if (displayTimer <= 0)
            {
                HideTooltip();
            }
        }
    }
}